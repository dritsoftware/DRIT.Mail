using System;
using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Loads the File Allocation Table (FAT) from a compound file stream
    /// using the header's DIFAT entries and any additional DIFAT sectors.
    /// </summary>
    internal sealed class FatReader
    {
        private readonly Stream _stream;
        private readonly HeaderModel _header;

        internal FatReader(Stream stream, HeaderModel header)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
            _header = header ?? throw new ArgumentNullException(nameof(header));
        }

        /// <summary>
        /// Reads all FAT entries from the compound file.
        /// Returns a flat array where index = sector number, value = next sector / special value.
        /// </summary>
        internal int[] ReadFat()
        {
            // Step 1: Resolve all FAT sector locations via DIFAT
            var difatResolver = new DifatResolver(_stream, _header);
            List<int> fatSectorLocations = difatResolver.ResolveDifat();

            // Step 2: Determine total FAT size
            int fatSectorCount = _header.FatSectorCount;
            if (fatSectorCount <= 0)
                return Array.Empty<int>();

            int entriesPerSector = SectorMath.FatEntriesPerSector(_header.Version);
            int totalFatEntries = fatSectorCount * entriesPerSector;

            int[] fat = new int[totalFatEntries];
            int sectorSize = _header.SectorSize;

            // Step 4: Read each FAT sector
            for (int i = 0; i < fatSectorCount; i++)
            {
                int fatSectorIndex;
                if (i < fatSectorLocations.Count)
                {
                    fatSectorIndex = fatSectorLocations[i];
                }
                else
                {
                    // FAT sector location not in DIFAT — should not happen for valid files
                    throw new CompoundException(
                        CompoundErrorCode.InvalidFat,
                        $"FAT sector #{i} location is unknown. DIFAT has only {fatSectorLocations.Count} entries.");
                }

                long sectorOffset = SectorMath.SectorOffset(fatSectorIndex, _header.Version);
                if (sectorOffset + sectorSize > _stream.Length)
                    throw new CompoundException(
                        CompoundErrorCode.SectorOutOfRange,
                        $"FAT sector #{i} at index {fatSectorIndex} (offset {sectorOffset}) extends beyond stream length {_stream.Length}.");

                _stream.Position = sectorOffset;
                byte[] sectorData = _stream.ReadExact(sectorSize);

                int baseEntry = i * entriesPerSector;
                for (int j = 0; j < entriesPerSector; j++)
                {
                    int entryValue = sectorData[j * 4]
                                   | (sectorData[j * 4 + 1] << 8)
                                   | (sectorData[j * 4 + 2] << 16)
                                   | (sectorData[j * 4 + 3] << 24);
                    fat[baseEntry + j] = entryValue;
                }
            }

            return fat;
        }

        }
}