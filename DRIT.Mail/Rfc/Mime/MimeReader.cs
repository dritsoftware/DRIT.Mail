namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;
    using DRIT.Mail.Rfc.Mime.Parsing;
    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Reads MIME messages and entities from a stream (RFC 5322, RFC 2045-2049).
    /// </summary>
    public sealed class MimeReader : IDisposable
    {
        private readonly Stream stream;
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public MimeReader(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public MimeReader(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Reads a complete <see cref="MimeMessage"/> from the stream.
        /// </summary>
        public MimeMessage ReadMessage()
        {
            return ParseMessage(ReadAllBytes(this.stream));
        }

        /// <summary>
        /// Parses a complete MIME message from its raw bytes.
        /// </summary>
        /// <param name="allBytes">The complete RFC 5322 message.</param>
        /// <returns>The parsed MIME message.</returns>
        internal static MimeMessage ParseMessage(byte[] allBytes)
        {
            return ParseMessage(allBytes, 0);
        }

        /// <summary>
        ///     The deepest level of multipart and message/rfc822 entities that is parsed. A deeper one is kept as
        ///     it is (a <see cref="MimePart"/> with the bytes), so a message cannot make the reader work for
        ///     a time that grows with the square of its size.
        /// </summary>
        internal const int MaxNestingDepth = 100;

        internal static MimeMessage ParseMessage(byte[] allBytes, int depth)
        {
            if (allBytes == null)
            {
                throw new ArgumentNullException(nameof(allBytes));
            }

            int separator = FindHeaderBodySeparator(allBytes);
            byte[] headerBytes;
            byte[] bodyBytes;
            if (separator < 0)
            {
                headerBytes = allBytes;
                bodyBytes = Array.Empty<byte>();
            }
            else
            {
                headerBytes = new byte[separator];
                Array.Copy(allBytes, 0, headerBytes, 0, separator);
                int bodyStart = SkipLineEnding(allBytes, separator);
                bodyBytes = new byte[allBytes.Length - bodyStart];
                Array.Copy(allBytes, bodyStart, bodyBytes, 0, bodyBytes.Length);
            }

            var headers = ParseHeadersFromBytes(headerBytes);
            MimeEntity body = ParseEntity(headers, bodyBytes, depth);

            string? subject = headers.GetValue("Subject");
            string? messageId = ExtractMessageId(headers.GetValue("Message-ID"));
            string? inReplyTo = ExtractMessageId(headers.GetValue("In-Reply-To"));
            string? references = headers.GetValue("References");

            var date = DateParser.Parse(headers.GetValue("Date") ?? string.Empty);

            var from = AddressParser.Parse(headers.GetValue("From") ?? string.Empty);
            var to = AddressParser.Parse(headers.GetValue("To") ?? string.Empty);
            var cc = AddressParser.Parse(headers.GetValue("Cc") ?? string.Empty);
            var bcc = AddressParser.Parse(headers.GetValue("Bcc") ?? string.Empty);
            var replyTo = AddressParser.Parse(headers.GetValue("Reply-To") ?? string.Empty);

            string? textBody = null;
            string? htmlBody = null;
            var attachments = new List<MimeAttachment>();
            ExtractBodies(body, ref textBody, ref htmlBody, attachments, true);

            return new MimeMessage(
                headers,
                body,
                subject,
                from,
                to,
                cc,
                bcc,
                replyTo,
                messageId,
                date,
                inReplyTo,
                references,
                textBody,
                htmlBody,
                attachments);
        }

        /// <summary>
        ///     Reads a single <see cref="MimeEntity"/> from the stream.
        /// </summary>
        public MimeEntity ReadEntity()
        {
            byte[] allBytes = ReadAllBytes(this.stream);
            int separator = FindHeaderBodySeparator(allBytes);
            byte[] headerBytes;
            byte[] bodyBytes;
            if (separator < 0)
            {
                headerBytes = allBytes;
                bodyBytes = Array.Empty<byte>();
            }
            else
            {
                headerBytes = new byte[separator];
                Array.Copy(allBytes, 0, headerBytes, 0, separator);
                int bodyStart = SkipLineEnding(allBytes, separator);
                bodyBytes = new byte[allBytes.Length - bodyStart];
                Array.Copy(allBytes, bodyStart, bodyBytes, 0, bodyBytes.Length);
            }

            var headers = ParseHeadersFromBytes(headerBytes);
            return ParseEntity(headers, bodyBytes);
        }

        internal static MimeEntity ParseEntity(MimeHeaderCollection headers, byte[] bodyBytes)
        {
            return ParseEntity(headers, bodyBytes, 0);
        }

        internal static MimeEntity ParseEntity(MimeHeaderCollection headers, byte[] bodyBytes, int depth)
        {
            ContentType contentType = GetContentType(headers);
            ContentDisposition? disposition = GetContentDisposition(headers);
            string? contentId = headers.GetValue("Content-ID");
            ContentTransferEncoding transferEncoding = GetTransferEncoding(headers);

            if (contentType.IsMultipart)
            {
                if (depth >= MaxNestingDepth)
                {
                    return ParseMimePart(headers, contentType, disposition, contentId, transferEncoding, bodyBytes);
                }

                return ParseMultipart(headers, contentType, disposition, contentId, transferEncoding, bodyBytes, depth);
            }

            string subtype = contentType.MediaSubtype;
            if (contentType.MediaType.Equals("text", StringComparison.OrdinalIgnoreCase))
            {
                return ParseTextPart(headers, contentType, disposition, contentId, transferEncoding, bodyBytes);
            }

            if (contentType.MediaType.Equals("message", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(subtype, "rfc822", StringComparison.OrdinalIgnoreCase))
            {
                if (depth >= MaxNestingDepth)
                {
                    return ParseMimePart(headers, contentType, disposition, contentId, transferEncoding, bodyBytes);
                }

                return ParseMessagePart(headers, contentType, disposition, contentId, transferEncoding, bodyBytes, depth);
            }

            return ParseMimePart(headers, contentType, disposition, contentId, transferEncoding, bodyBytes);
        }

        private static MimeEntity ParseMultipart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? disposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            byte[] bodyBytes,
            int depth)
        {
            // A multipart without a usable boundary parameter: take the boundary from the body, and if there is
            // none (or no part is found) keep the body as it is instead of dropping it.
            string? boundary = string.IsNullOrWhiteSpace(contentType.Boundary) ? GuessBoundary(bodyBytes) : contentType.Boundary;
            IReadOnlyList<byte[]> partBytes = boundary == null ? new List<byte[]>() : MultipartParser.Split(bodyBytes, boundary);
            if (boundary == null || (partBytes.Count == 0 && HasContent(bodyBytes)))
            {
                return ParseMimePart(headers, contentType, disposition, contentId, transferEncoding, bodyBytes);
            }

            var parts = new List<MimeEntity>(partBytes.Count);

            foreach (byte[] partBytes2 in partBytes)
            {
                int sep = FindHeaderBodySeparator(partBytes2);
                byte[] partHeaderBytes;
                byte[] partBodyBytes;
                if (sep < 0)
                {
                    partHeaderBytes = partBytes2;
                    partBodyBytes = Array.Empty<byte>();
                }
                else
                {
                    partHeaderBytes = new byte[sep];
                    Array.Copy(partBytes2, 0, partHeaderBytes, 0, sep);
                    int bodyStart = SkipLineEnding(partBytes2, sep);
                    partBodyBytes = new byte[partBytes2.Length - bodyStart];
                    Array.Copy(partBytes2, bodyStart, partBodyBytes, 0, partBodyBytes.Length);
                }

                var partHeaders = ParseHeadersFromBytes(partHeaderBytes);
                MimeEntity part = ParseEntity(partHeaders, partBodyBytes, depth + 1);
                part.RawBytes = partBytes2;
                parts.Add(part);
            }

            return new Multipart(headers, contentType, disposition, contentId, transferEncoding, boundary, parts);
        }

        private static bool HasContent(byte[] bytes)
        {
            foreach (byte b in bytes)
            {
                if (b > 0x20)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        ///     Finds the boundary of a multipart whose Content-Type has none: the first line that starts with
        ///     <c>--</c> and is repeated later in the body (the next delimiter or the closing one).
        /// </summary>
        private static string? GuessBoundary(byte[] body)
        {
            string text = Encoding.ASCII.GetString(body);
            string[] lines = text.Split('\n');
            int candidates = 0;
            for (int i = 0; i < lines.Length && candidates < 50; i++)
            {
                string line = lines[i].TrimEnd();
                if (line.Length <= 2 || !line.StartsWith("--", StringComparison.Ordinal) || line.IndexOf(' ') >= 0)
                {
                    continue;
                }

                candidates++;
                string candidate = line.Substring(2);
                if (candidate.EndsWith("--", StringComparison.Ordinal))
                {
                    candidate = candidate.Substring(0, candidate.Length - 2);
                }

                if (candidate.Length == 0)
                {
                    continue;
                }

                int count = 0;
                for (int j = i; j < lines.Length; j++)
                {
                    string other = lines[j].TrimEnd();
                    if (other == "--" + candidate || other == "--" + candidate + "--")
                    {
                        count++;
                    }
                }

                if (count >= 2)
                {
                    return candidate;
                }
            }

            return null;
        }

        private static TextPart ParseTextPart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? disposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            byte[] bodyBytes)
        {
            Encoding encoding = GetEncoding(contentType.Charset);
            byte[] decoded = DecodeBody(bodyBytes, transferEncoding);
            string text = encoding.GetString(decoded);
            return new TextPart(headers, contentType, disposition, contentId, transferEncoding, text, encoding) { DecodedBytes = decoded };
        }

        private static MimePart ParseMimePart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? disposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            byte[] bodyBytes)
        {
            byte[] decoded = DecodeBody(bodyBytes, transferEncoding);
            return new MimePart(headers, contentType, disposition, contentId, transferEncoding, decoded);
        }

        private static MessagePart ParseMessagePart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? disposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            byte[] bodyBytes,
            int depth)
        {
            byte[] decoded = DecodeBody(bodyBytes, transferEncoding);
            MimeMessage embeddedMessage = ParseMessage(decoded, depth + 1);
            return new MessagePart(headers, contentType, disposition, contentId, transferEncoding, embeddedMessage) { DecodedBytes = decoded };
        }

        /// <summary>
        ///     Tells whether a text part is a file that was attached and not the body: it is declared an attachment, or
        ///     it has a file name and is not declared inline, or it is of a text type that is not a body type
        ///     (<c>text/calendar</c>, <c>text/csv</c>, <c>text/xml</c> and so on).
        /// </summary>
        private static bool IsTextAttachment(TextPart part)
        {
            var disposition = part.ContentDisposition;
            if (disposition != null && disposition.IsAttachment)
            {
                return true;
            }

            if (!part.IsPlain && !part.IsHtml)
            {
                return true;
            }

            bool inline = disposition != null && disposition.IsInline;
            string? fileName = disposition?.FileName;
            return !inline && !string.IsNullOrEmpty(fileName);
        }

        private static void ExtractBodies(MimeEntity entity, ref string? textBody, ref string? htmlBody, List<MimeAttachment> attachments, bool topLevel = false)
        {
            if (entity is TextPart textPart)
            {
                // a message that is one text part has that text as its body, unless it is declared an attachment
                bool declared = textPart.ContentDisposition != null && textPart.ContentDisposition.IsAttachment;
                if ((!topLevel || declared) && IsTextAttachment(textPart))
                {
                    attachments.Add(new MimeAttachment(
                        textPart.ContentDisposition?.FileName ?? textPart.ContentType.Name,
                        textPart.ContentId,
                        textPart.ContentType,
                        textPart.DecodedBytes ?? textPart.Encoding.GetBytes(textPart.Text),
                        textPart.ContentDisposition != null && textPart.ContentDisposition.IsInline));
                    return;
                }

                if (textPart.IsPlain && textBody == null)
                {
                    textBody = textPart.Text;
                }
                else if (textPart.IsHtml && htmlBody == null)
                {
                    htmlBody = textPart.Text;
                }

                return;
            }

            if (entity is Multipart multipart)
            {
                foreach (var part in multipart.Parts)
                {
                    ExtractBodies(part, ref textBody, ref htmlBody, attachments);
                }

                return;
            }

            if (entity is MimePart mimePart)
            {
                var attachment = new MimeAttachment(
                    mimePart.FileName,
                    mimePart.ContentId,
                    mimePart.ContentType,
                    mimePart.GetContent(),
                    mimePart.IsInline);
                attachments.Add(attachment);
                return;
            }

            if (entity is MessagePart messagePart)
            {
                if (topLevel)
                {
                    // the whole message is a message/rfc822 entity: its content is the content of the message
                    ExtractBodies(messagePart.Message.Body, ref textBody, ref htmlBody, attachments);
                    return;
                }

                // an attached message is an attachment (its text must not become the body of the message that holds it)
                attachments.Add(new MimeAttachment(
                    messagePart.ContentDisposition?.FileName ?? messagePart.ContentType.Name,
                    messagePart.ContentId,
                    messagePart.ContentType,
                    messagePart.DecodedBytes ?? Array.Empty<byte>(),
                    messagePart.ContentDisposition != null && messagePart.ContentDisposition.IsInline));
            }
        }

        private static ContentType GetContentType(MimeHeaderCollection headers)
        {
            var header = headers["Content-Type"];
            if (header == null)
            {
                return new ContentType("text", "plain", new MimeHeaderParameterCollection());
            }

            string fullValue = ReconstructHeaderValue(header);
            return ContentTypeParser.ParseWithRfc2231(fullValue);
        }

        private static ContentDisposition? GetContentDisposition(MimeHeaderCollection headers)
        {
            var header = headers["Content-Disposition"];
            if (header == null)
            {
                return null;
            }

            string fullValue = ReconstructHeaderValue(header);
            return ContentDispositionParser.Parse(fullValue);
        }

        private static string ReconstructHeaderValue(MimeHeader header)
        {
            var sb = new StringBuilder(header.Value);
            foreach (var p in header.Parameters)
            {
                sb.Append("; ").Append(p.Name).Append('=');
                // the value was unquoted when it was read; quote it again (with \" and \\) for the next parser
                sb.Append('"').Append(p.Value.Replace("\\", "\\\\").Replace("\"", "\\\"")).Append('"');
            }

            return sb.ToString();
        }

        private static ContentTransferEncoding GetTransferEncoding(MimeHeaderCollection headers)
        {
            string? value = headers.GetValue("Content-Transfer-Encoding");
            if (string.IsNullOrEmpty(value))
            {
                return ContentTransferEncoding.SevenBit;
            }

            return ParseTransferEncoding(value!);
        }

        internal static ContentTransferEncoding ParseTransferEncoding(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return ContentTransferEncoding.SevenBit;
            }

            string v = value.Trim().ToLowerInvariant();
            switch (v)
            {
                case "7bit":
                    return ContentTransferEncoding.SevenBit;
                case "8bit":
                    return ContentTransferEncoding.EightBit;
                case "binary":
                    return ContentTransferEncoding.Binary;
                case "quoted-printable":
                    return ContentTransferEncoding.QuotedPrintable;
                case "base64":
                    return ContentTransferEncoding.Base64;
                case "uuencode":
                case "x-uuencode":
                    return ContentTransferEncoding.UUEncode;
                default:
                    return ContentTransferEncoding.Other;
            }
        }

        internal static byte[] DecodeBody(byte[] bodyBytes, ContentTransferEncoding encoding)
        {
            switch (encoding)
            {
                case ContentTransferEncoding.Base64:
                    return Base64.Decode(Encoding.ASCII.GetString(bodyBytes));
                case ContentTransferEncoding.QuotedPrintable:
                    return QuotedPrintable.Decode(bodyBytes);
                default:
                    return bodyBytes;
            }
        }

        internal static Encoding GetEncoding(string? charset)
        {
            if (string.IsNullOrEmpty(charset))
            {
                return Encoding.UTF8;
            }

            try
            {
                return TextEncodings.Get(charset);
            }
            catch
            {
                return Encoding.UTF8;
            }
        }

        private static string GenerateBoundary()
        {
            return "----=_NextPart_" + Guid.NewGuid().ToString("N");
        }

        private static string? ExtractMessageId(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            string v = value!.Trim();
            if (v.StartsWith("<") && v.EndsWith(">"))
            {
                return v.Substring(1, v.Length - 2);
            }

            return v;
        }

        private static MimeHeaderCollection ParseHeadersFromBytes(byte[] headerBytes)
        {
            using var ms = new MemoryStream(headerBytes);
            // The bytes are read one for one (ISO-8859-1) and the lines that are not ASCII are decoded afterwards:
            // as UTF-8 when they are valid UTF-8 (RFC 6532), else with the Windows code page 1252.
            using var lineReader = new LineReader(ms, TextEncodings.Get("ISO-8859-1"), LineFoldingMode.Mime, true);
            return HeaderParser.Parse(lineReader, DecodeRawHeaderLine);
        }

        private static string DecodeRawHeaderLine(string line)
        {
            bool ascii = true;
            foreach (char c in line)
            {
                if (c > 127)
                {
                    ascii = false;
                    break;
                }
            }

            if (ascii)
            {
                return line;
            }

            byte[] bytes = TextEncodings.Get("ISO-8859-1").GetBytes(line);
            try
            {
                return new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (ArgumentException)
            {
                return TextEncodings.Get("windows-1252").GetString(bytes);
            }
        }

        private static byte[] ReadAllBytes(Stream stream)
        {
            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }

        internal static int FindHeaderBodySeparator(byte[] data)
        {
            for (int i = 0; i < data.Length - 1; i++)
            {
                if (data[i] == '\r' && data[i + 1] == '\n')
                {
                    if (i + 3 < data.Length && data[i + 2] == '\r' && data[i + 3] == '\n')
                    {
                        return i + 2;
                    }

                    if (i + 2 >= data.Length)
                    {
                        return i + 2;
                    }
                }
                else if (data[i] == '\n')
                {
                    if (i + 1 < data.Length && data[i + 1] == '\n')
                    {
                        return i + 1;
                    }

                    if (i + 1 >= data.Length)
                    {
                        return i + 1;
                    }
                }
            }

            return -1;
        }

        private static int SkipLineEnding(byte[] data, int pos)
        {
            if (pos < data.Length && data[pos] == '\r')
            {
                pos++;
            }

            if (pos < data.Length && data[pos] == '\n')
            {
                pos++;
            }

            return pos;
        }

        private static byte[] ReadRemaining(Stream stream, long startPosition)
        {
            long length = stream.Length - startPosition;
            if (length <= 0)
            {
                return Array.Empty<byte>();
            }

            stream.Position = startPosition;
            var buffer = new byte[length];
            int offset = 0;
            while (offset < buffer.Length)
            {
                int read = stream.Read(buffer, offset, buffer.Length - offset);
                if (read <= 0)
                {
                    break;
                }

                offset += read;
            }

            if (offset < buffer.Length)
            {
                Array.Resize(ref buffer, offset);
            }

            return StripLeadingBlankLine(buffer);
        }

        private static byte[] StripLeadingBlankLine(byte[] data)
        {
            int start = 0;
            while (start < data.Length && (data[start] == (byte)'\r' || data[start] == (byte)'\n'))
            {
                start++;
            }

            if (start == 0)
            {
                return data;
            }

            var result = new byte[data.Length - start];
            Array.Copy(data, start, result, 0, result.Length);
            return result;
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
