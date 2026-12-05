namespace DRIT.Mail.Rfc.ICal.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Reads lines from a stream, applying iCalendar line unfolding (RFC 5545 §3.1). A
    ///     line longer than 75 octets is folded by inserting CRLF followed by a single space
    ///     or tab; unfolding removes the CRLF and the single whitespace character.
    /// </summary>
    public sealed class ICalLineReader : IDisposable
    {
        private readonly LineReader lineReader;

        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalLineReader"/> class.
        /// </summary>
        /// <param name="stream">The stream to read from.</param>
        /// <param name="encoding">The encoding used to decode bytes to strings. Defaults to UTF-8.</param>
        /// <param name="leaveOpen">If true, the underlying stream is left open when this reader is disposed.</param>
        public ICalLineReader(Stream stream, Encoding? encoding = null, bool leaveOpen = false)
        {
            this.lineReader = new LineReader(stream, encoding, LineFoldingMode.TextLine, leaveOpen);
        }

        /// <summary>
        ///     Reads a single unfolded line from the stream. Returns null at EOF. The line
        ///     terminator is not included.
        /// </summary>
        public string? ReadLine()
        {
            return this.lineReader.ReadLine();
        }

        /// <summary>
        ///     Reads all remaining unfolded lines from the stream.
        /// </summary>
        public IReadOnlyList<string> ReadLines()
        {
            return this.lineReader.ReadLines();
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            this.lineReader.Dispose();
        }
    }
}
