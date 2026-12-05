using System;

namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Utility methods for sector and mini-sector offset calculations.
    /// </summary>
    internal static class SectorMath
    {
        /// <summary>
        /// Returns the size of a regular sector for the given version.
        /// </summary>
        /// <param name="version">Specifies the version value.</param>
        internal static int GetSectorSize(CompoundVersion version)
            => version == CompoundVersion.V4 ? 4096 : 512;

        /// <summary>
        /// Returns the mini sector size (always 64 bytes per spec).
        /// </summary>
        internal const int MiniSectorSize = 64;

        /// <summary>
        /// The mini stream cutoff size (4096 bytes). Streams at or below this size
        /// are stored in the mini stream; larger streams use regular sectors.
        /// </summary>
        internal const int MiniStreamCutoff = 4096;

        /// <summary>
        /// Maximum number of FAT entries that fit in the header (109 for v3/v4).
        /// </summary>
        internal const int HeaderFatEntryCount = 109;

        /// <summary>
        /// Calculates the byte offset in the file for a given sector index.
        /// </summary>
        /// <param name="sectorIndex">The sector index.</param>
        /// <param name="version">Specifies the version value.</param>
        internal static long SectorOffset(int sectorIndex, CompoundVersion version)
        {
            if (sectorIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sectorIndex), sectorIndex, "Sector index must be non-negative.");

            // The header fills the first sector-sized block of the file (512 bytes for version 3, 4096 for version 4), so the
            // first sector starts at offset 512 or 4096 (MS-CFB 2.2).
            int sectorSize = GetSectorSize(version);
            return ((long)sectorIndex + 1) * sectorSize;
        }

        /// <summary>
        /// Calculates the byte offset within the mini stream for a given mini sector index.
        /// </summary>
        /// <param name="miniSectorIndex">The mini sector index.</param>
        internal static long MiniSectorOffset(int miniSectorIndex)
        {
            if (miniSectorIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(miniSectorIndex), miniSectorIndex, "Mini sector index must be non-negative.");

            return (long)miniSectorIndex * MiniSectorSize;
        }

        /// <summary>
        /// Calculates how many FAT entries fit in one sector.
        /// Each FAT entry is 4 bytes.
        /// </summary>
        /// <param name="version">Specifies the version value.</param>
        internal static int FatEntriesPerSector(CompoundVersion version)
            => GetSectorSize(version) / 4;

        /// <summary>
        /// Calculates how many DIFAT entries fit in one sector (excluding the next DIFAT chain pointer).
        /// Each DIFAT entry is 4 bytes; the last 4 bytes of a DIFAT sector point to the next DIFAT sector.
        /// </summary>
        /// <param name="version">Specifies the version value.</param>
        internal static int DifatEntriesPerSector(CompoundVersion version)
            => (GetSectorSize(version) / 4) - 1;
    }
}
