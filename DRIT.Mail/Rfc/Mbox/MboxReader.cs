namespace DRIT.Mail.Rfc.Mbox
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Reads MBOX mailbox files (RFC 4155) from a stream, yielding one
    ///     <see cref="MimeMessage"/> per stored message. Reads lazily: the
    ///     underlying stream is consumed as messages are enumerated, so
    ///     arbitrarily large archives can be processed without loading the
    ///     whole file into memory. Not thread-safe.
    /// </summary>
    public sealed class MboxReader : IDisposable
    {
        private static readonly byte[] CrLf = { (byte)'\r', (byte)'\n' };

        private static readonly byte[] FromSpace =
        {
            (byte)'F', (byte)'r', (byte)'o', (byte)'m', (byte)' ',
        };

        private static readonly byte[] ContentLengthPrefix =
        {
            (byte)'C', (byte)'o', (byte)'n', (byte)'t', (byte)'e',
            (byte)'n', (byte)'t', (byte)'-', (byte)'L', (byte)'e',
            (byte)'n', (byte)'g', (byte)'t', (byte)'h',
        };

        private readonly Stream stream;
        private readonly bool leaveOpen;
        private readonly byte[] buffer;
        private int bufferPos;
        private int bufferCount;
        private byte[]? pendingLine;
        private bool firstRead = true;
        private bool exhausted;

        private MboxFromLine? currentFromLine;
        private MboxFromLine? peekedFromLine;
        private int currentIndex;
        private int? pendingByte;
        private int lastTerminatorLength;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public MboxReader(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public MboxReader(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
            this.buffer = new byte[8192];
            this.bufferPos = 0;
            this.bufferCount = 0;
        }

        /// <summary>
        ///     Gets the From line of the message most recently returned by
        ///     <see cref="ReadMessage"/>, or null if no message has been read.
        /// </summary>
        public MboxFromLine? CurrentFromLine => this.currentFromLine;

        /// <summary>
        ///     Gets the zero-based index of the message most recently returned
        ///     by <see cref="ReadMessage"/>, or -1 if none.
        /// </summary>
        public int CurrentIndex => this.currentIndex - 1;

        /// <summary>
        ///     Reads the next message, or null at end of file. The returned
        ///     <see cref="MimeMessage"/> does not include the From line; the
        ///     From line is exposed separately via <see cref="CurrentFromLine"/>.
        /// </summary>
        public MimeMessage? ReadMessage()
        {
            if (this.exhausted)
            {
                return null;
            }

            MboxFromLine? fromLine;
            if (this.peekedFromLine != null)
            {
                fromLine = this.peekedFromLine;
                this.peekedFromLine = null;
            }
            else
            {
                fromLine = this.GetNextFromLine();
            }

            if (fromLine == null)
            {
                this.exhausted = true;
                return null;
            }

            this.currentFromLine = fromLine;

            (byte[] messageBytes, bool hasContentLength) = this.CollectMessageBody();
            byte[] unquoted = hasContentLength
                ? messageBytes
                : FromQuoting.Unquote(messageBytes);

            using var ms = new MemoryStream(unquoted);
            var message = MimeMessage.Load(ms);

            this.currentIndex++;
            return message;
        }

        /// <summary>
        ///     Reads the next message's From line (envelope sender + timestamp),
        ///     or null at end of file. Does not advance past the message body.
        ///     A subsequent call to <see cref="ReadMessage"/> will return the
        ///     message associated with this From line.
        /// </summary>
        public MboxFromLine? ReadFromLine()
        {
            if (this.exhausted)
            {
                return null;
            }

            if (this.peekedFromLine != null)
            {
                return this.peekedFromLine;
            }

            this.peekedFromLine = this.GetNextFromLine();
            if (this.peekedFromLine == null)
            {
                this.exhausted = true;
            }

            return this.peekedFromLine;
        }

        /// <summary>
        ///     Enumerates all remaining messages in the stream.
        /// </summary>
        /// <returns>An enumerable of all remaining messages.</returns>
        public IEnumerable<MimeMessage> ReadAllMessages()
        {
            MimeMessage? message;
            while ((message = this.ReadMessage()) != null)
            {
                yield return message;
            }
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

        private MboxFromLine? GetNextFromLine()
        {
            if (this.pendingLine != null)
            {
                if (StartsWithFromSpace(this.pendingLine))
                {
                    MboxFromLine? fromLine = MboxFromLine.Parse(DecodeLatin1(this.pendingLine));
                    this.pendingLine = null;
                    return fromLine;
                }

                this.pendingLine = null;
                return null;
            }

            if (this.firstRead)
            {
                this.firstRead = false;
                return this.FindFirstFromLine();
            }

            return null;
        }

        private MboxFromLine? FindFirstFromLine()
        {
            byte[]? line = this.ReadLineBytes();
            while (line != null && line.Length == 0)
            {
                line = this.ReadLineBytes();
            }

            if (line == null)
            {
                return null;
            }

            if (StartsWithFromSpace(line))
            {
                return MboxFromLine.Parse(DecodeLatin1(line));
            }

            this.pendingLine = line;
            return new MboxFromLine("MAILER-DAEMON", null, "From MAILER-DAEMON");
        }

        private (byte[] messageBytes, bool hasContentLength) CollectMessageBody()
        {
            using var ms = new MemoryStream();
            bool firstLine = true;
            int? contentLength = null;
            long bodyBytes = 0;
            bool pastHeaders = false;
            bool inContentLengthZone = false;
            int previousTerminator = 0;
            bool previousLineEmpty = false;

            while (true)
            {
                byte[]? line = this.ReadLineBytes();
                if (line == null)
                {
                    break;
                }

                int terminator = this.lastTerminatorLength;

                // A line that starts with "From " ends the message, unless Content-Length says that the
                // body goes on (it may have such lines in it).
                if (!firstLine && StartsWithFromSpace(line) &&
                    (!inContentLengthZone || (previousLineEmpty && MboxFromLine.Parse(DecodeLatin1(line))?.Timestamp != null)))
                {
                    // inside the length of Content-Length only a From line with a date after an empty line counts:
                    // that is a message that starts, and the length was too long
                    this.pendingLine = line;
                    break;
                }

                if (!firstLine)
                {
                    // the line end of the line before; Content-Length counts the bytes of the file, so the
                    // length of the line end that the file has (1 for LF, 2 for CRLF)
                    ms.Write(CrLf, 0, 2);
                    if (inContentLengthZone)
                    {
                        bodyBytes += previousTerminator;
                    }
                }

                previousTerminator = terminator;
                firstLine = false;
                previousLineEmpty = line.Length == 0;

                if (!pastHeaders)
                {
                    if (line.Length == 0)
                    {
                        pastHeaders = true;
                        previousTerminator = 0;
                        if (contentLength.HasValue)
                        {
                            inContentLengthZone = true;
                            bodyBytes = 0;
                            if (contentLength.Value == 0)
                            {
                                this.FinishContentLengthBody(ms);
                                break;
                            }
                        }
                    }
                    else
                    {
                        contentLength = contentLength ?? ParseContentLength(line);
                        ms.Write(line, 0, line.Length);
                    }

                    continue;
                }

                if (line.Length > 0)
                {
                    ms.Write(line, 0, line.Length);
                }

                if (inContentLengthZone)
                {
                    bodyBytes += line.Length;
                    if (bodyBytes + terminator >= contentLength!.Value)
                    {
                        // the length includes the line end of the last line when it is more than the line
                        if (bodyBytes < contentLength.Value)
                        {
                            ms.Write(CrLf, 0, 2);
                        }

                        this.FinishContentLengthBody(ms);
                        break;
                    }
                }
            }

            return (ms.ToArray(), contentLength.HasValue);
        }

        /// <summary>
        ///     Reads up to the next From line after the body that Content-Length ended. What is between is the
        ///     empty line that separates the messages; when it is not empty, the length was too short and the rest
        ///     belongs to the message.
        /// </summary>
        private void FinishContentLengthBody(MemoryStream ms)
        {
            var rest = new List<byte[]>();
            while (true)
            {
                byte[]? line = this.ReadLineBytes();
                if (line == null)
                {
                    break;
                }

                if (StartsWithFromSpace(line))
                {
                    this.pendingLine = line;
                    break;
                }

                rest.Add(line);
            }

            if (rest.Exists(l => l.Length > 0))
            {
                foreach (byte[] line in rest)
                {
                    ms.Write(CrLf, 0, 2);
                    ms.Write(line, 0, line.Length);
                }
            }
        }

        private static int? ParseContentLength(byte[] line)
        {
            if (line.Length < 16)
            {
                return null;
            }

            if (!StartsWithIgnoreCase(line, ContentLengthPrefix))
            {
                return null;
            }

            int colonPos = -1;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == (byte)':')
                {
                    colonPos = i;
                    break;
                }
            }

            if (colonPos < 0)
            {
                return null;
            }

            string value = DecodeLatin1(line).Substring(colonPos + 1).Trim();

            if (int.TryParse(value, out int length) && length >= 0)
            {
                return length;
            }

            return null;
        }

        private static bool StartsWithIgnoreCase(byte[] line, byte[] prefix)
        {
            if (line.Length < prefix.Length)
            {
                return false;
            }

            for (int i = 0; i < prefix.Length; i++)
            {
                if (ToUpper(line[i]) != ToUpper(prefix[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static byte ToUpper(byte b)
        {
            if (b >= (byte)'a' && b <= (byte)'z')
            {
                return (byte)(b - 32);
            }

            return b;
        }

        private static bool IsAtMessageBoundary(MemoryStream ms)
        {
            byte[] buf = ms.GetBuffer();
            int len = (int)ms.Length;

            if (len < 2)
            {
                return true;
            }

            int i = len - 2;
            return buf[i] == (byte)'\r' && buf[i + 1] == (byte)'\n';
        }

        private static bool StartsWithFromSpace(byte[] line)
        {
            if (line.Length < 5)
            {
                return false;
            }

            for (int i = 0; i < 5; i++)
            {
                if (line[i] != FromSpace[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static string DecodeLatin1(byte[] bytes)
        {
            return TextEncodings.Get("ISO-8859-1").GetString(bytes);
        }

        private byte[]? ReadLineBytes()
        {
            if (this.pendingLine != null)
            {
                byte[] line = this.pendingLine;
                this.pendingLine = null;
                this.lastTerminatorLength = 0;
                return line;
            }

            using var ms = new MemoryStream();
            bool any = false;
            this.lastTerminatorLength = 0;

            while (true)
            {
                int b = this.ReadByte();
                if (b == -1)
                {
                    return any ? ms.ToArray() : null;
                }

                any = true;

                if (b == '\r')
                {
                    int next = this.ReadByte();
                    if (next == '\n')
                    {
                        this.lastTerminatorLength = 2;
                        return ms.ToArray();
                    }

                    if (next != -1)
                    {
                        this.pendingByte = next;
                    }

                    this.lastTerminatorLength = 1;
                    return ms.ToArray();
                }

                if (b == '\n')
                {
                    this.lastTerminatorLength = 1;
                    return ms.ToArray();
                }

                ms.WriteByte((byte)b);
            }
        }

        private int ReadByte()
        {
            if (this.pendingByte.HasValue)
            {
                int b = this.pendingByte.Value;
                this.pendingByte = null;
                return b;
            }

            if (this.bufferPos >= this.bufferCount)
            {
                this.bufferCount = this.stream.Read(this.buffer, 0, this.buffer.Length);
                this.bufferPos = 0;
                if (this.bufferCount == 0)
                {
                    return -1;
                }
            }

            return this.buffer[this.bufferPos++];
        }
    }
}
