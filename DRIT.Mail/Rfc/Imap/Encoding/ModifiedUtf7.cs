namespace DRIT.Mail.Rfc.Imap.Encoding
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     Encodes and decodes mailbox names using the modified UTF-7 encoding
    ///     defined in RFC 3501 §5.1.3. ASCII characters (except <c>&amp;</c>)
    ///     are represented as-is; <c>&amp;</c> is encoded as <c>&amp;-</c>;
    ///     non-ASCII characters are encoded as modified base64 (no padding)
    ///     wrapped in <c>&amp;...-</c>.
    /// </summary>
    public static class ModifiedUtf7
    {
        private const string Base64Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

        /// <summary>
        ///     Encodes a Unicode string into modified UTF-7.
        /// </summary>
        /// <param name="text">The text to encode.</param>
        /// <returns>The modified UTF-7 encoded string.</returns>
        public static string Encode(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            if (text.Length == 0)
            {
                return string.Empty;
            }

            var result = new StringBuilder(text.Length);
            int i = 0;

            while (i < text.Length)
            {
                char c = text[i];

                if (IsAsciiPrintable(c) && c != '&')
                {
                    result.Append(c);
                    i++;
                    continue;
                }

                if (c == '&')
                {
                    result.Append("&-");
                    i++;
                    continue;
                }

                int start = i;
                while (i < text.Length)
                {
                    char ch = text[i];
                    if (IsAsciiPrintable(ch) || ch == '&')
                    {
                        break;
                    }

                    i++;
                }

                string substring = text.Substring(start, i - start);
                byte[] utf16Be = EncodeUtf16Be(substring);
                string b64 = Convert.ToBase64String(utf16Be);
                b64 = b64.TrimEnd('=');
                result.Append('&').Append(b64).Append('-');
            }

            return result.ToString();
        }

        /// <summary>
        ///     Decodes a modified UTF-7 string back to Unicode.
        /// </summary>
        /// <param name="text">The modified UTF-7 encoded string.</param>
        /// <returns>The decoded Unicode string.</returns>
        public static string Decode(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            if (text.Length == 0)
            {
                return string.Empty;
            }

            var result = new StringBuilder(text.Length);
            int i = 0;

            while (i < text.Length)
            {
                char c = text[i];

                if (c != '&')
                {
                    result.Append(c);
                    i++;
                    continue;
                }

                if (i + 1 < text.Length && text[i + 1] == '-')
                {
                    result.Append('&');
                    i += 2;
                    continue;
                }

                int end = text.IndexOf('-', i + 1);
                if (end < 0)
                {
                    throw new FormatException(
                        "Malformed modified UTF-7: '&' without closing '-'.");
                }

                string b64 = text.Substring(i + 1, end - i - 1);
                if (b64.Length > 0)
                {
                    int pad = (4 - (b64.Length % 4)) % 4;
                    string padded = b64 + new string('=', pad);
                    byte[] bytes;
                    try
                    {
                        bytes = Convert.FromBase64String(padded);
                    }
                    catch (FormatException ex)
                    {
                        throw new FormatException(
                            "Malformed modified UTF-7: invalid base64 in encoded segment.", ex);
                    }

                    string decoded = DecodeUtf16Be(bytes);
                    result.Append(decoded);
                }

                i = end + 1;
            }

            return result.ToString();
        }

        private static bool IsAsciiPrintable(char c)
        {
            return c >= 0x20 && c <= 0x7E;
        }

        private static byte[] EncodeUtf16Be(string s)
        {
            byte[] bytes = new byte[s.Length * 2];
            for (int i = 0; i < s.Length; i++)
            {
                int code = s[i];
                bytes[i * 2] = (byte)(code >> 8);
                bytes[i * 2 + 1] = (byte)(code & 0xFF);
            }

            return bytes;
        }

        private static string DecodeUtf16Be(byte[] bytes)
        {
            if (bytes.Length % 2 != 0)
            {
                throw new FormatException(
                    "Malformed modified UTF-7: odd number of bytes in encoded segment.");
            }

            var sb = new StringBuilder(bytes.Length / 2);
            for (int i = 0; i < bytes.Length; i += 2)
            {
                int code = (bytes[i] << 8) | bytes[i + 1];
                sb.Append((char)code);
            }

            return sb.ToString();
        }
    }
}