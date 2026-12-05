namespace DRIT.Mail.Rfc.VCard.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Text.RegularExpressions;

    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Reads lines from a stream, applying vCard line unfolding (RFC 6350 §3.2). A line
    ///     longer than 75 octets is folded by inserting CRLF followed by a single space or tab;
    ///     unfolding removes the CRLF and the single whitespace character. The lines are unfolded
    ///     as bytes (a fold may be in the middle of a UTF-8 character) and decoded afterwards.
    ///     vCard 2.1 properties with <c>ENCODING=QUOTED-PRINTABLE</c> are joined at their soft line
    ///     breaks and their value is decoded with the <c>CHARSET</c> of the property; the characters that
    ///     were encoded come out escaped (<c>\;</c>, <c>\,</c>, <c>\n</c>) so that they are not taken for
    ///     the separators of a structured value.
    /// </summary>
    public sealed class VCardLineReader : IDisposable
    {
        private static readonly Regex CharsetParameter = new Regex(@"CHARSET=([^;:]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private readonly LineReader lineReader;
        private readonly Encoding? encoding;
        private byte[]? pending;
        private bool first = true;

        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardLineReader"/> class.
        /// </summary>
        /// <param name="stream">The stream to read from.</param>
        /// <param name="encoding">
        ///     The encoding used to decode bytes to strings. Defaults to UTF-8 (and to Windows-1252 for a line
        ///     that is not valid UTF-8); a <c>CHARSET</c> parameter of a property takes precedence.
        /// </param>
        /// <param name="leaveOpen">If true, the underlying stream is left open when this reader is disposed.</param>
        public VCardLineReader(Stream stream, Encoding? encoding = null, bool leaveOpen = false)
        {
            this.lineReader = new LineReader(stream, null, LineFoldingMode.None, leaveOpen);
            this.encoding = encoding;
        }

        /// <summary>
        ///     Reads a single unfolded line from the stream. Returns null at EOF. The line
        ///     terminator is not included.
        /// </summary>
        public string? ReadLine()
        {
            byte[]? line = this.pending ?? this.lineReader.ReadLineBytes();
            this.pending = null;
            if (line == null)
            {
                return null;
            }

            if (this.first)
            {
                this.first = false;
                if (line.Length >= 3 && line[0] == 0xEF && line[1] == 0xBB && line[2] == 0xBF)
                {
                    line = Slice(line, 3);
                }
            }

            bool quotedPrintable = IsQuotedPrintable(line);
            var joined = new List<byte>(line);
            while (true)
            {
                if (quotedPrintable && joined.Count > 0 && joined[joined.Count - 1] == (byte)'=')
                {
                    // soft line break (RFC 2045 §6.7): the next line goes on, as it is
                    joined.RemoveAt(joined.Count - 1);
                    byte[]? continuation = this.lineReader.ReadLineBytes();
                    if (continuation == null)
                    {
                        break;
                    }

                    joined.AddRange(continuation);
                    continue;
                }

                byte[]? next = this.lineReader.ReadLineBytes();
                if (next == null)
                {
                    break;
                }

                if (next.Length > 0 && (next[0] == (byte)' ' || next[0] == (byte)'\t'))
                {
                    for (int i = 1; i < next.Length; i++)
                    {
                        joined.Add(next[i]);
                    }

                    continue;
                }

                this.pending = next;
                break;
            }

            return this.Decode(joined.ToArray(), quotedPrintable);
        }

        /// <summary>
        ///     Reads all remaining unfolded lines from the stream.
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
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            this.lineReader.Dispose();
        }

        private static byte[] Slice(byte[] bytes, int start)
        {
            var result = new byte[bytes.Length - start];
            Array.Copy(bytes, start, result, 0, result.Length);
            return result;
        }

        private static byte[] Head(byte[] bytes, int count)
        {
            var result = new byte[count];
            Array.Copy(bytes, result, count);
            return result;
        }

        private static string HeaderOf(byte[] line, out int colon)
        {
            colon = Array.IndexOf(line, (byte)':');
            return colon < 0 ? string.Empty : Encoding.ASCII.GetString(line, 0, colon);
        }

        private static bool IsQuotedPrintable(byte[] line)
        {
            string header = HeaderOf(line, out _);
            return header.IndexOf("QUOTED-PRINTABLE", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private string Decode(byte[] line, bool quotedPrintable)
        {
            string header = HeaderOf(line, out int colon);
            Encoding? charset = null;
            Match match = CharsetParameter.Match(header);
            if (match.Success)
            {
                try
                {
                    charset = TextEncodings.Get(match.Groups[1].Value.Trim().Trim('"'));
                }
                catch (ArgumentException)
                {
                }
            }

            if (!quotedPrintable || colon < 0)
            {
                return this.DecodeText(line, charset);
            }

            var sb = new StringBuilder(this.DecodeText(Head(line, colon + 1), charset));
            var run = new List<byte>();
            for (int i = colon + 1; i < line.Length; i++)
            {
                byte b = line[i];
                if (b == (byte)'=' && i + 2 < line.Length && IsHex(line[i + 1]) && IsHex(line[i + 2]))
                {
                    run.Add((byte)((HexValue(line[i + 1]) << 4) | HexValue(line[i + 2])));
                    i += 2;
                }
                else if (b >= 0x80)
                {
                    run.Add(b);
                }
                else
                {
                    this.FlushRun(sb, run, charset);
                    sb.Append((char)b);
                }
            }

            this.FlushRun(sb, run, charset);
            return sb.ToString();
        }

        private void FlushRun(StringBuilder sb, List<byte> run, Encoding? charset)
        {
            if (run.Count == 0)
            {
                return;
            }

            string text = this.DecodeText(run.ToArray(), charset);
            run.Clear();
            foreach (char c in text)
            {
                switch (c)
                {
                    case '\\':
                        sb.Append("\\\\");
                        break;
                    case ';':
                        sb.Append("\\;");
                        break;
                    case ',':
                        sb.Append("\\,");
                        break;
                    case '\n':
                        sb.Append("\\n");
                        break;
                    case '\r':
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }
        }

        private string DecodeText(byte[] bytes, Encoding? charset)
        {
            if (charset != null)
            {
                return charset.GetString(bytes);
            }

            if (this.encoding != null && !(this.encoding is UTF8Encoding))
            {
                return this.encoding.GetString(bytes);
            }

            try
            {
                return new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (ArgumentException)
            {
                return TextEncodings.Get("windows-1252").GetString(bytes);
            }
        }

        private static bool IsHex(byte b)
        {
            return (b >= '0' && b <= '9') || (b >= 'A' && b <= 'F') || (b >= 'a' && b <= 'f');
        }

        private static int HexValue(byte b)
        {
            return b <= '9' ? b - '0' : (b | 0x20) - 'a' + 10;
        }
    }
}
