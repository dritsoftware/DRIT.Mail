namespace DRIT.Mail.Rfc.SMime
{
    /// <summary>
    ///     The content-encryption algorithm used by S/MIME encryption (RFC 3565).
    /// </summary>
    public enum SMimeEncryptionAlgorithm
    {
        /// <summary>
        ///     AES-128 in CBC mode.
        /// </summary>
        Aes128Cbc,

        /// <summary>
        ///     AES-192 in CBC mode.
        /// </summary>
        Aes192Cbc,

        /// <summary>
        ///     AES-256 in CBC mode. Default.
        /// </summary>
        Aes256Cbc,

        /// <summary>
        ///     Triple DES (three keys) in CBC mode. Legacy: accepted when reading and decrypting
        ///     (RFC 5751 requires it), not a good choice for new messages.
        /// </summary>
        TripleDesCbc,
    }
}