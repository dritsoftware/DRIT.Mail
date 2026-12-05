namespace DRIT.Mail.Rfc.Mime
{
    using System;

    /// <summary>
    ///     A convenience wrapper for a MIME attachment, providing easy access to the filename,
    ///     content ID, content type, and decoded content bytes.
    /// </summary>
    public sealed class MimeAttachment
    {
        private readonly byte[] content;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeAttachment"/> class.
        /// </summary>
        public MimeAttachment(
            string? fileName,
            string? contentId,
            ContentType contentType,
            byte[] content,
            bool isInline)
        {
            this.FileName = fileName;
            this.ContentId = contentId;
            this.ContentType = contentType;
            this.content = content ?? Array.Empty<byte>();
            this.IsInline = isInline;
        }

        /// <summary>
        ///     Gets the filename of the attachment, or null if not specified.
        /// </summary>
        public string? FileName { get; }

        /// <summary>
        ///     Gets the Content-ID of the attachment (for inline references), or null if not specified.
        /// </summary>
        public string? ContentId { get; }

        /// <summary>
        ///     Gets the Content-Type of the attachment.
        /// </summary>
        public ContentType ContentType { get; }

        /// <summary>
        ///     Gets a value indicating whether this is an inline attachment.
        /// </summary>
        public bool IsInline { get; }

        /// <summary>
        ///     Gets the decoded content bytes of the attachment.
        /// </summary>
        public byte[] GetContent()
        {
            return this.content;
        }
    }
}
