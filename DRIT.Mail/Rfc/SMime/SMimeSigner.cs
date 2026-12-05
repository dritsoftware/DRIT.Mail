namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.IO;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Signs MIME messages with S/MIME (RFC 5751 §3.4). Produces either a detached
    ///     <c>multipart/signed</c> message or an opaque
    ///     <c>application/pkcs7-mime; smime-type=signed-data</c> message.
    /// </summary>
    public sealed class SMimeSigner
    {
        private readonly SMimeSignerOptions options;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeSigner"/> class with the
        ///     specified options.
        /// </summary>
        /// <param name="options">The options controlling the operation.</param>
        public SMimeSigner(SMimeSignerOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));

            if (options.SignerCertificate == null)
            {
                throw new SMimeException("Signer certificate is required.");
            }

            if (options.PrivateKey == null)
            {
                throw new SMimeException("Private key is required.");
            }
        }

        /// <summary>
        ///     Signs the message with a detached signature, producing a
        ///     <c>multipart/signed</c> message. The original message body entity becomes the
        ///     first MIME part and the CMS signature becomes the second.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public MimeMessage SignDetached(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            byte[] contentBytes = SerializeEntity(message.Body);

            byte[] signatureDer = CmsSignedDataBuilder.CreateDetached(
                contentBytes,
                this.options.PrivateKey!,
                this.options.SignerCertificate!,
                this.options.DigestAlgorithm,
                this.options.IncludeSigningTime,
                this.options.ExtraCertificates);

            return SMimeMessageBuilder.BuildDetachedSigned(message, signatureDer, this.options.DigestAlgorithm);
        }

        /// <summary>
        ///     Signs the message with an opaque signature, producing an
        ///     <c>application/pkcs7-mime; smime-type=signed-data</c> message. The message
        ///     body entity is embedded inside the CMS SignedData.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public MimeMessage SignOpaque(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            byte[] contentBytes = SerializeEntity(message.Body);

            byte[] signatureDer = CmsSignedDataBuilder.CreateOpaque(
                contentBytes,
                this.options.PrivateKey!,
                this.options.SignerCertificate!,
                this.options.DigestAlgorithm,
                this.options.IncludeSigningTime,
                this.options.ExtraCertificates);

            return SMimeMessageBuilder.BuildOpaqueSigned(message, signatureDer);
        }

        private static byte[] SerializeEntity(MimeEntity entity)
        {
            using (var ms = new MemoryStream())
            {
                using (var writer = new MimeWriter(ms, true))
                {
                    writer.WriteEntity(entity);
                }

                return ms.ToArray();
            }
        }
    }
}
