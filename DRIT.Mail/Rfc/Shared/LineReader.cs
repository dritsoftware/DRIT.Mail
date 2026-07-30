namespace DRIT.Mail.Rfc.Shared
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     Reads lines from a stream, handling CRLF, LF, and CR line endings, and optional
    ///     line unfolding (continuation lines) per RFC 5322 (MIME) or RFC 5545/6350 (iCal/vCard).
    /// </summary>
    public sealed class LineReader : IDisposable
    {
        private readonly Stream stream;
        private readonly Encoding encoding;
        private readonly LineFoldingMode foldingMode;
        private readonly bool leaveOpen;
        private readonly byte[] buffer;
        private int bufferPos;
        private int bufferCount;
        private int pushback;
        private string? pendingLine;

        /// <summary>
        ///     Initializes a new instance of the <see cref="LineReader"/> class.
        /// </summary>
        /// <param name="stream">The stream to read from.</param>
        /// <param name="encoding">The encoding used to decode bytes to strings. Defaults to UTF-8.</param>
        /// <param name="foldingMode">The line folding (unfolding) mode to apply.</param>
        /// <param name="leaveOpen">If true, the underlying stream is left open when this reader is disposed.</param>
        public LineReader(Stream stream, Encoding? encoding = null, LineFoldingMode foldingMode = LineFoldingMode.None, bool leaveOpen = false)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.encoding = encoding ?? Encoding.UTF8;
            this.foldingMode = foldingMode;
            this.leaveOpen = leaveOpen;
            this.buffer = new byte[8192];
            this.bufferPos = 0;
            this.bufferCount = 0;
            this.pushback = -1;
        }

        /// <summary>
        ///     Gets the approximate byte position within the underlying stream.
        /// </summary>
        public long Position
        {
            get
            {
                long pos = this.stream.Position;
                pos -= this.bufferCount - this.bufferPos;
                if (this.pushback != -1)
                {
                    pos--;
                }

                return pos;
            }
        }

        /// <summary>
        ///     Reads a single (possibly unfolded) line from the stream. Returns null at EOF.
        ///     The line terminator (CRLF, LF, or CR) is not included in the result.
        /// </summary>
        public string? ReadLine()
        {
            string? line;
            if (this.pendingLine != null)
            {
                line = this.pendingLine;
                this.pendingLine = null;
            }
            else
            {
                line = this.ReadLineRaw();
            }

            if (line == null)
            {
                return null;
            }

            if (this.foldingMode == LineFoldingMode.None)
            {
                return line;
            }

            while (true)
            {
                string? next = this.ReadLineRaw();
                if (next == null)
                {
                    break;
                }

                if (next.Length > 0 && (next[0] == ' ' || next[0] == '\t'))
                {
                    if (this.foldingMode == LineFoldingMode.TextLine)
                    {
                        line += next.Substring(1);
                    }
                    else
                    {
                        line += next;
                    }
                }
                else
                {
                    this.pendingLine = next;
                    break;
                }
            }

            return line;
        }

        /// <summary>
        ///     Reads a single raw line as bytes from the stream, without unfolding.
        ///     Returns null at EOF. The line terminator is not included.
        /// </summary>
        public byte[]? ReadLineBytes()
        {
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
                        this.UnreadByte(next);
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

        /// <summary>
        ///     Reads all remaining lines from the stream.
        /// </summary>
        public IReadOnlyList<string> ReadLines()
        {
            var lines = new List<string>();
            string? line;
            while ((line = this.ReadLine()) != null)
            {
                lines.Add(line);
            }

            return lines;
        }

        /// <summary>
        ///     Reads a single raw line (no unfolding) as a string. Returns null at EOF.
        /// </summary>
        private string? ReadLineRaw()
        {
            byte[]? bytes = this.ReadLineBytes();
            if (bytes == null)
            {
                return null;
            }

            return this.encoding.GetString(bytes);
        }

        private int ReadByte()
        {
            if (this.pushback != -1)
            {
                int b = this.pushback;
                this.pushback = -1;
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

        private void UnreadByte(int b)
        {
            if (this.pushback != -1)
            {
                throw new InvalidOperationException("Cannot push back more than one byte.");
            }

            this.pushback = b;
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
