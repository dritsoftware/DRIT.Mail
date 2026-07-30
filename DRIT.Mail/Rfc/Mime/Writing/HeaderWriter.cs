namespace DRIT.Mail.Rfc.Mime.Writing
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Mime.Encodings;

    /// <summary>
    ///     Writes MIME headers with proper folding at 78 characters (RFC 5322 §2.2.3).
    /// </summary>
    public static class HeaderWriter
    {
        private const int MaxLineLength = 78;

        /// <summary>
        ///     Writes a header line (name: value) to the specified <see cref="StringBuilder"/>,
        ///     folding lines that exceed 78 characters.
        /// </summary>
        public static void Write(StringBuilder sb, string name, string value)
        {
            if (sb == null)
            {
                throw new ArgumentNullException(nameof(sb));
            }

            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Header name must not be null or empty.", nameof(name));
            }

            string line = name + ": " + (value ?? string.Empty);
            FoldLine(sb, line);
            sb.Append("\r\n");
        }

        /// <summary>
        ///     Folds a long header line at whitespace boundaries, inserting CRLF + space
        ///     continuation markers. If no suitable whitespace is found, the line is left
        ///     unfolded (tolerant behavior for very long tokens).
        /// </summary>
        public static void FoldLine(StringBuilder sb, string line)
        {
            if (line.Length <= MaxLineLength)
            {
                sb.Append(line);
                return;
            }

            int pos = 0;
            while (pos < line.Length)
            {
                int chunkSize = Math.Min(MaxLineLength, line.Length - pos);

                if (pos + chunkSize < line.Length)
                {
                    // Try to fold at a whitespace boundary
                    int foldAt = -1;
                    for (int i = pos + chunkSize; i > pos; i--)
                    {
                        if (line[i - 1] == ' ' || line[i - 1] == '\t')
                        {
                            foldAt = i;
                            break;
                        }
                    }

                    if (foldAt > pos)
                    {
                        chunkSize = foldAt - pos;
                    }
                }

                if (pos > 0)
                {
                    sb.Append("\r\n ");
                }

                sb.Append(line, pos, chunkSize);
                pos += chunkSize;
            }
        }
    }
}