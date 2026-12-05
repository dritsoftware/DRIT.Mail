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
        private byte[]? pendingLineBytes;
        private bool firstLine = true;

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
            byte[]? line = this.pendingLineBytes ?? this.ReadLineBytes();
            this.pendingLineBytes = null;
            if (line == null)
            {
                return null;
            }

            // A UTF-8 byte order mark at the start of the data is not part of the first line.
            if (this.firstLine)
            {
                this.firstLine = false;
                if (line.Length >= 3 && line[0] == 0xEF && line[1] == 0xBB && line[2] == 0xBF)
                {
                    var rest = new byte[line.Length - 3];
                    Array.Copy(line, 3, rest, 0, rest.Length);
                    line = rest;
                }
            }

            if (this.foldingMode != LineFoldingMode.None)
            {
                // The lines are joined as bytes and decoded afterwards: a fold may be in the middle of a
                // multi-byte character (RFC 5545 §3.1).
                MemoryStream? joined = null;
                while (true)
                {
                    byte[]? next = this.ReadLineBytes();
                    if (next == null)
                    {
                        break;
                    }

                    if (next.Length > 0 && (next[0] == (byte)' ' || next[0] == (byte)'\t'))
                    {
                        if (joined == null)
                        {
                            joined = new MemoryStream();
                            joined.Write(line, 0, line.Length);
                        }

                        int skip = this.foldingMode == LineFoldingMode.TextLine ? 1 : 0;
                        joined.Write(next, skip, next.Length - skip);
                    }
                    else
                    {
                        this.pendingLineBytes = next;
                        break;
                    }
                }

                if (joined != null)
                {
                    line = joined.ToArray();
                }
            }

            return this.encoding.GetString(line);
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
