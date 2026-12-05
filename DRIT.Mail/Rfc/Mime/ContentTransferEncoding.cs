namespace DRIT.Mail.Rfc.Mime
{
    /// <summary>
    ///     Specifies the Content-Transfer-Encoding of a MIME entity (RFC 2045 §6).
    /// </summary>
    public enum ContentTransferEncoding
    {
        /// <summary>
        ///     7-bit ASCII content. No decoding needed.
        /// </summary>
        SevenBit,

        /// <summary>
        ///     8-bit content. No decoding needed.
        /// </summary>
        EightBit,

        /// <summary>
        ///     Binary content. No decoding needed.
        /// </summary>
        Binary,

        /// <summary>
        ///     Quoted-Printable encoding (RFC 2045 §6.7).
        /// </summary>
        QuotedPrintable,

        /// <summary>
        ///     Base64 encoding (RFC 2045 §6.8).
        /// </summary>
        Base64,

        /// <summary>
        ///     uuencode encoding (legacy).
        /// </summary>
        UUEncode,

        /// <summary>
        ///     Any other encoding not recognized by this library.
        /// </summary>
        Other,
    }
}
