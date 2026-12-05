namespace DRIT.Mail.Rfc.Mime
{
    /// <summary>
    ///     An embedded message MIME entity (<c>message/rfc822</c>, RFC 2046 §5.2.1).
    ///     Contains a full <see cref="MimeMessage"/>.
    /// </summary>
    public sealed class MessagePart : MimeEntity
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MessagePart"/> class.
        /// </summary>
        public MessagePart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? contentDisposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            MimeMessage message)
            : base(headers, contentType, contentDisposition, contentId, transferEncoding)
        {
            this.Message = message;
        }

        /// <summary>
        ///     Gets the embedded message.
        /// </summary>
        public MimeMessage Message { get; }

        /// <summary>The bytes of the message after the transfer decoding.</summary>
        internal byte[]? DecodedBytes { get; set; }
    }
}
