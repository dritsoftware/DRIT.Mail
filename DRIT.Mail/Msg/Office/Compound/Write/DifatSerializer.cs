using System;
using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;

namespace DRIT.Mail.Msg.Office.Compound.Write
{
    /// <summary>
    /// Serializes the DIFAT array into header entries and DIFAT sectors.
    /// Also handles FAT expansion logic (allocating new FAT sectors and
    /// updating the DIFAT to reference them).
    /// </summary>
    internal static class DifatSerializer
    {
        /// <summary>
        /// Computes the header DIFAT entries (first 109 FAT sector locations)
        /// from the full list of FAT sector locations.
        /// Returns a 109-element array (unused entries are FREESECT).
        /// </summary>
        internal static int[] ComputeHeaderDifatEntries(IReadOnlyList<int> fatSectorLocations)
        {
            var entries = new int[SectorMath.HeaderFatEntryCount];
            for (int i = 0; i < SectorMath.HeaderFatEntryCount; i++)
            {
                entries[i] = i < fatSectorLocations.Count
                    ? fatSectorLocations[i]
                    : SidConstants.FREESECT;
            }
            return entries;
        }

        /// <summary>
        /// Computes the DIFAT sector data for a given range of FAT sector locations.
        /// Each DIFAT sector contains (sectorSize/4 - 1) FAT locations, plus a
        /// next-DIFAT-sector pointer at the end.
        /// </summary>
        /// <param name="fatSectorLocations">All FAT sector locations.</param>
        /// <param name="headerEntryCount">How many are stored in the header (109).</param>
        /// <param name="sectorSize">The sector size (512 or 4096).</param>
        /// <param name="difatSectorChain">The chain of DIFAT sector indices (output).</param>
        /// <param name="difatSectorData">The raw data for each DIFAT sector (output).</param>
        internal static void ComputeDifatSectors(
            IReadOnlyList<int> fatSectorLocations,
            int headerEntryCount,
            int sectorSize,
            out List<int> difatSectorChain,
            out List<byte[]> difatSectorData)
        {
            difatSectorChain = new List<int>();
            difatSectorData = new List<byte[]>();

            int entriesPerDifatSector = (sectorSize / 4) - 1;

            // How many FAT locations need to go into DIFAT sectors
            int remaining = fatSectorLocations.Count - headerEntryCount;
            if (remaining <= 0)
                return;

            int srcIndex = headerEntryCount;
            int sectorIndex = 0;

            while (remaining > 0)
            {
                byte[] sector = new byte[sectorSize];
                int entriesInThisSector = Math.Min(remaining, entriesPerDifatSector);

                for (int i = 0; i < entriesInThisSector; i++)
                {
                    int value = fatSectorLocations[srcIndex++];
                    sector[i * 4] = (byte)(value & 0xFF);
                    sector[i * 4 + 1] = (byte)((value >> 8) & 0xFF);
                    sector[i * 4 + 2] = (byte)((value >> 16) & 0xFF);
                    sector[i * 4 + 3] = (byte)((value >> 24) & 0xFF);
                }

                // Fill remaining entries with FREESECT
                for (int i = entriesInThisSector; i < entriesPerDifatSector; i++)
                {
                    sector[i * 4] = 0xFF;
                    sector[i * 4 + 1] = 0xFF;
                    sector[i * 4 + 2] = 0xFF;
                    sector[i * 4 + 3] = 0xFF;
                }

                // Next DIFAT sector pointer (last 4 bytes) — set to ENDOFCHAIN for now
                // The caller will assign actual sector indices after allocation
                int nextPointerOffset = entriesPerDifatSector * 4;
                sector[nextPointerOffset] = 0xFE;
                sector[nextPointerOffset + 1] = 0xFF;
                sector[nextPointerOffset + 2] = 0xFF;
                sector[nextPointerOffset + 3] = 0xFF;

                difatSectorData.Add(sector);
                difatSectorChain.Add(SidConstants.FREESECT); // placeholder
                remaining -= entriesInThisSector;
                sectorIndex++;
            }

            // Fix up the next-DIFAT-sector pointers
            for (int i = 0; i < difatSectorData.Count; i++)
            {
                int nextPointerOffset = entriesPerDifatSector * 4;
                if (i < difatSectorData.Count - 1)
                {
                    // Point to the next DIFAT sector (will be assigned later)
                    // For now, leave as placeholder
                }
                else
                {
                    // Last DIFAT sector: next pointer = ENDOFCHAIN
                    difatSectorData[i][nextPointerOffset] = 0xFE;
                    difatSectorData[i][nextPointerOffset + 1] = 0xFF;
                    difatSectorData[i][nextPointerOffset + 2] = 0xFF;
                    difatSectorData[i][nextPointerOffset + 3] = 0xFF;
                }
            }
        }

        /// <summary>
        /// Calculates how many additional FAT sectors are needed to cover
        /// a given number of data sectors, and returns the new total FAT sector count.
        /// </summary>
        internal static int CalculateFatSectorCount(int totalDataSectors, int entriesPerFatSector)
        {
            // Each FAT sector covers `entriesPerFatSector` sectors.
            // The FAT itself occupies some of those entries (marked FATSECT).
            // This is an iterative calculation: adding FAT sectors increases
            // the total sector count, which may require more FAT sectors.

            int fatSectorCount = 0;
            int previousFatCount;

            do
            {
                previousFatCount = fatSectorCount;
                int totalSectors = totalDataSectors + fatSectorCount;
                fatSectorCount = (totalSectors + entriesPerFatSector - 1) / entriesPerFatSector;
            }
            while (fatSectorCount != previousFatCount);

            return fatSectorCount;
        }
    }
}