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
        private readonly SMimeVerifierOptions? options;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeVerifier"/> class with the default checks: the signature, the
        ///     validity period of the signer certificate and its key usage (see <see cref="SMimeVerifierOptions"/>).
        /// </summary>
        public SMimeVerifier()
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeVerifier"/> class that checks what the options ask for.
        /// </summary>
        /// <param name="options">The options (for example the check of the certificate chain).</param>
        public SMimeVerifier(SMimeVerifierOptions options)
        {
            this.options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>
        ///     Verifies any signed S/MIME message. Returns a result indicating whether the
        ///     message is signed, the verification status of each signature, and the
        ///     extracted content message (when available).
        /// </summary>
        /// <param name="message">The message to process.</param>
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

        private SMimeVerificationResult VerifyDetached(MimeMessage message)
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

            // The signature covers the first part as it was received (RFC 8551 §3.5.3), with CRLF line
            // ends; the part is written again only when it was not read from a message.
            byte[] detachedContent = contentEntity.RawBytes != null
                ? Dkim.DkimMessageParser.NormalizeLineEndings(contentEntity.RawBytes)
                : SerializeEntity(contentEntity);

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
            List<SMimeSignatureInfo> signatures = CmsProcessor.VerifySignedData(signedData, detachedContent, this.options);

            MimeMessage? content = LoadMessage(detachedContent);
            return new SMimeVerificationResult(true, this.CheckSigners(signatures, message, content), content);
        }

        /// <summary>
        ///     Adds the addresses of each signer certificate and whether the sender is one of them (RFC 8550 §3); with
        ///     <see cref="SMimeVerifierOptions.CheckSignerAddress"/> a valid signature of someone else fails.
        /// </summary>
        private List<SMimeSignatureInfo> CheckSigners(List<SMimeSignatureInfo> signatures, MimeMessage message, MimeMessage? content)
        {
            var result = new List<SMimeSignatureInfo>(signatures.Count);
            foreach (SMimeSignatureInfo signature in signatures)
            {
                if (signature.SignerCertificate == null)
                {
                    result.Add(signature);
                    continue;
                }

                IReadOnlyList<string> addresses = SignerAddressMatcher.GetAddresses(signature.SignerCertificate);
                bool? matches = SignerAddressMatcher.Matches(addresses, message, content);
                SMimeSignatureInfo checkedSignature = signature;
                if (matches == false && signature.Status == SMimeSignatureStatus.Valid && this.options != null && this.options.CheckSignerAddress)
                {
                    string list = addresses.Count == 0 ? "none" : string.Join(", ", addresses);
                    checkedSignature = new SMimeSignatureInfo(
                        SMimeSignatureStatus.SignerAddressMismatch,
                        "The sender of the message is not an address of the signer certificate (its addresses: " + list + ").",
                        signature.SignerCertificate,
                        signature.DigestAlgorithm,
                        signature.SigningTime,
                        signature.SignerSubject);
                }

                checkedSignature.SignerAddresses = addresses;
                checkedSignature.SignerAddressMatches = matches;
                result.Add(checkedSignature);
            }

            return result;
        }

        private SMimeVerificationResult VerifyOpaque(MimeMessage message)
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
            List<SMimeSignatureInfo> signatures = CmsProcessor.VerifySignedData(signedData, null, this.options);

            MimeMessage? contentMessage = null;
            if (content != null)
            {
                contentMessage = LoadMessage(content);
            }

            return new SMimeVerificationResult(true, this.CheckSigners(signatures, message, contentMessage), contentMessage);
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
