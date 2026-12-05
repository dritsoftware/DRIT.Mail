namespace DRIT.Mail.Rfc.Mime
{
    using System;

    /// <summary>
    ///     A binary attachment MIME entity (e.g. <c>image/png</c>, <c>application/pdf</c>).
    ///     The content is stored as decoded bytes.
    /// </summary>
    public sealed class MimePart : MimeEntity
    {
        private readonly byte[] content;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimePart"/> class.
        /// </summary>
        public MimePart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? contentDisposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            byte[] content)
            : base(headers, contentType, contentDisposition, contentId, transferEncoding)
        {
            this.content = content ?? Array.Empty<byte>();
        }

        /// <summary>
        ///     Gets the filename from Content-Disposition (or Content-Type name parameter),
        ///     or null if not specified.
        /// </summary>
        public string? FileName => this.ContentDisposition?.FileName ?? this.ContentType.Name;

        /// <summary>
        ///     Gets a value indicating whether this part is an attachment.
        /// </summary>
        public bool IsAttachment => this.ContentDisposition?.IsAttachment ?? false;

        /// <summary>
        ///     Gets a value indicating whether this part is inline.
        /// </summary>
        public bool IsInline => this.ContentDisposition?.IsInline ?? false;

        /// <summary>
        ///     Gets the decoded content bytes.
        /// </summary>
        public byte[] GetContent()
        {
            return this.content;
        }
    }
}
