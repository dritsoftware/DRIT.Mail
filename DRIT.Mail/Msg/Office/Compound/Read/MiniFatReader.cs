using System;
using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Reads the Mini FAT chain from a compound file.
    /// The Mini FAT is structurally equivalent to the FAT but uses 64-byte mini sectors.
    /// </summary>
    internal sealed class MiniFatReader
    {
        private readonly Stream _stream;
        private readonly HeaderModel _header;
        private readonly int[] _fat;

        internal MiniFatReader(Stream stream, HeaderModel header, int[] fat)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
            _header = header ?? throw new ArgumentNullException(nameof(header));
            _fat = fat ?? throw new ArgumentNullException(nameof(fat));
        }

        /// <summary>
        /// Reads the Mini FAT array.
        /// Returns null if no Mini FAT exists.
        /// </summary>
        internal int[]? ReadMiniFat()
        {
            int miniFatFirstSector = _header.MiniFatFirstSector;
            if (miniFatFirstSector == SidConstants.ENDOFCHAIN ||
                miniFatFirstSector == SidConstants.FREESECT)
            {
                return null;
            }

            int miniFatSectorCount = _header.MiniFatSectorCount;
            if (miniFatSectorCount <= 0)
                return null;

            // Follow the Mini FAT sector chain
            var chainResolver = new ChainResolver(_fat, _fat.Length);
            List<int> chain = chainResolver.TraverseChain(miniFatFirstSector);

            int sectorSize = _header.SectorSize;
            int entriesPerSector = sectorSize / 4;

            int totalEntries = chain.Count * entriesPerSector;
            int[] miniFat = new int[totalEntries];

            for (int s = 0; s < chain.Count; s++)
            {
                long sectorOffset = SectorMath.SectorOffset(chain[s], _header.Version);
                _stream.Position = sectorOffset;
                byte[] sectorData = _stream.ReadExact(sectorSize);

                int baseEntry = s * entriesPerSector;
                for (int j = 0; j < entriesPerSector; j++)
                {
                    miniFat[baseEntry + j] = sectorData[j * 4]
                                           | (sectorData[j * 4 + 1] << 8)
                                           | (sectorData[j * 4 + 2] << 16)
                                           | (sectorData[j * 4 + 3] << 24);
                }
            }

            return miniFat;
        }
    }
}