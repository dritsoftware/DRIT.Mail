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

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxReader"/> class.
        /// </summary>
        public MboxReader(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxReader"/> class.
        /// </summary>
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
        /// The Dispose method.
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
            int bodyBytesRead = 0;
            bool pastHeaders = false;
            bool inContentLengthZone = false;

            while (true)
            {
                byte[]? line = this.ReadLineBytes();
                if (line == null)
                {
                    break;
                }

                if (!firstLine)
                {
                    ms.Write(CrLf, 0, 2);
                    if (pastHeaders && inContentLengthZone)
                    {
                        bodyBytesRead += 2;
                    }
                }

                if (!pastHeaders)
                {
                    if (line.Length == 0)
                    {
                        pastHeaders = true;
                        if (contentLength.HasValue)
                        {
                            inContentLengthZone = true;
                            if (contentLength.Value == 0)
                            {
                                SkipToNextFromLine();
                                break;
                            }
                        }
                    }
                    else
                    {
                        contentLength = contentLength ?? ParseContentLength(line);
                    }

                    if (line.Length > 0)
                    {
                        ms.Write(line, 0, line.Length);
                    }

                    firstLine = false;
                    continue;
                }

                if (inContentLengthZone && contentLength.HasValue)
                {
                    if (line.Length > 0)
                    {
                        ms.Write(line, 0, line.Length);
                        bodyBytesRead += line.Length;
                    }

                    if (bodyBytesRead >= contentLength.Value)
                    {
                        SkipToNextFromLine();
                        break;
                    }

                    firstLine = false;
                    continue;
                }

                if (!firstLine && StartsWithFromSpace(line) && IsAtMessageBoundary(ms))
                {
                    this.pendingLine = line;
                    break;
                }

                if (line.Length > 0)
                {
                    ms.Write(line, 0, line.Length);
                }

                firstLine = false;
            }

            return (ms.ToArray(), contentLength.HasValue);
        }

        private void SkipToNextFromLine()
        {
            if (this.pendingLine != null)
            {
                return;
            }

            while (true)
            {
                byte[]? line = this.ReadLineBytes();
                if (line == null)
                {
                    return;
                }

                if (StartsWithFromSpace(line))
                {
                    this.pendingLine = line;
                    return;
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
            return Encoding.GetEncoding("ISO-8859-1").GetString(bytes);
        }

        private byte[]? ReadLineBytes()
        {
            if (this.pendingLine != null)
            {
                byte[] line = this.pendingLine;
                this.pendingLine = null;
                return line;
            }

            using var ms = new MemoryStream();
            bool any = false;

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
                        return ms.ToArray();
                    }

                    if (next != -1)
                    {
                        this.pendingByte = next;
                    }

                    return ms.ToArray();
                }

                if (b == '\n')
                {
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
