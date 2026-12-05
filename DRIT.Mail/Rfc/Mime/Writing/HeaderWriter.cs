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
        /// <param name="sb">Specifies the sb value.</param>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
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

            CheckName(name);
            string line = name + ": " + Utf8AsBytes(SingleLine(value ?? string.Empty));
            FoldLine(sb, line);
            sb.Append("\r\n");
        }

        /// <summary>
        ///     A header name is printable ASCII without a colon or a space (RFC 5322 §2.2): anything else, a line end in
        ///     particular, would start another header.
        /// </summary>
        private static void CheckName(string name)
        {
            foreach (char c in name)
            {
                if (c < 33 || c > 126 || c == ':')
                {
                    throw new ArgumentException("The header name has a character that is not allowed in a header name.", nameof(name));
                }
            }
        }

        /// <summary>
        ///     The value of a header is one logical line. A CR or LF in it (a subject, a display name or an address that
        ///     comes from outside) would end the header and start a new one, so each line end, with the white space after
        ///     it, becomes one space, and other control characters become spaces. (A fold is made here, by
        ///     <see cref="FoldLine"/>.)
        /// </summary>
        internal static string SingleLine(string value)
        {
            bool clean = true;
            foreach (char c in value)
            {
                if ((c < 0x20 && c != '\t') || c == 0x7F)
                {
                    clean = false;
                    break;
                }
            }

            if (clean)
            {
                return value;
            }

            var sb = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '\r' || c == '\n')
                {
                    while (i + 1 < value.Length && (value[i + 1] == '\r' || value[i + 1] == '\n'))
                    {
                        i++;
                    }

                    while (i + 1 < value.Length && (value[i + 1] == ' ' || value[i + 1] == '\t'))
                    {
                        i++;
                    }

                    sb.Append(' ');
                }
                else if ((c < 0x20 && c != '\t') || c == 0x7F)
                {
                    sb.Append(' ');
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Text that is still not ASCII at this point (an internationalised address, RFC 6532) is written as
        ///     UTF-8: every byte is one character of the string, as <see cref="MimeWriter"/> writes characters
        ///     as bytes.
        /// </summary>
        private static string Utf8AsBytes(string text)
        {
            bool ascii = true;
            foreach (char c in text)
            {
                if (c > 127)
                {
                    ascii = false;
                    break;
                }
            }

            if (ascii)
            {
                return text;
            }

            byte[] bytes = Encoding.UTF8.GetBytes(text);
            var sb = new StringBuilder(bytes.Length);
            foreach (byte b in bytes)
            {
                sb.Append((char)b);
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Folds a long header line at whitespace boundaries, inserting CRLF + space
        ///     continuation markers. If no suitable whitespace is found, the line is left
        ///     unfolded (tolerant behavior for very long tokens).
        /// </summary>
        /// <param name="sb">Specifies the sb value.</param>
        /// <param name="line">Specifies the line value.</param>
        public static void FoldLine(StringBuilder sb, string line)
        {
            int position = 0;
            while (line.Length - position > MaxLineLength)
            {
                // The last white space that keeps the line within the limit; when a word is longer than that, the
                // next white space after it. Text is never cut in the middle of a word (RFC 5322 §2.2.3: a fold is
                // CRLF in front of white space that is already there).
                int fold = -1;
                for (int i = position + MaxLineLength; i > position; i--)
                {
                    if (line[i] == ' ' || line[i] == '\t')
                    {
                        fold = i;
                        break;
                    }
                }

                if (fold < 0)
                {
                    fold = line.IndexOfAny(new[] { ' ', '\t' }, position + MaxLineLength + 1);
                    if (fold < 0)
                    {
                        break;
                    }
                }

                sb.Append(line, position, fold - position);
                sb.Append("\r\n");
                position = fold;
            }

            sb.Append(line, position, line.Length - position);
        }
    }
}
