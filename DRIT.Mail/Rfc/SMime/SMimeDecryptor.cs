namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.IO;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Decrypts S/MIME encrypted messages (RFC 5751 §3.3). Handles
    ///     <c>application/pkcs7-mime; smime-type=enveloped-data</c> messages using RSA key
    ///     transport and AES-CBC content encryption.
    /// </summary>
    public sealed class SMimeDecryptor
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeDecryptor"/> class.
        /// </summary>
        public SMimeDecryptor()
        {
        }

        /// <summary>
        ///     Decrypts an S/MIME encrypted message. The recipient certificate must
        ///     correspond to the supplied RSA private key and must match a RecipientInfo in
        ///     the EnvelopedData.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="recipientPrivateKey">The recipient private key used by the operation.</param>
        /// <param name="recipientCert">The recipient cert used by the operation.</param>
        public MimeMessage Decrypt(MimeMessage message, RSA recipientPrivateKey, X509CertificateInfo recipientCert)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            if (recipientPrivateKey == null)
            {
                throw new ArgumentNullException(nameof(recipientPrivateKey));
            }

            if (recipientCert == null)
            {
                throw new ArgumentNullException(nameof(recipientCert));
            }

            SMimeMessageKind kind = SMimeMessageDetector.Detect(message);
            if (kind != SMimeMessageKind.Encrypted)
            {
                throw new SMimeException("The message is not an S/MIME encrypted message.");
            }

            byte[]? derData = ExtractEncryptedData(message.Body);
            if (derData == null)
            {
                throw new SMimeException("Could not extract the CMS EnvelopedData from the message body.");
            }

            EnvelopedData envelopedData = ParseEnvelopedData(derData);

            byte[] decryptedContent = CmsProcessor.DecryptEnvelopedData(envelopedData, recipientPrivateKey, recipientCert);

            return LoadMessage(decryptedContent);
        }

        private static EnvelopedData ParseEnvelopedData(byte[] derData)
        {
            try
            {
                ContentInfo contentInfo = CmsReader.ReadContentInfo(derData);
                if (contentInfo.Content == null)
                {
                    throw new SMimeException("ContentInfo has no content.");
                }

                return CmsReader.ReadEnvelopedData(contentInfo.Content);
            }
            catch (Exception ex) when (!(ex is SMimeException))
            {
                throw new SMimeException("Failed to parse CMS EnvelopedData.", ex);
            }
        }

        private static byte[]? ExtractEncryptedData(MimeEntity entity)
        {
            if (entity is MimePart mimePart)
            {
                return mimePart.GetContent();
            }

            if (entity is TextPart textPart)
            {
                try
                {
                    return Convert.FromBase64String(CleanBase64(textPart.Text));
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }

        private static string CleanBase64(string text)
        {
            var sb = new System.Text.StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (!char.IsWhiteSpace(c))
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private static MimeMessage LoadMessage(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            {
                return MimeMessage.Load(ms);
            }
        }
    }
}
