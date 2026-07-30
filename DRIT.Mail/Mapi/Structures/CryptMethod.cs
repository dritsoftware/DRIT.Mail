namespace DRIT.Mail.Mapi.Structures
{
    /// <summary>
    /// bCryptMethod (1 byte)
    /// </summary>
    internal enum CryptMethod
    {
        /// <summary>
        ///  0x00   NDB_CRYPT_NONE   Data blocks are not encoded.
        /// </summary>
        NDB_CRYPT_NONE = 0,

        /// <summary>
        /// Encoded with the Permutation algorithm (section 5.1).
        /// </summary>
        /// 
        NDB_CRYPT_PERMUTE = 1,

        /// <summary>
        /// Encoded with the Cyclic algorithm (section 5.2).
        /// </summary>
        NDB_CRYPT_CYCLIC = 2
    }
}
