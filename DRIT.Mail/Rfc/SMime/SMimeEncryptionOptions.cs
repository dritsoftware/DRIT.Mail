namespace DRIT.Mail.Rfc.SMime
{
    /// <summary>
    ///     Options for S/MIME encryption (RFC 5751 §3.3).
    /// </summary>
    public sealed class SMimeEncryptionOptions
    {
        /// <summary>
        ///     Gets or sets the content-encryption algorithm. Defaults to AES-256-CBC.
        /// </summary>
        public SMimeEncryptionAlgorithm Algorithm { get; set; } = SMimeEncryptionAlgorithm.Aes256Cbc;
    }
}