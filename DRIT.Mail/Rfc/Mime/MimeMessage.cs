namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Rfc.Mime.Parsing;

    /// <summary>
    ///     A complete MIME message (RFC 5322). Immutable after parsing.
    ///     Construct via <see cref="MimeMessageBuilder"/> for writing.
    /// </summary>
    public sealed class MimeMessage
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeMessage"/> class.
        /// </summary>
        public MimeMessage(
            MimeHeaderCollection headers,
            MimeEntity body,
            string? subject,
            InternetAddressList from,
            InternetAddressList to,
            InternetAddressList cc,
            InternetAddressList bcc,
            InternetAddressList replyTo,
            string? messageId,
            DateTimeOffset? date,
            string? inReplyTo,
            string? references,
            string? textBody,
            string? htmlBody,
            IReadOnlyList<MimeAttachment> attachments)
        {
            this.Headers = headers;
            this.Body = body;
            this.Subject = subject;
            this.From = from;
            this.To = to;
            this.Cc = cc;
            this.Bcc = bcc;
            this.ReplyTo = replyTo;
            this.MessageId = messageId;
            this.Date = date;
            this.InReplyTo = inReplyTo;
            this.References = references;
            this.TextBody = textBody;
            this.HtmlBody = htmlBody;
            this.Attachments = attachments;
        }

        /// <summary>
        ///     Gets all headers of this message.
        /// </summary>
        public MimeHeaderCollection Headers { get; }

        /// <summary>
        ///     Gets the body entity of this message.
        /// </summary>
        public MimeEntity Body { get; }

        /// <summary>
        ///     Gets the Subject header value, or null if not present.
        /// </summary>
        public string? Subject { get; }

        /// <summary>
        ///     Gets the From address list.
        /// </summary>
        public InternetAddressList From { get; }

        /// <summary>
        ///     Gets the To address list.
        /// </summary>
        public InternetAddressList To { get; }

        /// <summary>
        ///     Gets the Cc address list.
        /// </summary>
        public InternetAddressList Cc { get; }

        /// <summary>
        ///     Gets the Bcc address list.
        /// </summary>
        public InternetAddressList Bcc { get; }

        /// <summary>
        ///     Gets the Reply-To address list.
        /// </summary>
        public InternetAddressList ReplyTo { get; }

        /// <summary>
        ///     Gets the Message-ID header value, or null if not present.
        /// </summary>
        public string? MessageId { get; }

        /// <summary>
        ///     Gets the Date header value, or null if not present.
        /// </summary>
        public DateTimeOffset? Date { get; }

        /// <summary>
        ///     Gets the In-Reply-To header value, or null if not present.
        /// </summary>
        public string? InReplyTo { get; }

        /// <summary>
        ///     Gets the References header value, or null if not present.
        /// </summary>
        public string? References { get; }

        /// <summary>
        ///     Gets the decoded text body (first text/plain part), or null if not present.
        /// </summary>
        public string? TextBody { get; }

        /// <summary>
        ///     Gets the decoded HTML body (first text/html part), or null if not present.
        /// </summary>
        public string? HtmlBody { get; }

        /// <summary>
        ///     Gets the attachments of this message.
        /// </summary>
        public IReadOnlyList<MimeAttachment> Attachments { get; }

        /// <summary>
        ///     Loads a <see cref="MimeMessage"/> from the specified file.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        public static MimeMessage Load(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.OpenRead(fileName);
            return Load(stream);
        }

        /// <summary>
        ///     Loads a <see cref="MimeMessage"/> from the specified stream.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public static MimeMessage Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var reader = new MimeReader(stream);
            return reader.ReadMessage();
        }

        /// <summary>
        ///     Writes this message to the specified stream.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public void Write(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var writer = new MimeWriter(stream, true);
            writer.WriteMessage(this);
        }

        /// <summary>
        ///     Writes this message to the specified file.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        public void Write(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.Create(fileName);
            this.Write(stream);
        }
    }
}
