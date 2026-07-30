namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;
    using DRIT.Mail.Rfc.Mime.Writing;

    /// <summary>
    ///     Writes MIME messages and entities to a stream in RFC 5322/2045-compliant format.
    /// </summary>
    public sealed class MimeWriter : IDisposable
    {
        private readonly Stream stream;
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeWriter"/> class.
        /// </summary>
        public MimeWriter(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeWriter"/> class.
        /// </summary>
        public MimeWriter(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Writes a complete <see cref="MimeMessage"/> to the stream.
        /// </summary>
        public void WriteMessage(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            var sb = new StringBuilder();
            WriteMessageHeaders(sb, message);
            WriteEntityHeaders(sb, message.Body);
            WriteEntityBody(sb, message.Body);

            byte[] bytes = Encoding.ASCII.GetBytes(sb.ToString());
            this.stream.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        ///     Writes a single <see cref="MimeEntity"/> to the stream.
        /// </summary>
        public void WriteEntity(MimeEntity entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            var sb = new StringBuilder();
            WriteEntity(sb, entity);
            byte[] bytes = Encoding.ASCII.GetBytes(sb.ToString());
            this.stream.Write(bytes, 0, bytes.Length);
        }

        internal static void WriteMessageHeaders(StringBuilder sb, MimeMessage message)
        {
            if (message.Date.HasValue)
            {
                HeaderWriter.Write(sb, "Date", FormatDate(message.Date.Value));
            }

            if (!string.IsNullOrEmpty(message.Subject))
            {
                HeaderWriter.Write(sb, "Subject", EncodeHeader(message.Subject!));
            }

            if (!string.IsNullOrEmpty(message.MessageId))
            {
                HeaderWriter.Write(sb, "Message-ID", "<" + message.MessageId + ">");
            }

            if (!string.IsNullOrEmpty(message.InReplyTo))
            {
                HeaderWriter.Write(sb, "In-Reply-To", "<" + message.InReplyTo + ">");
            }

            if (!string.IsNullOrEmpty(message.References))
            {
                HeaderWriter.Write(sb, "References", message.References);
            }

            WriteAddressHeader(sb, "From", message.From);
            WriteAddressHeader(sb, "To", message.To);
            WriteAddressHeader(sb, "Cc", message.Cc);
            WriteAddressHeader(sb, "Bcc", message.Bcc);
            WriteAddressHeader(sb, "Reply-To", message.ReplyTo);

            // Write MIME-Version if not already present
            if (!message.Headers.Contains("MIME-Version"))
            {
                HeaderWriter.Write(sb, "MIME-Version", "1.0");
            }

            // Write any remaining headers not already written
            foreach (var header in message.Headers)
            {
                string name = header.Name;
                if (IsCoreHeader(name))
                {
                    continue;
                }

                HeaderWriter.Write(sb, name, header.Value);
            }
        }

        internal static void WriteEntity(StringBuilder sb, MimeEntity entity)
        {
            WriteEntityHeaders(sb, entity);
            WriteEntityBody(sb, entity);
        }

        internal static void WriteEntityBody(StringBuilder sb, MimeEntity entity)
        {
            switch (entity)
            {
                case TextPart textPart:
                    WriteTextPartBody(sb, textPart);
                    break;
                case MimePart mimePart:
                    WriteMimePartBody(sb, mimePart);
                    break;
                case Multipart multipart:
                    MultipartWriter.Write(sb, multipart);
                    break;
                case MessagePart messagePart:
                    WriteMessagePartBody(sb, messagePart);
                    break;
            }
        }

        private static void WriteEntityHeaders(StringBuilder sb, MimeEntity entity)
        {
            // Content-Type
            var ct = entity.ContentType;
            var ctSb = new StringBuilder();
            ctSb.Append(ct.MediaType).Append('/').Append(ct.MediaSubtype);
            AppendParameters(ctSb, ct.Parameters, new[] { "charset", "boundary", "name" });
            HeaderWriter.Write(sb, "Content-Type", ctSb.ToString());

            // Content-Transfer-Encoding (not for multipart per RFC 2046 §5.1)
            if (!(entity is Multipart))
            {
                HeaderWriter.Write(sb, "Content-Transfer-Encoding", FormatTransferEncoding(entity.TransferEncoding));
            }

            // Content-Disposition
            if (entity.ContentDisposition != null)
            {
                var cdSb = new StringBuilder();
                cdSb.Append(entity.ContentDisposition.Disposition);
                AppendParameters(cdSb, entity.ContentDisposition.Parameters, new[] { "filename", "size", "creation-date", "modification-date", "read-date" });
                HeaderWriter.Write(sb, "Content-Disposition", cdSb.ToString());
            }

            // Content-ID
            if (!string.IsNullOrEmpty(entity.ContentId))
            {
                HeaderWriter.Write(sb, "Content-ID", "<" + entity.ContentId + ">");
            }

            sb.Append("\r\n");
        }

        private static void AppendParameters(StringBuilder sb, MimeHeaderParameterCollection parameters, string[] ordered)
        {
            if (parameters == null)
            {
                return;
            }

            foreach (string name in ordered)
            {
                string? value = parameters[name];
                if (value != null)
                {
                    sb.Append("; ").Append(name).Append('=');
                    if (NeedsQuoting(value))
                    {
                        sb.Append('"').Append(value).Append('"');
                    }
                    else
                    {
                        sb.Append(value);
                    }
                }
            }

            foreach (var p in parameters)
            {
                bool skip = false;
                foreach (string name in ordered)
                {
                    if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        skip = true;
                        break;
                    }
                }

                if (!skip)
                {
                    sb.Append("; ").Append(p.Name).Append('=');
                    if (NeedsQuoting(p.Value))
                    {
                        sb.Append('"').Append(p.Value).Append('"');
                    }
                    else
                    {
                        sb.Append(p.Value);
                    }
                }
            }
        }

        private static void WriteTextPartBody(StringBuilder sb, TextPart textPart)
        {
            byte[] bytes = textPart.Encoding.GetBytes(textPart.Text);
            string encoded = EncodeBody(bytes, textPart.TransferEncoding);
            sb.Append(encoded);
            if (!encoded.EndsWith("\r\n"))
            {
                sb.Append("\r\n");
            }
        }

        private static void WriteMimePartBody(StringBuilder sb, MimePart mimePart)
        {
            byte[] content = mimePart.GetContent();
            string encoded = EncodeBody(content, mimePart.TransferEncoding);
            sb.Append(encoded);
            if (!encoded.EndsWith("\r\n"))
            {
                sb.Append("\r\n");
            }
        }

        private static void WriteMessagePartBody(StringBuilder sb, MessagePart messagePart)
        {
            using var ms = new MemoryStream();
            messagePart.Message.Write(ms);
            byte[] bytes = ms.ToArray();
            sb.Append(Encoding.ASCII.GetString(bytes));
        }

        private static string EncodeBody(byte[] data, ContentTransferEncoding encoding)
        {
            switch (encoding)
            {
                case ContentTransferEncoding.Base64:
                    return Base64Encoder.Encode(data);
                case ContentTransferEncoding.QuotedPrintable:
                    return QuotedPrintableEncoder.Encode(data);
                default:
                    return Encoding.ASCII.GetString(data);
            }
        }

        private static void WriteAddressHeader(StringBuilder sb, string name, InternetAddressList addresses)
        {
            if (addresses == null || addresses.Count == 0)
            {
                return;
            }

            var value = new StringBuilder();
            AddressWriter.Write(value, addresses);
            HeaderWriter.Write(sb, name, value.ToString());
        }

        private static string FormatDate(DateTimeOffset date)
        {
            var sb = new StringBuilder();
            DateWriter.Write(sb, date);
            return sb.ToString();
        }

        private static string EncodeHeader(string value)
        {
            return EncodedWordEncoder.Encode(value);
        }

        private static string FormatTransferEncoding(ContentTransferEncoding encoding)
        {
            switch (encoding)
            {
                case ContentTransferEncoding.SevenBit:
                    return "7bit";
                case ContentTransferEncoding.EightBit:
                    return "8bit";
                case ContentTransferEncoding.Binary:
                    return "binary";
                case ContentTransferEncoding.QuotedPrintable:
                    return "quoted-printable";
                case ContentTransferEncoding.Base64:
                    return "base64";
                case ContentTransferEncoding.UUEncode:
                    return "uuencode";
                default:
                    return "7bit";
            }
        }

        private static bool NeedsQuoting(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            foreach (char c in text)
            {
                if (c == ' ' || c == ';' || c == '(' || c == ')' || c == '<' || c == '>' ||
                    c == '@' || c == ',' || c == ':' || c == '"' || c == '\\' || c == '/' ||
                    c == '[' || c == ']' || c == '?')
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsCoreHeader(string name)
        {
            return string.Equals(name, "Date", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Subject", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Message-ID", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "In-Reply-To", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "References", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "From", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "To", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Cc", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Bcc", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Reply-To", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "MIME-Version", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Content-Type", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Content-Transfer-Encoding", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Content-Disposition", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "Content-ID", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The Dispose method.
        /// </summary>
        public void Dispose()
        {
            if (!this.leaveOpen)
            {
                this.stream.Dispose();
            }
        }
    }
}
