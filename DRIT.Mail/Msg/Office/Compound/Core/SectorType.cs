namespace DRIT.Mail.Msg.Office.Compound.Core
{
    /// <summary>
    /// Classifies how a sector is used within the compound file.
    /// </summary>
    internal enum SectorType
    {
        /// <summary>Unallocated / free sector.</summary>
        Free,

        /// <summary>Regular data sector (part of a stream or storage).</summary>
        Data,

        /// <summary>Sector belonging to the File Allocation Table.</summary>
        Fat,

        /// <summary>Sector belonging to the Mini File Allocation Table.</summary>
        MiniFat,

        /// <summary>Sector belonging to the Double-Indirect FAT.</summary>
        Difat,

        /// <summary>The directory sector.</summary>
        Directory,
    }
}
