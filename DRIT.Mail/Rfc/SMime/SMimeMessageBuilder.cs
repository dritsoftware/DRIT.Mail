namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.Mime.Writing;

    /// <summary>
    ///     Constructs S/MIME message structures: multipart/signed for detached signatures
    ///     and application/pkcs7-mime for opaque signatures and encrypted content
    ///     (RFC 5751 §3).
    /// </summary>
    internal static class SMimeMessageBuilder
    {
        /// <summary>
        ///     Creates a multipart/signed message wrapping the content and the detached
        ///     CMS signature. The first part is the original message content, and the second
        ///     part is the application/pkcs7-signature.
        /// </summary>
        public static MimeMessage BuildDetachedSigned(
            MimeMessage originalMessage,
            byte[] signatureDer,
            SMimeDigestAlgorithm digestAlgorithm)
        {
            if (originalMessage == null)
            {
                throw new ArgumentNullException(nameof(originalMessage));
            }

            if (signatureDer == null)
            {
                throw new ArgumentNullException(nameof(signatureDer));
            }

            string boundary = GenerateBoundary();
            string micalg = SMimeAlgorithmMap.GetMicAlg(digestAlgorithm);

            var contentHeaders = new MimeHeaderCollection();
            var contentCtParams = new MimeHeaderParameterCollection();
            contentCtParams.Add("protocol", SMimeContentTypes.SignedDataProtocol);
            contentCtParams.Add("micalg", micalg);
            contentCtParams.Add("boundary", boundary);
            var contentCt = new ContentType("multipart", "signed", contentCtParams);
            contentHeaders.Add(new MimeHeader("Content-Type", FormatContentType(contentCt)));

            // Serialize the original message body to bytes for the first part.
            byte[] originalBodyBytes = SerializeEntity(originalMessage.Body);

            // The first part is the original message (with its headers and body).
            // We need to create a proper MIME entity for the first part.
            var firstPart = originalMessage.Body;

            // The second part is the signature.
            string base64Signature = Convert.ToBase64String(signatureDer);
            var sigCtParams = new MimeHeaderParameterCollection();
            sigCtParams.Add("name", SMimeContentTypes.SignatureFileName);
            var sigCt = new ContentType("application", "pkcs7-signature", sigCtParams);

            var sigDispositionParams = new MimeHeaderParameterCollection();
            sigDispositionParams.Add("filename", SMimeContentTypes.SignatureFileName);
            var sigDisposition = new ContentDisposition("attachment", sigDispositionParams);

            var sigHeaders = new MimeHeaderCollection();
            sigHeaders.Add(new MimeHeader("Content-Type", FormatContentType(sigCt)));
            sigHeaders.Add(new MimeHeader("Content-Transfer-Encoding", "base64"));
            sigHeaders.Add(new MimeHeader("Content-Disposition", FormatDisposition(sigDisposition)));

            var signaturePart = new MimePart(
                sigHeaders,
                sigCt,
                sigDisposition,
                null,
                ContentTransferEncoding.Base64,
                signatureDer);

            var parts = new[] { firstPart, (MimeEntity)signaturePart };

            var multipartHeaders = new MimeHeaderCollection();
            multipartHeaders.Add(new MimeHeader("Content-Type", FormatContentType(contentCt)));

            var multipart = new Multipart(
                multipartHeaders,
                contentCt,
                null,
                null,
                ContentTransferEncoding.Binary,
                boundary,
                parts);

            // Build a new message with the same envelope headers but the multipart/signed body.
            var messageHeaders = new MimeHeaderCollection();
            CopyMessageHeaders(messageHeaders, originalMessage);
            messageHeaders.Set(new MimeHeader("MIME-Version", "1.0"));

            return new MimeMessage(
                messageHeaders,
                multipart,
                originalMessage.Subject,
                originalMessage.From,
                originalMessage.To,
                originalMessage.Cc,
                originalMessage.Bcc,
                originalMessage.ReplyTo,
                originalMessage.MessageId,
                originalMessage.Date,
                originalMessage.InReplyTo,
                originalMessage.References,
                originalMessage.TextBody,
                originalMessage.HtmlBody,
                originalMessage.Attachments);
        }

        /// <summary>
        ///     Creates an application/pkcs7-mime message for opaque signing
        ///     (smime-type=signed-data).
        /// </summary>
        /// <param name="originalMessage">The original message used by the operation.</param>
        /// <param name="signatureDer">The signature der used by the operation.</param>
        public static MimeMessage BuildOpaqueSigned(MimeMessage originalMessage, byte[] signatureDer)
        {
            return BuildPkcs7Mime(originalMessage, signatureDer, SMimeContentTypes.SmimeTypeSignedData, SMimeContentTypes.EnvelopeFileName);
        }

        /// <summary>
        ///     Creates an application/pkcs7-mime message for encryption
        ///     (smime-type=enveloped-data).
        /// </summary>
        /// <param name="originalMessage">The original message used by the operation.</param>
        /// <param name="envelopedDataDer">The enveloped data der used by the operation.</param>
        public static MimeMessage BuildEncrypted(MimeMessage originalMessage, byte[] envelopedDataDer)
        {
            return BuildPkcs7Mime(originalMessage, envelopedDataDer, SMimeContentTypes.SmimeTypeEnvelopedData, SMimeContentTypes.EnvelopeFileName);
        }

        private static MimeMessage BuildPkcs7Mime(
            MimeMessage originalMessage,
            byte[] derData,
            string smimeType,
            string fileName)
        {
            if (originalMessage == null)
            {
                throw new ArgumentNullException(nameof(originalMessage));
            }

            if (derData == null)
            {
                throw new ArgumentNullException(nameof(derData));
            }

            var ctParams = new MimeHeaderParameterCollection();
            ctParams.Add("smime-type", smimeType);
            ctParams.Add("name", fileName);
            var ct = new ContentType("application", "pkcs7-mime", ctParams);

            var cdParams = new MimeHeaderParameterCollection();
            cdParams.Add("filename", fileName);
            var disposition = new ContentDisposition("attachment", cdParams);

            var entityHeaders = new MimeHeaderCollection();
            entityHeaders.Add(new MimeHeader("Content-Type", FormatContentType(ct)));
            entityHeaders.Add(new MimeHeader("Content-Transfer-Encoding", "base64"));
            entityHeaders.Add(new MimeHeader("Content-Disposition", FormatDisposition(disposition)));

            var body = new MimePart(
                entityHeaders,
                ct,
                disposition,
                null,
                ContentTransferEncoding.Base64,
                derData);

            var messageHeaders = new MimeHeaderCollection();
            CopyMessageHeaders(messageHeaders, originalMessage);
            messageHeaders.Set(new MimeHeader("MIME-Version", "1.0"));

            return new MimeMessage(
                messageHeaders,
                body,
                originalMessage.Subject,
                originalMessage.From,
                originalMessage.To,
                originalMessage.Cc,
                originalMessage.Bcc,
                originalMessage.ReplyTo,
                originalMessage.MessageId,
                originalMessage.Date,
                originalMessage.InReplyTo,
                originalMessage.References,
                null,
                null,
                originalMessage.Attachments);
        }

        private static void CopyMessageHeaders(MimeHeaderCollection target, MimeMessage source)
        {
            if (source.Date.HasValue)
            {
                var sb = new StringBuilder();
                DateWriter.Write(sb, source.Date.Value);
                target.Add(new MimeHeader("Date", sb.ToString()));
            }

            if (!string.IsNullOrEmpty(source.Subject))
            {
                target.Add(new MimeHeader("Subject", source.Subject!));
            }

            if (!string.IsNullOrEmpty(source.MessageId))
            {
                target.Add(new MimeHeader("Message-ID", "<" + source.MessageId + ">"));
            }

            if (!string.IsNullOrEmpty(source.InReplyTo))
            {
                target.Add(new MimeHeader("In-Reply-To", "<" + source.InReplyTo + ">"));
            }

            if (!string.IsNullOrEmpty(source.References))
            {
                target.Add(new MimeHeader("References", source.References));
            }

            AddAddressHeader(target, "From", source.From);
            AddAddressHeader(target, "To", source.To);
            AddAddressHeader(target, "Cc", source.Cc);
            AddAddressHeader(target, "Bcc", source.Bcc);
            AddAddressHeader(target, "Reply-To", source.ReplyTo);

            // The other headers of the message stay on the message (Sender, List-*, X-*, Importance, ...): only the
            // content headers move into the signed or encrypted body, and the fields above come from the properties.
            foreach (MimeHeader header in source.Headers)
            {
                string name = header.Name;
                if (Array.Exists(CopiedFields, f => string.Equals(f, name, StringComparison.OrdinalIgnoreCase))
                    || string.Equals(name, "MIME-Version", StringComparison.OrdinalIgnoreCase)
                    || name.StartsWith("Content-", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                target.Add(new MimeHeader(name, header.Value));
            }
        }

        private static readonly string[] CopiedFields =
        {
            "Date", "Subject", "Message-ID", "In-Reply-To", "References", "From", "To", "Cc", "Bcc", "Reply-To",
        };

        private static void AddAddressHeader(MimeHeaderCollection headers, string name, InternetAddressList addresses)
        {
            if (addresses == null || addresses.Count == 0)
            {
                return;
            }

            var sb = new StringBuilder();
            AddressWriter.Write(sb, addresses);
            headers.Add(new MimeHeader(name, sb.ToString()));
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

        private static string FormatContentType(ContentType ct)
        {
            var sb = new StringBuilder();
            sb.Append(ct.MediaType).Append('/').Append(ct.MediaSubtype);

            foreach (var p in ct.Parameters)
            {
                sb.Append("; ").Append(p.Name).Append('=');
                if (NeedsQuoting(p.Value))
                {
                    sb.Append('"').Append(p.Value).Append('"');
                }
                else
                {
                    sb.Append(p.Value);
                }
            }

            return sb.ToString();
        }

        private static string FormatDisposition(ContentDisposition cd)
        {
            var sb = new StringBuilder();
            sb.Append(cd.Disposition);
            foreach (var p in cd.Parameters)
            {
                sb.Append("; ").Append(p.Name).Append('=');
                if (NeedsQuoting(p.Value))
                {
                    sb.Append('"').Append(p.Value).Append('"');
                }
                else
                {
                    sb.Append(p.Value);
                }
            }

            return sb.ToString();
        }

        private static bool NeedsQuoting(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            foreach (char c in text)
            {
                if (c == ' ' || c == ';' || c == '(' || c == ')' || c == '<' || c == '>' ||
                    c == '@' || c == ',' || c == ':' || c == '"' || c == '\\' || c == '/' ||
                    c == '[' || c == ']' || c == '?')
                {
                    return true;
                }
            }

            return false;
        }

        private static string GenerateBoundary()
        {
            return "----=_NextPart_" + Guid.NewGuid().ToString("N");
        }
    }
}
