namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;

    /// <summary>
    ///     A CMS RecipientInfo (RFC 5652 §6.2). Only KeyTransport (RSA) is fully supported;
    ///     other types are parsed minimally.
    /// </summary>
    public sealed class RecipientInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="RecipientInfo"/> class for a
        ///     KeyTransRecipientInfo.
        /// </summary>
        public RecipientInfo(
            int version,
            SignerIdentifier rid,
            AlgorithmIdentifier keyEncryptionAlgorithm,
            byte[] encryptedKey)
        {
            this.Type = RecipientInfoType.KeyTransport;
            this.Version = version;
            this.Rid = rid ?? throw new ArgumentNullException(nameof(rid));
            this.KeyEncryptionAlgorithm = keyEncryptionAlgorithm ?? throw new ArgumentNullException(nameof(keyEncryptionAlgorithm));
            this.EncryptedKey = encryptedKey ?? throw new ArgumentNullException(nameof(encryptedKey));
        }

        /// <summary>
        ///     Gets the recipient info type.
        /// </summary>
        public RecipientInfoType Type { get; }

        /// <summary>
        ///     Gets the CMS version.
        /// </summary>
        public int Version { get; }

        /// <summary>
        ///     Gets the recipient identifier.
        /// </summary>
        public SignerIdentifier Rid { get; }

        /// <summary>
        ///     Gets the key-encryption algorithm (e.g., RSA).
        /// </summary>
        public AlgorithmIdentifier KeyEncryptionAlgorithm { get; }

        /// <summary>
        ///     Gets the encrypted content-encryption key.
        /// </summary>
        public byte[] EncryptedKey { get; }
    }
}
