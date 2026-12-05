namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A CMS EnvelopedData structure (RFC 5652 §6). Contains the recipient information
    ///     and the encrypted content info.
    /// </summary>
    public sealed class EnvelopedData
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="EnvelopedData"/> class.
        /// </summary>
        public EnvelopedData(
            int version,
            IReadOnlyList<RecipientInfo> recipientInfos,
            EncryptedContentInfo encryptedContentInfo)
        {
            this.Version = version;
            this.RecipientInfos = recipientInfos ?? throw new ArgumentNullException(nameof(recipientInfos));
            this.EncryptedContentInfo = encryptedContentInfo ?? throw new ArgumentNullException(nameof(encryptedContentInfo));
        }

        /// <summary>
        ///     Gets the CMS version.
        /// </summary>
        public int Version { get; }

        /// <summary>
        ///     Gets the recipient information (one per recipient).
        /// </summary>
        public IReadOnlyList<RecipientInfo> RecipientInfos { get; }

        /// <summary>
        ///     Gets the encrypted content info.
        /// </summary>
        public EncryptedContentInfo EncryptedContentInfo { get; }
    }
}
