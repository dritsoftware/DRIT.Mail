namespace DRIT.Mail.Rfc.SMime
{
    /// <summary>
    ///     S/MIME content type and parameter constants (RFC 5751 §3).
    /// </summary>
    public static class SMimeContentTypes
    {
        /// <summary>
        ///     The media type for the protocol parameter of a multipart/signed message
        ///     and for the detached signature part: <c>application/pkcs7-signature</c>.
        /// </summary>
        public const string SignedDataProtocol = "application/pkcs7-signature";

        /// <summary>
        ///     The media type for opaque signed and encrypted S/MIME messages:
        ///     <c>application/pkcs7-mime</c>.
        /// </summary>
        public const string MimeEnvelopedData = "application/pkcs7-mime";

        /// <summary>
        ///     The <c>smime-type</c> parameter value for an encrypted (enveloped) message.
        /// </summary>
        public const string SmimeTypeEnvelopedData = "enveloped-data";

        /// <summary>
        ///     The <c>smime-type</c> parameter value for an opaque signed message.
        /// </summary>
        public const string SmimeTypeSignedData = "signed-data";

        /// <summary>
        ///     The <c>smime-type</c> parameter value for a compressed-data message.
        /// </summary>
        public const string SmimeTypeCompressedData = "compressed-data";

        /// <summary>
        ///     The <c>smime-type</c> parameter value for a certs-only message.
        /// </summary>
        public const string SmimeTypeCertsOnly = "certs-only";

        /// <summary>
        ///     The default filename for an S/MIME signature attachment.
        /// </summary>
        public const string SignatureFileName = "smime.p7s";

        /// <summary>
        ///     The default filename for an opaque signed or encrypted S/MIME attachment.
        /// </summary>
        public const string EnvelopeFileName = "smime.p7m";
    }
}
