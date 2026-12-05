namespace DRIT.Mail.Pst.PhysicalLayout
{
    /// <summary>
    ///     The encoding of the data blocks of a PST file (the <c>bCryptMethod</c> of its header).
    /// </summary>
    public enum PstEncryption : byte
    {
        /// <summary>
        ///     The data is stored as it is (<c>NDB_CRYPT_NONE</c>).
        /// </summary>
        None = 0,

        /// <summary>
        ///     The data is encoded with a permutation table (<c>NDB_CRYPT_PERMUTE</c>, "compressible encryption"). This is
        ///     what Outlook uses by default and what new files get.
        /// </summary>
        Permutative = 1,

        /// <summary>
        ///     The data is encoded with a key that depends on the id of each block (<c>NDB_CRYPT_CYCLIC</c>, "high
        ///     encryption").
        /// </summary>
        Cyclic = 2
    }
}
