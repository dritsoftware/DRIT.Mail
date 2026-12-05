namespace DRIT.Mail.Rfc.Mime.Parsing
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     Scans a MIME multipart body for boundary delimiters and splits it into individual
    ///     parts (RFC 2046 §5.1.1). Each part's raw bytes (headers + body) are returned for
    ///     further parsing by <see cref="MimeReader"/>.
    /// </summary>
    public static class MultipartParser
    {
        /// <summary>
        ///     Splits the specified body bytes into individual part byte arrays using the given
        ///     boundary string. The preamble (before the first boundary) and epilogue (after the
        ///     closing boundary) are discarded.
        /// </summary>
        /// <param name="body">Specifies the body value.</param>
        /// <param name="boundary">Specifies the boundary value.</param>
        public static IReadOnlyList<byte[]> Split(byte[] body, string boundary)
        {
            if (body == null)
            {
                throw new ArgumentNullException(nameof(body));
            }

            if (string.IsNullOrEmpty(boundary))
            {
                throw new ArgumentException("Boundary must not be null or empty.", nameof(boundary));
            }

            string delimiter = "--" + boundary;
            byte[] delimiterBytes = Encoding.ASCII.GetBytes(delimiter);
            string closeDelimiter = delimiter + "--";

            var parts = new List<byte[]>();
            var matches = FindDelimiterPositions(body, delimiterBytes);

            if (matches.Count == 0)
            {
                return parts;
            }

            for (int i = 0; i < matches.Count; i++)
            {
                int delimiterStart = matches[i];
                int delimiterEnd = delimiterStart + delimiterBytes.Length;

                // Check if this is the close delimiter (boundary--)
                bool isClose = delimiterEnd + 1 < body.Length &&
                    body[delimiterEnd] == (byte)'-' &&
                    body[delimiterEnd + 1] == (byte)'-';
                if (isClose)
                {
                    break;
                }

                // Skip the CRLF after the delimiter line
                int partStart = SkipLineEnd(body, delimiterEnd);

                // Part ends at the next delimiter (or end of body for last part)
                int partEnd;
                if (i + 1 < matches.Count)
                {
                    // Part ends just before the CRLF preceding the next delimiter
                    partEnd = matches[i + 1];
                    // Strip the trailing CRLF that precedes the next delimiter
                    partEnd = StripPrecedingCrlf(body, partEnd);
                }
                else
                {
                    partEnd = body.Length;
                }

                if (partEnd < partStart)
                {
                    partEnd = partStart;
                }

                int len = partEnd - partStart;
                byte[] part = new byte[len];
                Array.Copy(body, partStart, part, 0, len);
                parts.Add(part);
            }

            return parts;
        }

        private static List<int> FindDelimiterPositions(byte[] body, byte[] delimiter)
        {
            var positions = new List<int>();
            int i = 0;
            while (i <= body.Length - delimiter.Length)
            {
                bool match = true;
                for (int j = 0; j < delimiter.Length; j++)
                {
                    if (body[i + j] != delimiter[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match && IsAtLineStart(body, i))
                {
                    positions.Add(i);
                    i += delimiter.Length;
                }
                else
                {
                    i++;
                }
            }

            return positions;
        }

        private static bool IsAtLineStart(byte[] body, int pos)
        {
            if (pos == 0)
            {
                return true;
            }

            return body[pos - 1] == (byte)'\n' || body[pos - 1] == (byte)'\r';
        }

        private static int SkipLineEnd(byte[] body, int pos)
        {
            while (pos < body.Length && (body[pos] == (byte)'\r' || body[pos] == (byte)'\n'))
            {
                pos++;
            }

            return pos;
        }

        private static int StripPrecedingCrlf(byte[] body, int pos)
        {
            if (pos > 0 && body[pos - 1] == (byte)'\n')
            {
                pos--;
                if (pos > 0 && body[pos - 1] == (byte)'\r')
                {
                    pos--;
                }
            }

            return pos;
        }
    }
}
