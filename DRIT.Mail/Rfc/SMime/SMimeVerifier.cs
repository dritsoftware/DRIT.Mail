namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Verifies S/MIME signed messages (RFC 5751 §3.4). Handles both detached
    ///     (<c>multipart/signed</c>) and opaque
    ///     (<c>application/pkcs7-mime; smime-type=signed-data</c>) signatures.
    /// </summary>
    public sealed class SMimeVerifier
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeVerifier"/> class.
        /// </summary>
        public SMimeVerifier()
        {
        }

        /// <summary>
        ///     Verifies any signed S/MIME message. Returns a result indicating whether the
        ///     message is signed, the verification status of each signature, and the
        ///     extracted content message (when available).
        /// </summary>
        public SMimeVerificationResult Verify(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            SMimeMessageKind kind = SMimeMessageDetector.Detect(message);

            if (kind == SMimeMessageKind.DetachedSigned)
            {
                return VerifyDetached(message);
            }

            if (kind == SMimeMessageKind.OpaqueSigned)
            {
                return VerifyOpaque(message);
            }

            return new SMimeVerificationResult(false, new List<SMimeSignatureInfo>(), null);
        }

        private static SMimeVerificationResult VerifyDetached(MimeMessage message)
        {
            var multipart = (Multipart)message.Body;
            if (multipart.Parts.Count < 2)
            {
                return new SMimeVerificationResult(
                    true,
                    new List<SMimeSignatureInfo>
                    {
                        new SMimeSignatureInfo(
                            SMimeSignatureStatus.Malformed,
                            "multipart/signed must have exactly two parts.",
                            null,
                            SMimeDigestAlgorithm.Sha256,
                            null,
                            null),
                    },
                    null);
            }

            MimeEntity contentEntity = multipart.Parts[0];
            MimeEntity signatureEntity = multipart.Parts[1];

            byte[] detachedContent = SerializeEntity(contentEntity);

            byte[]? signatureDer = ExtractSignatureBytes(signatureEntity);
            if (signatureDer == null)
            {
                return new SMimeVerificationResult(
                    true,
                    new List<SMimeSignatureInfo>
                    {
                        new SMimeSignatureInfo(
                            SMimeSignatureStatus.Malformed,
                            "Could not extract the CMS signature from the second MIME part.",
                            null,
                            SMimeDigestAlgorithm.Sha256,
                            null,
                            null),
                    },
                    null);
            }

            SignedData signedData = ParseSignedData(signatureDer);
            List<SMimeSignatureInfo> signatures = CmsProcessor.VerifySignedData(signedData, detachedContent);

            MimeMessage? content = LoadMessage(detachedContent);
            return new SMimeVerificationResult(true, signatures, content);
        }

        private static SMimeVerificationResult VerifyOpaque(MimeMessage message)
        {
            byte[]? derData = ExtractSignatureBytes(message.Body);
            if (derData == null)
            {
                return new SMimeVerificationResult(
                    true,
                    new List<SMimeSignatureInfo>
                    {
                        new SMimeSignatureInfo(
                            SMimeSignatureStatus.Malformed,
                            "Could not extract the CMS SignedData from the message body.",
                            null,
                            SMimeDigestAlgorithm.Sha256,
                            null,
                            null),
                    },
                    null);
            }

            SignedData signedData = ParseSignedData(derData);

            byte[]? content = signedData.EncapContentInfo.Content;
            List<SMimeSignatureInfo> signatures = CmsProcessor.VerifySignedData(signedData, null);

            MimeMessage? contentMessage = null;
            if (content != null)
            {
                contentMessage = LoadMessage(content);
            }

            return new SMimeVerificationResult(true, signatures, contentMessage);
        }

        private static SignedData ParseSignedData(byte[] derData)
        {
            try
            {
                ContentInfo contentInfo = CmsReader.ReadContentInfo(derData);
                if (contentInfo.Content == null)
                {
                    throw new SMimeException("ContentInfo has no content.");
                }

                return CmsReader.ReadSignedData(contentInfo.Content);
            }
            catch (Exception ex) when (!(ex is SMimeException))
            {
                throw new SMimeException("Failed to parse CMS SignedData.", ex);
            }
        }

        private static byte[]? ExtractSignatureBytes(MimeEntity entity)
        {
            if (entity is MimePart mimePart)
            {
                return mimePart.GetContent();
            }

            if (entity is TextPart textPart)
            {
                string text = textPart.Text;
                try
                {
                    return Convert.FromBase64String(CleanBase64(text));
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

        private static MimeMessage? LoadMessage(byte[] bytes)
        {
            try
            {
                using (var ms = new MemoryStream(bytes))
                {
                    return MimeMessage.Load(ms);
                }
            }
            catch
            {
                return null;
            }
        }
    }
}