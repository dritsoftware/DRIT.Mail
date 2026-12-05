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
        /// <param name="message">The message to process.</param>
        public static SMimeMessageKind Detect(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            return DetectEntity(message.Body);
        }

        /// <summary>
        ///     True for <c>application/pkcs7-signature</c> and the older <c>application/x-pkcs7-signature</c>
        ///     (RFC 8551 §3.2.1: receiving agents should accept the x- names).
        /// </summary>
        internal static bool IsPkcs7SignatureType(string mediaType)
        {
            return string.Equals(mediaType, SMimeContentTypes.SignedDataProtocol, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(mediaType, "application/x-pkcs7-signature", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsPkcs7MimeSubtype(string subtype)
        {
            return string.Equals(subtype, "pkcs7-mime", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(subtype, "x-pkcs7-mime", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        ///     Determines the S/MIME structure of a body entity.
        /// </summary>
        /// <param name="entity">Specifies the entity value.</param>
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
                    if (protocol != null && IsPkcs7SignatureType(protocol.Trim('"').Trim()))
                    {
                        return SMimeMessageKind.DetachedSigned;
                    }
                }

                return SMimeMessageKind.None;
            }

            if (string.Equals(entity.ContentType.MediaType, "application", StringComparison.OrdinalIgnoreCase) &&
                IsPkcs7MimeSubtype(entity.ContentType.MediaSubtype))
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
