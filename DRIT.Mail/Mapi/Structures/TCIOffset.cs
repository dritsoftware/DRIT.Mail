namespace DRIT.Mail.Mapi.Structures
{
    /// <summary>
    /// Defines the available tcioffset values.
    /// </summary>
    internal enum TCIOffset : ushort
    {
        /// <summary>
        ///     Ending offset of 8- and 4-byte data value group.
        /// </summary>
        TCI_4b = 0,

        /// <summary>
        ///     Ending offset of 2-byte data value group.
        /// </summary>
        TCI_2b = 1,

        /// <summary>
        ///     Ending offset of 1-byte data value group.
        /// </summary>
        TCI_1b = 2,

        /// <summary>
        ///     Ending offset of the Cell Existence Block.
        /// </summary>
        TCI_bm = 3
    }
}
