namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Special sector identifier (SID) constants as defined by MS-CFB.
    /// All values are 32-bit signed integers stored in little-endian format.
    /// </summary>
    internal static class SidConstants
    {
        /// <summary>Free sector (not allocated). Value: -1 (0xFFFFFFFF).</summary>
        public const int FREESECT = -1;

        /// <summary>End of a sector chain. Value: -2 (0xFFFFFFFE).</summary>
        public const int ENDOFCHAIN = -2;

        /// <summary>Sector is used by the FAT. Value: -3 (0xFFFFFFFD).</summary>
        public const int FATSECT = -3;

        /// <summary>Sector is used by the DIFAT. Value: -4 (0xFFFFFFFC).</summary>
        public const int DIFSECT = -4;

        /// <summary>Maximum regular sector index. Value: -5 (0xFFFFFFFB) — all values below this are reserved.</summary>
        public const int MAXREGSECT = -5;

        /// <summary>Minimum valid regular sector index (0).</summary>
        public const int MINREGSECT = 0;

        /// <summary>The NOSTREAM constant for directory entries with no associated stream. Value: -1 (0xFFFFFFFF).</summary>
        public const int NOSTREAM = -1;
    }
}
