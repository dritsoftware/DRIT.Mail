namespace DRIT.Mail.Rfc.Mime.Encodings
{
    using System.Text;

    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Encodes header text containing non-ASCII characters as RFC 2047 encoded words
    ///     (<c>=?utf-8?B?...?=</c> or <c>=?utf-8?Q?...?=</c>).
    /// </summary>
    public static class EncodedWordEncoder
    {
        /// <summary>
        ///     Encodes the specified text as an RFC 2047 encoded word using Base64 encoding
        ///     and UTF-8 charset. If the text is ASCII-only, it is returned unchanged.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static string Encode(string text)
        {
            return Encode(text, "utf-8", 'B');
        }

        /// <summary>
        ///     Encodes the specified text as an RFC 2047 encoded word with the specified charset
        ///     and encoding. If the text is ASCII-only, it is returned unchanged.
        /// </summary>
        /// <param name="charset">The charset name (e.g. <c>utf-8</c>, <c>iso-8859-1</c>).</param>
        /// <param name="encoding">The encoding character: <c>B</c> for Base64 or <c>Q</c> for Q-encoding.</param>
        /// <param name="text">Specifies the text value.</param>
        public static string Encode(string text, string charset, char encoding)
        {
            if (text == null)
            {
                return string.Empty;
            }

            // a line break is not part of the text of a header value: it is one space (RFC 5322 3.2.2)
            text = System.Text.RegularExpressions.Regex.Replace(text, "[\r\n]+[ \t]*", " ");

            bool needsEncoding = false;
            foreach (char c in text)
            {
                // non-ASCII text, and a control character that a header cannot hold as it is (the ESC of ISO-2022-JP text,
                // for example): both are carried in an encoded word. A line break is not: the writer makes it a space.
                if (c > 127 || (c < 0x20 && c != '\t' && c != '\r' && c != '\n') || c == 0x7F)
                {
                    needsEncoding = true;
                    break;
                }
            }

            if (!needsEncoding)
            {
                return text;
            }

            Encoding enc;
            try
            {
                enc = TextEncodings.Get(charset);
            }
            catch
            {
                enc = Encoding.UTF8;
                charset = "utf-8";
            }

            // An encoded word is at most 75 characters long (RFC 2047 §2); a longer text is several words,
            // cut between characters and separated by white space, which the reader ignores between words.
            string prefix = "=?" + charset + "?" + char.ToUpperInvariant(encoding) + "?";
            int room = 75 - prefix.Length - 2;
            bool q = encoding == 'Q' || encoding == 'q';
            var words = new System.Collections.Generic.List<string>();
            var current = new System.Collections.Generic.List<byte>();
            int index = 0;
            while (index < text.Length)
            {
                int length = char.IsHighSurrogate(text[index]) && index + 1 < text.Length ? 2 : 1;
                byte[] element = enc.GetBytes(text.Substring(index, length));
                index += length;

                current.AddRange(element);
                if (EncodedLength(current, q) > room && current.Count > element.Length)
                {
                    current.RemoveRange(current.Count - element.Length, element.Length);
                    words.Add(prefix + (q ? EncodeQ(current.ToArray()) : Base64.Encode(current.ToArray())) + "?=");
                    current.Clear();
                    current.AddRange(element);
                }
            }

            if (current.Count > 0)
            {
                words.Add(prefix + (q ? EncodeQ(current.ToArray()) : Base64.Encode(current.ToArray())) + "?=");
            }

            return string.Join(" ", words);
        }

        private static int EncodedLength(System.Collections.Generic.List<byte> bytes, bool q)
        {
            if (!q)
            {
                return (bytes.Count + 2) / 3 * 4;
            }

            return EncodeQ(bytes.ToArray()).Length;
        }

        private static string EncodeQ(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 3);
            foreach (byte b in bytes)
            {
                if (b == 0x20)
                {
                    sb.Append('_');
                }
                else if (b >= 33 && b <= 126 && b != '?' && b != '=' && b != '_')
                {
                    sb.Append((char)b);
                }
                else
                {
                    sb.Append('=');
                    sb.Append(((b >> 4) & 0xF).ToString("X"));
                    sb.Append((b & 0xF).ToString("X"));
                }
            }

            return sb.ToString();
        }
    }
}
