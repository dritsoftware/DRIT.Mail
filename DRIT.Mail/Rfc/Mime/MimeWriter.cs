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
        // The text that is built has one character for each byte that is written (headers are ASCII, bodies
        // with 8bit or binary encoding are their bytes), so the conversion is ISO-8859-1.
        private static readonly Encoding Latin1 = TextEncodings.Get("ISO-8859-1");

        private readonly Stream stream;

        /// <summary>
        ///     Gets or sets a value indicating whether the Bcc header is left out. A message that is sent has
        ///     no Bcc header (RFC 5322 §3.6.3): the recipients that are in it would be shown to all the others.
        /// </summary>
        internal bool OmitBcc { get; set; }
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public MimeWriter(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public MimeWriter(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Writes a complete <see cref="MimeMessage"/> to the stream.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public void WriteMessage(MimeMessage message)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            var sb = new StringBuilder();
            WriteMessageHeaders(sb, message, this.OmitBcc);
            WriteEntityHeaders(sb, message.Body);
            WriteEntityBody(sb, message.Body);

            // the last line of a message ends with a line end (inside a multipart it is the one of the delimiter)
            if (sb.Length >= 2 && !(sb[sb.Length - 2] == '\r' && sb[sb.Length - 1] == '\n'))
            {
                sb.Append("\r\n");
            }

            byte[] bytes = Latin1.GetBytes(sb.ToString());
            this.stream.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        ///     Writes a single <see cref="MimeEntity"/> to the stream.
        /// </summary>
        /// <param name="entity">Specifies the entity value.</param>
        public void WriteEntity(MimeEntity entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            var sb = new StringBuilder();
            WriteEntity(sb, entity);
            byte[] bytes = Latin1.GetBytes(sb.ToString());
            this.stream.Write(bytes, 0, bytes.Length);
        }

        private static readonly string[] CoreFieldOrder =
        {
            "Date", "Subject", "Message-ID", "In-Reply-To", "References", "From", "To", "Cc", "Bcc", "Reply-To",
        };

        internal static void WriteMessageHeaders(StringBuilder sb, MimeMessage message, bool omitBcc = false)
        {
            // A message that was read keeps its headers in the order they had (the Received headers are a
            // trace and stay on top); a message that was built has only the extra headers in the collection and
            // gets the usual order.
            bool inOrder = false;
            foreach (string field in CoreFieldOrder)
            {
                if (message.Headers.Contains(field))
                {
                    inOrder = true;
                    break;
                }
            }

            var written = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool mimeVersionWritten = false;

            if (!inOrder)
            {
                foreach (string field in CoreFieldOrder)
                {
                    WriteCoreField(sb, field, message, written, omitBcc);
                }

                HeaderWriter.Write(sb, "MIME-Version", message.Headers.GetValue("MIME-Version") ?? "1.0");
                mimeVersionWritten = true;
            }

            foreach (var header in message.Headers)
            {
                string name = header.Name;
                if (string.Equals(name, "MIME-Version", StringComparison.OrdinalIgnoreCase))
                {
                    if (!mimeVersionWritten)
                    {
                        HeaderWriter.Write(sb, "MIME-Version", header.Value);
                        mimeVersionWritten = true;
                    }

                    continue;
                }

                if (IsCoreHeader(name))
                {
                    // the content headers belong to the entity; the fields are written from the properties
                    if (inOrder && Array.Exists(CoreFieldOrder, f => string.Equals(f, name, StringComparison.OrdinalIgnoreCase)))
                    {
                        WriteCoreField(sb, name, message, written, omitBcc);
                    }

                    continue;
                }

                HeaderWriter.Write(sb, name, HeaderText(header.Value));
            }

            if (inOrder)
            {
                foreach (string field in CoreFieldOrder)
                {
                    WriteCoreField(sb, field, message, written, omitBcc);
                }

                if (!mimeVersionWritten)
                {
                    HeaderWriter.Write(sb, "MIME-Version", "1.0");
                }
            }
        }

        private static void WriteCoreField(StringBuilder sb, string field, MimeMessage message, System.Collections.Generic.HashSet<string> written, bool omitBcc)
        {
            if (!written.Add(field))
            {
                return;
            }

            switch (field.ToLowerInvariant())
            {
                case "date":
                    if (message.Date.HasValue)
                    {
                        HeaderWriter.Write(sb, "Date", FormatDate(message.Date.Value));
                    }

                    break;
                case "subject":
                    if (!string.IsNullOrEmpty(message.Subject))
                    {
                        HeaderWriter.Write(sb, "Subject", EncodeHeader(message.Subject!));
                    }

                    break;
                case "message-id":
                    if (!string.IsNullOrEmpty(message.MessageId))
                    {
                        HeaderWriter.Write(sb, "Message-ID", "<" + message.MessageId + ">");
                    }

                    break;
                case "in-reply-to":
                    if (!string.IsNullOrEmpty(message.InReplyTo))
                    {
                        HeaderWriter.Write(sb, "In-Reply-To", "<" + message.InReplyTo + ">");
                    }

                    break;
                case "references":
                    if (!string.IsNullOrEmpty(message.References))
                    {
                        HeaderWriter.Write(sb, "References", message.References);
                    }

                    break;
                case "from":
                    WriteAddressHeader(sb, "From", message.From);
                    break;
                case "to":
                    WriteAddressHeader(sb, "To", message.To);
                    break;
                case "cc":
                    WriteAddressHeader(sb, "Cc", message.Cc);
                    break;
                case "bcc":
                    if (!omitBcc)
                    {
                        WriteAddressHeader(sb, "Bcc", message.Bcc);
                    }

                    break;
                case "reply-to":
                    WriteAddressHeader(sb, "Reply-To", message.ReplyTo);
                    break;
            }
        }

        /// <summary>
        ///     The value of an extra header was decoded when it was read; text that is not ASCII is written as
        ///     an encoded word again.
        /// </summary>
        private static string HeaderText(string value)
        {
            return EncodedWordEncoder.Encode(value);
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
                    AppendParameter(sb, name, value);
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
                    AppendParameter(sb, p.Name, p.Value);
                }
            }
        }

        private const int ExtendedSegmentLength = 40;

        private static void AppendParameter(StringBuilder sb, string name, string value)
        {
            if (NeedsExtendedEncoding(value))
            {
                AppendExtendedParameter(sb, name, value);
                return;
            }

            sb.Append("; ").Append(name).Append('=');
            if (value.Length == 0 || NeedsQuoting(value))
            {
                sb.Append('"').Append(value.Replace("\\", "\\\\").Replace("\"", "\\\"")).Append('"');
            }
            else
            {
                sb.Append(value);
            }
        }

        private static bool NeedsExtendedEncoding(string value)
        {
            foreach (char c in value)
            {
                if (c < 0x20 || c > 0x7E)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        ///     RFC 2231: <c>name*=utf-8''%C3%81...</c>, and for a long value the continuations
        ///     <c>name*0*=utf-8''...; name*1*=...</c>, cut between characters.
        /// </summary>
        private static void AppendExtendedParameter(StringBuilder sb, string name, string value)
        {
            var segments = new System.Collections.Generic.List<string>();
            var current = new StringBuilder();
            for (int i = 0; i < value.Length; i++)
            {
                int length = char.IsHighSurrogate(value[i]) && i + 1 < value.Length ? 2 : 1;
                foreach (byte b in Encoding.UTF8.GetBytes(value.Substring(i, length)))
                {
                    if (IsAttributeChar(b))
                    {
                        current.Append((char)b);
                    }
                    else
                    {
                        current.Append('%').Append(b.ToString("X2"));
                    }
                }

                i += length - 1;
                if (current.Length >= ExtendedSegmentLength)
                {
                    segments.Add(current.ToString());
                    current.Clear();
                }
            }

            if (current.Length > 0 || segments.Count == 0)
            {
                segments.Add(current.ToString());
            }

            if (segments.Count == 1)
            {
                sb.Append("; ").Append(name).Append("*=utf-8''").Append(segments[0]);
                return;
            }

            for (int i = 0; i < segments.Count; i++)
            {
                sb.Append("; ").Append(name).Append('*').Append(i).Append("*=");
                if (i == 0)
                {
                    sb.Append("utf-8''");
                }

                sb.Append(segments[i]);
            }
        }

        private static bool IsAttributeChar(byte b)
        {
            if ((b >= '0' && b <= '9') || (b >= 'A' && b <= 'Z') || (b >= 'a' && b <= 'z'))
            {
                return true;
            }

            return "!#$&+-.^_`|~".IndexOf((char)b) >= 0;
        }

        private static void WriteTextPartBody(StringBuilder sb, TextPart textPart)
        {
            byte[] bytes = textPart.Encoding.GetBytes(NormalizeLineEnds(textPart.Text));
            sb.Append(EncodeBody(bytes, textPart.TransferEncoding));
        }

        /// <summary>
        ///     Text is written with CRLF line ends (RFC 5322 §2.3); a bare LF or CR does not stay in a CRLF message.
        /// </summary>
        private static string NormalizeLineEnds(string text)
        {
            if (text.IndexOf('\n') < 0 && text.IndexOf('\r') < 0)
            {
                return text;
            }

            return text.Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
        }

        private static void WriteMimePartBody(StringBuilder sb, MimePart mimePart)
        {
            byte[] content = mimePart.GetContent();
            sb.Append(EncodeBody(content, mimePart.TransferEncoding));
        }

        private static void WriteMessagePartBody(StringBuilder sb, MessagePart messagePart)
        {
            MimeMessage inner = messagePart.Message;
            WriteMessageHeaders(sb, inner);
            WriteEntityHeaders(sb, inner.Body);
            WriteEntityBody(sb, inner.Body);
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
                    return Latin1.GetString(data);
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
                    c == '[' || c == ']' || c == '?' || c == '=' || c == '\t')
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
        /// Processes the dispose data.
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
