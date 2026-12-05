namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;

    /// <summary>
    ///     Builder for constructing <see cref="MimeMessage"/> instances for writing.
    /// </summary>
    public sealed class MimeMessageBuilder
    {
        private string? subject;
        private string? messageId;
        private DateTimeOffset? date;
        private string? inReplyTo;
        private string? references;
        private string? textBody;
        private string? htmlBody;
        private Encoding? textEncoding;
        private Encoding? htmlEncoding;
        private readonly List<MailboxAddress> from = new List<MailboxAddress>();
        private readonly List<MailboxAddress> to = new List<MailboxAddress>();
        private readonly List<MailboxAddress> cc = new List<MailboxAddress>();
        private readonly List<MailboxAddress> bcc = new List<MailboxAddress>();
        private readonly List<MailboxAddress> replyTo = new List<MailboxAddress>();
        private readonly List<(string fileName, byte[] content, string? contentType)> attachments = new List<(string, byte[], string?)>();
        private readonly List<(string contentId, byte[] content, string contentType, string? fileName)> inlineAttachments = new List<(string, byte[], string, string?)>();
        private readonly List<(MimeMessage message, string? fileName)> attachedMessages = new List<(MimeMessage, string?)>();
        private readonly List<MimeHeader> customHeaders = new List<MimeHeader>();
        private MimeEntity? bodyEntity;

        /// <summary>
        ///     Sets the Subject header.
        /// </summary>
        /// <param name="subject">Specifies the subject value.</param>
        public MimeMessageBuilder Subject(string subject)
        {
            this.subject = subject;
            return this;
        }

        /// <summary>
        ///     Sets the Message-ID header.
        /// </summary>
        /// <param name="messageId">The message id identifier.</param>
        public MimeMessageBuilder MessageId(string messageId)
        {
            this.messageId = messageId;
            return this;
        }

        /// <summary>
        ///     Sets the Date header.
        /// </summary>
        /// <param name="date">Specifies the date value.</param>
        public MimeMessageBuilder Date(DateTimeOffset date)
        {
            this.date = date;
            return this;
        }

        /// <summary>
        ///     Sets the In-Reply-To header.
        /// </summary>
        /// <param name="inReplyTo">The in reply to used by the operation.</param>
        public MimeMessageBuilder InReplyTo(string inReplyTo)
        {
            this.inReplyTo = inReplyTo;
            return this;
        }

        /// <summary>
        ///     Sets the References header.
        /// </summary>
        /// <param name="references">Specifies the references value.</param>
        public MimeMessageBuilder References(string references)
        {
            this.references = references;
            return this;
        }

        /// <summary>
        ///     Adds From addresses.
        /// </summary>
        /// <param name="addresses">Specifies the addresses value.</param>
        public MimeMessageBuilder From(params MailboxAddress[] addresses)
        {
            this.from.AddRange(addresses);
            return this;
        }

        /// <summary>
        ///     Adds To addresses.
        /// </summary>
        /// <param name="addresses">Specifies the addresses value.</param>
        public MimeMessageBuilder To(params MailboxAddress[] addresses)
        {
            this.to.AddRange(addresses);
            return this;
        }

        /// <summary>
        ///     Adds Cc addresses.
        /// </summary>
        /// <param name="addresses">Specifies the addresses value.</param>
        public MimeMessageBuilder Cc(params MailboxAddress[] addresses)
        {
            this.cc.AddRange(addresses);
            return this;
        }

        /// <summary>
        ///     Adds Bcc addresses.
        /// </summary>
        /// <param name="addresses">Specifies the addresses value.</param>
        public MimeMessageBuilder Bcc(params MailboxAddress[] addresses)
        {
            this.bcc.AddRange(addresses);
            return this;
        }

        /// <summary>
        ///     Adds Reply-To addresses.
        /// </summary>
        /// <param name="addresses">Specifies the addresses value.</param>
        public MimeMessageBuilder ReplyTo(params MailboxAddress[] addresses)
        {
            this.replyTo.AddRange(addresses);
            return this;
        }

        /// <summary>
        ///     Sets the text/plain body.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        /// <param name="encoding">The encoding to use.</param>
        public MimeMessageBuilder TextBody(string text, Encoding? encoding = null)
        {
            this.textBody = text;
            this.textEncoding = encoding;
            return this;
        }

        /// <summary>
        ///     Sets the text/html body.
        /// </summary>
        /// <param name="html">Specifies the html value.</param>
        /// <param name="encoding">The encoding to use.</param>
        public MimeMessageBuilder HtmlBody(string html, Encoding? encoding = null)
        {
            this.htmlBody = html;
            this.htmlEncoding = encoding;
            return this;
        }

        /// <summary>
        ///     Adds an attachment with the specified filename and content.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        /// <param name="content">Specifies the content value.</param>
        /// <param name="contentType">The content type used by the operation.</param>
        public MimeMessageBuilder Attachment(string fileName, byte[] content, string? contentType = null)
        {
            this.attachments.Add((fileName, content, contentType));
            return this;
        }

        /// <summary>
        ///     Adds an inline attachment with the specified Content-ID.
        /// </summary>
        /// <param name="contentId">The content id identifier.</param>
        /// <param name="content">Specifies the content value.</param>
        /// <param name="contentType">The content type used by the operation.</param>
        /// <param name="fileName">The file name of the part (optional).</param>
        public MimeMessageBuilder InlineAttachment(string contentId, byte[] content, string contentType, string? fileName = null)
        {
            this.inlineAttachments.Add((contentId, content, contentType, fileName));
            return this;
        }

        /// <summary>
        ///     Attaches a message as a <c>message/rfc822</c> part (a forwarded message).
        /// </summary>
        /// <param name="message">The message to attach.</param>
        /// <param name="fileName">The file name of the part (for example <c>forwarded.eml</c>), or null.</param>
        public MimeMessageBuilder AttachMessage(MimeMessage message, string? fileName = null)
        {
            this.attachedMessages.Add((message ?? throw new ArgumentNullException(nameof(message)), fileName));
            return this;
        }

        /// <summary>
        ///     Adds a custom header.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public MimeMessageBuilder Header(string name, string value)
        {
            this.customHeaders.Add(new MimeHeader(name, value));
            return this;
        }

        /// <summary>
        ///     Sets the body entity directly. When set, this entity is used as the message
        ///     body verbatim and the text/HTML/attachment builders are ignored. Used by
        ///     S/MIME to construct multipart/signed and application/pkcs7-mime messages.
        /// </summary>
        /// <param name="body">Specifies the body value.</param>
        public MimeMessageBuilder Body(MimeEntity body)
        {
            this.bodyEntity = body ?? throw new ArgumentNullException(nameof(body));
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="MimeMessage"/>.
        /// </summary>
        public MimeMessage Build()
        {
            var headers = new MimeHeaderCollection();
            var attachmentList = new List<MimeAttachment>();

            if (this.date.HasValue)
            {
                headers.Add(new MimeHeader("Date", FormatDate(this.date.Value)));
            }

            if (this.subject != null)
            {
                headers.Add(new MimeHeader("Subject", this.subject));
            }

            if (this.messageId != null)
            {
                headers.Add(new MimeHeader("Message-ID", "<" + this.messageId + ">"));
            }

            if (this.inReplyTo != null)
            {
                headers.Add(new MimeHeader("In-Reply-To", "<" + this.inReplyTo + ">"));
            }

            if (this.references != null)
            {
                headers.Add(new MimeHeader("References", this.references));
            }

            AddAddressHeader(headers, "From", this.from);
            AddAddressHeader(headers, "To", this.to);
            AddAddressHeader(headers, "Cc", this.cc);
            AddAddressHeader(headers, "Bcc", this.bcc);
            AddAddressHeader(headers, "Reply-To", this.replyTo);

            headers.Add(new MimeHeader("MIME-Version", "1.0"));

            foreach (var h in this.customHeaders)
            {
                headers.Add(h);
            }

            MimeEntity body = this.bodyEntity ?? BuildBody(headers, attachmentList);

            return new MimeMessage(
                headers,
                body,
                this.subject,
                new InternetAddressList(this.from),
                new InternetAddressList(this.to),
                new InternetAddressList(this.cc),
                new InternetAddressList(this.bcc),
                new InternetAddressList(this.replyTo),
                this.messageId,
                this.date,
                this.inReplyTo,
                this.references,
                this.textBody,
                this.htmlBody,
                attachmentList);
        }

        private MimeEntity BuildBody(MimeHeaderCollection headers, List<MimeAttachment> attachments)
        {
            bool hasText = this.textBody != null;
            bool hasHtml = this.htmlBody != null;
            bool hasAttachments = this.attachments.Count > 0 || this.attachedMessages.Count > 0;
            bool hasInline = this.inlineAttachments.Count > 0;

            if (!hasText && !hasHtml && !hasAttachments && !hasInline)
            {
                return CreateTextPart("plain", string.Empty, Encoding.UTF8);
            }

            if (hasText && !hasHtml && !hasAttachments && !hasInline)
            {
                return CreateTextPart("plain", this.textBody!, this.textEncoding ?? Encoding.UTF8);
            }

            if (!hasText && hasHtml && !hasAttachments && !hasInline)
            {
                return CreateTextPart("html", this.htmlBody!, this.htmlEncoding ?? Encoding.UTF8);
            }

            // The shape of a message that is made for a mail program: mixed( related( alternative( text, html ), inline
            // images ), attachments ), with the levels that are not needed left out.
            MimeEntity? core = null;
            if (hasText && hasHtml)
            {
                core = CreateMultipart(GenerateBoundary(), "alternative", new List<MimeEntity>
                {
                    CreateTextPart("plain", this.textBody!, this.textEncoding ?? Encoding.UTF8),
                    CreateTextPart("html", this.htmlBody!, this.htmlEncoding ?? Encoding.UTF8),
                });
            }
            else if (hasText)
            {
                core = CreateTextPart("plain", this.textBody!, this.textEncoding ?? Encoding.UTF8);
            }
            else if (hasHtml)
            {
                core = CreateTextPart("html", this.htmlBody!, this.htmlEncoding ?? Encoding.UTF8);
            }

            var mixedParts = new List<MimeEntity>();
            var inlineParts = new List<MimeEntity>();
            foreach (var (contentId, content, contentType, fileName) in this.inlineAttachments)
            {
                var part = CreateMimePart(fileName, content, contentType, true, contentId);
                inlineParts.Add(part);
                attachments.Add(new MimeAttachment(fileName, contentId, part.ContentType, content, true));
            }

            if (core != null && hasHtml && inlineParts.Count > 0)
            {
                // The images belong to the HTML body: multipart/related (RFC 2387).
                var relatedParts = new List<MimeEntity> { core };
                relatedParts.AddRange(inlineParts);
                mixedParts.Add(CreateMultipart(GenerateBoundary(), "related", relatedParts));
            }
            else
            {
                if (core != null)
                {
                    mixedParts.Add(core);
                }

                mixedParts.AddRange(inlineParts);
            }

            foreach (var (fileName, content, contentType) in this.attachments)
            {
                var part = CreateMimePart(fileName, content, contentType, false, null);
                mixedParts.Add(part);
                attachments.Add(new MimeAttachment(fileName, null, part.ContentType, content, false));
            }

            foreach (var (message, fileName) in this.attachedMessages)
            {
                mixedParts.Add(CreateMessagePart(message, fileName));
            }

            string boundary = GenerateBoundary();
            var contentTypeParams = new MimeHeaderParameterCollection();
            contentTypeParams.Add("boundary", boundary);
            var ct = new ContentType("multipart", "mixed", contentTypeParams);

            return new Multipart(headers, ct, null, null, ContentTransferEncoding.Binary, boundary, mixedParts);
        }

        private MessagePart CreateMessagePart(MimeMessage message, string? fileName)
        {
            var ct = new ContentType("message", "rfc822", new MimeHeaderParameterCollection());
            var cdParams = new MimeHeaderParameterCollection();
            if (fileName != null)
            {
                cdParams.Add("filename", fileName);
            }

            var disposition = new ContentDisposition("attachment", cdParams);
            var entityHeaders = new MimeHeaderCollection();
            entityHeaders.Add(new MimeHeader("Content-Type", FormatContentType(ct)));
            entityHeaders.Add(new MimeHeader("Content-Disposition", FormatDisposition(disposition)));
            return new MessagePart(entityHeaders, ct, disposition, null, ContentTransferEncoding.EightBit, message);
        }

        private TextPart CreateTextPart(string subtype, string text, Encoding encoding)
        {
            var ctParams = new MimeHeaderParameterCollection();
            ctParams.Add("charset", encoding.HeaderName);
            var ct = new ContentType("text", subtype, ctParams);

            var entityHeaders = new MimeHeaderCollection();
            entityHeaders.Add(new MimeHeader("Content-Type", FormatContentType(ct)));
            entityHeaders.Add(new MimeHeader("Content-Transfer-Encoding", "7bit"));

            bool isAscii = true;
            foreach (char c in text)
            {
                if (c > 127)
                {
                    isAscii = false;
                    break;
                }
            }

            var encoding2 = isAscii ? Encoding.ASCII : encoding;
            return new TextPart(entityHeaders, ct, null, null, ContentTransferEncoding.SevenBit, text, encoding2);
        }

        private MimePart CreateMimePart(string? fileName, byte[] content, string? contentType, bool inline, string? contentId)
        {
            string mediaType;
            string mediaSubtype;
            if (!string.IsNullOrEmpty(contentType))
            {
                int slash = contentType.IndexOf('/');
                if (slash >= 0)
                {
                    mediaType = contentType.Substring(0, slash);
                    mediaSubtype = contentType.Substring(slash + 1);
                }
                else
                {
                    mediaType = "application";
                    mediaSubtype = "octet-stream";
                }
            }
            else
            {
                mediaType = "application";
                mediaSubtype = "octet-stream";
            }

            var ctParams = new MimeHeaderParameterCollection();
            if (fileName != null)
            {
                ctParams.Add("name", fileName);
            }

            var ct = new ContentType(mediaType, mediaSubtype, ctParams);

            var cdParams = new MimeHeaderParameterCollection();
            if (fileName != null)
            {
                cdParams.Add("filename", fileName);
            }

            var disposition = new ContentDisposition(inline ? "inline" : "attachment", cdParams);

            var entityHeaders = new MimeHeaderCollection();
            entityHeaders.Add(new MimeHeader("Content-Type", FormatContentType(ct)));
            entityHeaders.Add(new MimeHeader("Content-Transfer-Encoding", "base64"));
            entityHeaders.Add(new MimeHeader("Content-Disposition", FormatDisposition(disposition)));
            if (contentId != null)
            {
                entityHeaders.Add(new MimeHeader("Content-ID", "<" + contentId + ">"));
            }

            return new MimePart(entityHeaders, ct, disposition, contentId, ContentTransferEncoding.Base64, content);
        }

        private Multipart CreateMultipart(string boundary, string subtype, List<MimeEntity> parts)
        {
            var ctParams = new MimeHeaderParameterCollection();
            ctParams.Add("boundary", boundary);
            var ct = new ContentType("multipart", subtype, ctParams);

            var entityHeaders = new MimeHeaderCollection();
            entityHeaders.Add(new MimeHeader("Content-Type", FormatContentType(ct)));

            return new Multipart(entityHeaders, ct, null, null, ContentTransferEncoding.Binary, boundary, parts);
        }

        private static string FormatContentType(ContentType ct)
        {
            var sb = new StringBuilder();
            sb.Append(ct.MediaType).Append('/').Append(ct.MediaSubtype);
            if (ct.Charset != null)
            {
                sb.Append("; charset=").Append(ct.Charset);
            }

            if (ct.Boundary != null)
            {
                sb.Append("; boundary=\"").Append(ct.Boundary).Append("\"");
            }

            if (ct.Name != null)
            {
                sb.Append("; name=\"").Append(ct.Name).Append("\"");
            }

            return sb.ToString();
        }

        private static string FormatDisposition(ContentDisposition cd)
        {
            var sb = new StringBuilder();
            sb.Append(cd.Disposition);
            if (cd.FileName != null)
            {
                sb.Append("; filename=\"").Append(cd.FileName).Append("\"");
            }

            return sb.ToString();
        }

        private static void AddAddressHeader(MimeHeaderCollection headers, string name, List<MailboxAddress> addresses)
        {
            if (addresses.Count == 0)
            {
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < addresses.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }

                var addr = addresses[i];
                if (!string.IsNullOrEmpty(addr.Name))
                {
                    sb.Append(addr.Name).Append(" <").Append(addr.Address).Append('>');
                }
                else
                {
                    sb.Append(addr.Address);
                }
            }

            headers.Add(new MimeHeader(name, sb.ToString()));
        }

        private static string FormatDate(DateTimeOffset date)
        {
            var sb = new StringBuilder();
            Writing.DateWriter.Write(sb, date);
            return sb.ToString();
        }

        private static string GenerateBoundary()
        {
            return "----=_NextPart_" + Guid.NewGuid().ToString("N");
        }
    }
}
