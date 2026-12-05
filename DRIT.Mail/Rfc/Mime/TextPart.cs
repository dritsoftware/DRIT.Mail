namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.Text;

    /// <summary>
    ///     A text MIME entity (RFC 2046 §4.1) such as <c>text/plain</c>, <c>text/html</c>, or
    ///     <c>text/rtf</c>. The text content is decoded and stored as a string.
    /// </summary>
    public sealed class TextPart : MimeEntity
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="TextPart"/> class.
        /// </summary>
        public TextPart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? contentDisposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            string text,
            Encoding encoding)
            : base(headers, contentType, contentDisposition, contentId, transferEncoding)
        {
            this.Text = text;
            this.Encoding = encoding;
        }

        /// <summary>
        ///     Gets the decoded text content.
        /// </summary>
        public string Text { get; }

        /// <summary>The bytes of the part after the transfer decoding (what an attachment has to keep).</summary>
        internal byte[]? DecodedBytes { get; set; }

        /// <summary>
        ///     Gets the charset encoding used to decode the text.
        /// </summary>
        public Encoding Encoding { get; }

        /// <summary>
        ///     Gets a value indicating whether this is <c>text/html</c>.
        /// </summary>
        public bool IsHtml => string.Equals(this.ContentType.MediaSubtype, "html", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Gets a value indicating whether this is <c>text/plain</c>.
        /// </summary>
        public bool IsPlain => string.Equals(this.ContentType.MediaSubtype, "plain", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Gets a value indicating whether this is <c>text/rtf</c>.
        /// </summary>
        public bool IsRtf => string.Equals(this.ContentType.MediaSubtype, "rtf", StringComparison.OrdinalIgnoreCase);
    }
}
