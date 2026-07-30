namespace DRIT.Mail.Rfc.Mime
{
    /// <summary>
    ///     Specifies the subtype of a multipart MIME entity (RFC 2046 §5.1).
    /// </summary>
    public enum MultipartSubtype
    {
        /// <summary>
        ///     multipart/mixed (RFC 2046 §5.1.3).
        /// </summary>
        Mixed,

        /// <summary>
        ///     multipart/alternative (RFC 2046 §5.1.4).
        /// </summary>
        Alternative,

        /// <summary>
        ///     multipart/related (RFC 2387).
        /// </summary>
        Related,

        /// <summary>
        ///     multipart/digest (RFC 2046 §5.1.5).
        /// </summary>
        Digest,

        /// <summary>
        ///     multipart/parallel (RFC 2046 §5.1.6).
        /// </summary>
        Parallel,

        /// <summary>
        ///     multipart/report (RFC 6522).
        /// </summary>
        Report,

        /// <summary>
        ///     multipart/signed (RFC 1847).
        /// </summary>
        Signed,

        /// <summary>
        ///     multipart/encrypted (RFC 1847).
        /// </summary>
        Encrypted,

        /// <summary>
        ///     Any other multipart subtype not explicitly listed.
        /// </summary>
        Other,
    }
}