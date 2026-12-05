namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.IO;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Encrypts MIME messages with S/MIME (RFC 5751 §3.3). Produces an
    ///     <c>application/pkcs7-mime; smime-type=enveloped-data</c> message using AES-CBC
    ///     for content encryption and RSA key transport for each recipient.
    /// </summary>
    public sealed class SMimeEncryptor
    {
        private readonly SMimeEncryptionOptions options;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeEncryptor"/> class with the
        ///     specified options.
        /// </summary>
        /// <param name="options">The options controlling the operation.</param>
        public SMimeEncryptor(SMimeEncryptionOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>
        ///     Encrypts the message for one or more recipients. Returns a new
        ///     <c>application/pkcs7-mime</c> message.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="recipients">Specifies the recipients value.</param>
        public MimeMessage Encrypt(MimeMessage message, params X509CertificateInfo[] recipients)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (recipients == null || recipients.Length == 0)
            {
                throw new ArgumentException("At least one recipient certificate is required.", nameof(recipients));
            }

            byte[] contentBytes = SerializeMessage(message);

            byte[] envelopedDataDer = CmsEnvelopedDataBuilder.Create(contentBytes, recipients, this.options.Algorithm);

            return SMimeMessageBuilder.BuildEncrypted(message, envelopedDataDer);
        }

        private static byte[] SerializeMessage(MimeMessage message)
        {
            using (var ms = new MemoryStream())
            {
                message.Write(ms);
                return ms.ToArray();
            }
        }
    }
}
