namespace DRIT.Mail.Rfc.Mime
{
    /// <summary>
    ///     Base class for a MIME entity (RFC 2045 §2.4). A node in the body tree of a message.
    /// </summary>
    public abstract class MimeEntity
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeEntity"/> class.
        /// </summary>
        protected MimeEntity(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? contentDisposition,
            string? contentId,
            ContentTransferEncoding transferEncoding)
        {
            this.Headers = headers;
            this.ContentType = contentType;
            this.ContentDisposition = contentDisposition;
            this.ContentId = contentId;
            this.TransferEncoding = transferEncoding;
        }

        /// <summary>
        ///     Gets the headers of this entity.
        /// </summary>
        public MimeHeaderCollection Headers { get; }

        /// <summary>
        ///     Gets the Content-Type of this entity.
        /// </summary>
        public ContentType ContentType { get; }

        /// <summary>
        ///     Gets the Content-Disposition of this entity, or null if not specified.
        /// </summary>
        public ContentDisposition? ContentDisposition { get; }

        /// <summary>
        ///     Gets the Content-ID of this entity, or null if not specified.
        /// </summary>
        public string? ContentId { get; }

        /// <summary>
        ///     Gets the Content-Transfer-Encoding of this entity.
        /// </summary>
        public ContentTransferEncoding TransferEncoding { get; }
    }
}