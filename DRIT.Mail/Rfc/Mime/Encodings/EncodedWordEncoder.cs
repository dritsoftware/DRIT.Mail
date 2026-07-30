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
        public static string Encode(string text, string charset, char encoding)
        {
            if (text == null)
            {
                return string.Empty;
            }

            bool needsEncoding = false;
            foreach (char c in text)
            {
                if (c > 127)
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
                enc = Encoding.GetEncoding(charset);
            }
            catch
            {
                enc = Encoding.UTF8;
                charset = "utf-8";
            }

            byte[] bytes = enc.GetBytes(text);
            string encoded;

            if (encoding == 'Q' || encoding == 'q')
            {
                encoded = EncodeQ(bytes);
            }
            else
            {
                encoded = Base64.Encode(bytes);
            }

            return "=?" + charset + "?" + char.ToUpperInvariant(encoding) + "?" + encoded + "?=";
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