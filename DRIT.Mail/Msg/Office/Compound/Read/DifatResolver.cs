using System;
using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Read
{
    /// <summary>
    /// Resolves the complete DIFAT (Double-Indirect FAT) array from the header
    /// and any DIFAT sectors. Returns the ordered list of FAT sector locations.
    /// </summary>
    internal sealed class DifatResolver
    {
        private readonly Stream _stream;
        private readonly HeaderModel _header;

        internal DifatResolver(Stream stream, HeaderModel header)
        {
            _stream = stream ?? throw new ArgumentNullException(nameof(stream));
            _header = header ?? throw new ArgumentNullException(nameof(header));
        }

        /// <summary>
        /// Resolves all FAT sector locations from the DIFAT.
        /// Returns a list where index n = sector number of the (n+1)th FAT sector.
        /// </summary>
        internal List<int> ResolveDifat()
        {
            var fatSectorLocations = new List<int>();

            // Step 1: Read the first 109 FAT sector locations from the header DIFAT
            for (int i = 0; i < SectorMath.HeaderFatEntryCount; i++)
            {
                int entry = _header.HeaderFatEntries[i];
                if (entry == SidConstants.FREESECT || entry == SidConstants.ENDOFCHAIN)
                    break;
                fatSectorLocations.Add(entry);
            }

            // Step 2: If there are DIFAT sectors, read additional FAT locations
            if (_header.DifatFirstSector != SidConstants.ENDOFCHAIN &&
                _header.DifatFirstSector != SidConstants.FREESECT)
            {
                ReadDifatChain(fatSectorLocations);
            }

            return fatSectorLocations;
        }

        /// <summary>
        /// Reads the DIFAT sector chain to collect additional FAT sector locations.
        /// </summary>
        /// <param name="fatSectorLocations">The fat sector locations used by the operation.</param>
        private void ReadDifatChain(List<int> fatSectorLocations)
        {
            int entriesPerDifatSector = SectorMath.DifatEntriesPerSector(_header.Version);
            int sectorSize = _header.SectorSize;
            var visited = new HashSet<int>();

            int currentSector = _header.DifatFirstSector;
            int sectorsRead = 0;
            int maxDifatSectors = _header.DifatSectorCount > 0 ? _header.DifatSectorCount : int.MaxValue;

            while (currentSector != SidConstants.ENDOFCHAIN &&
                   currentSector != SidConstants.FREESECT)
            {
                if (currentSector < 0)
                    throw new CompoundException(
                        CompoundErrorCode.InvalidDifat,
                        $"Invalid DIFAT sector index {currentSector}.");

                if (!visited.Add(currentSector))
                    throw new CompoundException(
                        CompoundErrorCode.ChainCycleDetected,
                        $"Cycle detected in DIFAT chain at sector {currentSector}.");

                if (sectorsRead >= maxDifatSectors)
                    break;

                long sectorOffset = SectorMath.SectorOffset(currentSector, _header.Version);
                if (sectorOffset >= _stream.Length)
                    throw new CompoundException(
                        CompoundErrorCode.SectorOutOfRange,
                        $"DIFAT sector {currentSector} at offset {sectorOffset} extends beyond stream length {_stream.Length}.");

                byte[] sectorData = SectorReader.Read(_stream, sectorOffset, sectorSize);

                // Read FAT sector locations from this DIFAT sector
                for (int i = 0; i < entriesPerDifatSector; i++)
                {
                    int entry = sectorData[i * 4]
                              | (sectorData[i * 4 + 1] << 8)
                              | (sectorData[i * 4 + 2] << 16)
                              | (sectorData[i * 4 + 3] << 24);

                    if (entry == SidConstants.FREESECT || entry == SidConstants.ENDOFCHAIN)
                        break;

                    fatSectorLocations.Add(entry);
                }

                // The last 4 bytes of the DIFAT sector point to the next DIFAT sector
                int nextDifat = sectorData[entriesPerDifatSector * 4]
                              | (sectorData[entriesPerDifatSector * 4 + 1] << 8)
                              | (sectorData[entriesPerDifatSector * 4 + 2] << 16)
                              | (sectorData[entriesPerDifatSector * 4 + 3] << 24);

                currentSector = nextDifat;
                sectorsRead++;
            }
        }

        /// <summary>
        /// Returns the list of DIFAT sector indices in the chain order.
        /// </summary>
        internal List<int> GetDifatSectorChain()
        {
            var chain = new List<int>();
            if (_header.DifatFirstSector == SidConstants.ENDOFCHAIN ||
                _header.DifatFirstSector == SidConstants.FREESECT)
            {
                return chain;
            }

            int entriesPerDifatSector = SectorMath.DifatEntriesPerSector(_header.Version);
            int sectorSize = _header.SectorSize;
            var visited = new HashSet<int>();

            int currentSector = _header.DifatFirstSector;
            while (currentSector != SidConstants.ENDOFCHAIN &&
                   currentSector != SidConstants.FREESECT)
            {
                if (currentSector < 0 || !visited.Add(currentSector))
                    break;

                chain.Add(currentSector);

                long sectorOffset = SectorMath.SectorOffset(currentSector, _header.Version);
                if (sectorOffset >= _stream.Length)
                    break;

                byte[] sectorData = SectorReader.Read(_stream, sectorOffset, sectorSize);

                int nextDifat = sectorData[entriesPerDifatSector * 4]
                              | (sectorData[entriesPerDifatSector * 4 + 1] << 8)
                              | (sectorData[entriesPerDifatSector * 4 + 2] << 16)
                              | (sectorData[entriesPerDifatSector * 4 + 3] << 24);

                currentSector = nextDifat;
            }

            return chain;
        }
    }
}
