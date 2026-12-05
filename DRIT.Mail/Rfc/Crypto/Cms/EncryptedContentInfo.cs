namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;

    using DRIT.Mail.Rfc.Crypto.Cms;

    /// <summary>
    ///     A CMS EncryptedContentInfo (RFC 5652 §6.1). Contains the content type, the
    ///     content-encryption algorithm, and the encrypted content.
    /// </summary>
    public sealed class EncryptedContentInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="EncryptedContentInfo"/> class.
        /// </summary>
        public EncryptedContentInfo(
            string contentType,
            AlgorithmIdentifier contentEncryptionAlgorithm,
            byte[]? encryptedContent)
        {
            this.ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
            this.ContentEncryptionAlgorithm = contentEncryptionAlgorithm ?? throw new ArgumentNullException(nameof(contentEncryptionAlgorithm));
            this.EncryptedContent = encryptedContent != null ? (byte[])encryptedContent.Clone() : null;
        }

        /// <summary>
        ///     Gets the content type OID (typically <c>id-data</c>).
        /// </summary>
        public string ContentType { get; }

        /// <summary>
        ///     Gets the content-encryption algorithm (including IV as parameters).
        /// </summary>
        public AlgorithmIdentifier ContentEncryptionAlgorithm { get; }

        /// <summary>
        ///     Gets the encrypted content bytes, or null if absent (external content).
        /// </summary>
        public byte[]? EncryptedContent { get; }
    }
}
