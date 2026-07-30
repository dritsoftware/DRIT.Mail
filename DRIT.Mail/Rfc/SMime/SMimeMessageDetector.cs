namespace DRIT.Mail.Rfc.SMime
{
    using System;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Detects S/MIME message structures (RFC 5751 §3). Identifies detached signed
    ///     (multipart/signed), opaque signed, and encrypted (application/pkcs7-mime)
    ///     messages.
    /// </summary>
    internal static class SMimeMessageDetector
    {
        /// <summary>
        ///     Determines the S/MIME structure of a message.
        /// </summary>
        public static SMimeMessageKind Detect(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            return DetectEntity(message.Body);
        }

        /// <summary>
        ///     Determines the S/MIME structure of a body entity.
        /// </summary>
        public static SMimeMessageKind DetectEntity(MimeEntity entity)
        {
            if (entity == null)
            {
                return SMimeMessageKind.None;
            }

            if (entity is Multipart multipart)
            {
                if (string.Equals(multipart.ContentType.MediaSubtype, "signed", StringComparison.OrdinalIgnoreCase))
                {
                    string? protocol = multipart.ContentType.Parameters["protocol"];
                    if (protocol != null &&
                        string.Equals(protocol.Trim('"'), SMimeContentTypes.SignedDataProtocol, StringComparison.OrdinalIgnoreCase))
                    {
                        return SMimeMessageKind.DetachedSigned;
                    }
                }

                return SMimeMessageKind.None;
            }

            if (string.Equals(entity.ContentType.MediaType, "application", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(entity.ContentType.MediaSubtype, "pkcs7-mime", StringComparison.OrdinalIgnoreCase))
            {
                string? smimeType = entity.ContentType.Parameters["smime-type"];
                if (smimeType != null)
                {
                    smimeType = smimeType.Trim('"');
                    if (string.Equals(smimeType, SMimeContentTypes.SmimeTypeEnvelopedData, StringComparison.OrdinalIgnoreCase))
                    {
                        return SMimeMessageKind.Encrypted;
                    }

                    if (string.Equals(smimeType, SMimeContentTypes.SmimeTypeSignedData, StringComparison.OrdinalIgnoreCase))
                    {
                        return SMimeMessageKind.OpaqueSigned;
                    }
                }

                // An application/pkcs7-mime without a recognized smime-type is treated as
                // unknown rather than None, since it is still an S/MIME-typed entity.
                return SMimeMessageKind.UnknownPkcs7Mime;
            }

            return SMimeMessageKind.None;
        }
    }
}