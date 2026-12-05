namespace DRIT.Mail.Rfc.Mime.Encodings
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Decodes RFC 2047 encoded words (<c>=?charset?encoding?encoded_text?=</c>) from
    ///     header field values.
    /// </summary>
    public static class EncodedWordDecoder
    {
        /// <summary>
        ///     Decodes all RFC 2047 encoded words in the given text, returning a fully decoded
        ///     string. Adjacent encoded words separated only by linear whitespace are concatenated
        ///     without an intervening space (RFC 2047 §6.2).
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static string Decode(string text)
        {
            if (text == null || text.Length == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(text.Length);
            int i = 0;
            bool previousWasEncodedWord = false;

            while (i < text.Length)
            {
                int start = text.IndexOf("=?", i, StringComparison.Ordinal);
                if (start < 0)
                {
                    AppendRaw(sb, text, i, text.Length, previousWasEncodedWord);
                    break;
                }

                int end = FindEncodedWordEnd(text, start);
                if (end < 0)
                {
                    AppendRaw(sb, text, i, text.Length, previousWasEncodedWord);
                    break;
                }

                string between = text.Substring(i, start - i);
                if (previousWasEncodedWord && IsWhitespaceOnly(between))
                {
                    // Adjacent encoded words: skip the whitespace between them.
                }
                else
                {
                    sb.Append(between);
                }

                string decoded = DecodeSingleEncodedWord(text, start, end);
                sb.Append(decoded);

                i = end + 2;
                previousWasEncodedWord = true;
            }

            return sb.ToString();
        }

        private static int FindEncodedWordEnd(string text, int start)
        {
            int q3 = text.IndexOf('?', start + 3);
            if (q3 < 0)
            {
                return -1;
            }

            int q4 = text.IndexOf('?', q3 + 1);
            if (q4 < 0)
            {
                return -1;
            }

            int end = text.IndexOf("?=", q4 + 1, StringComparison.Ordinal);
            if (end < 0)
            {
                return -1;
            }

            return end;
        }

        private static string DecodeSingleEncodedWord(string text, int start, int end)
        {
            // text[start..end] is like "=?charset?encoding?encoded_text?="
            int q1 = text.IndexOf('?', start + 2);
            string charset = text.Substring(start + 2, q1 - start - 2);

            int q2 = text.IndexOf('?', q1 + 1);
            string encoding = text.Substring(q1 + 1, q2 - q1 - 1).ToUpperInvariant();

            string encodedText = text.Substring(q2 + 1, end - q2 - 1);

            Encoding enc = GetEncoding(charset);
            byte[] decodedBytes;

            if (encoding == "B")
            {
                decodedBytes = Base64.Decode(encodedText);
            }
            else if (encoding == "Q")
            {
                decodedBytes = DecodeQEncoding(encodedText);
            }
            else
            {
                return text.Substring(start, end - start + 2);
            }

            return enc.GetString(decodedBytes);
        }

        private static byte[] DecodeQEncoding(string text)
        {
            var bytes = new List<byte>(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '_')
                {
                    bytes.Add(0x20);
                }
                else if (text[i] == '=' && i + 2 < text.Length)
                {
                    bytes.Add((byte)(HexValue(text[i + 1]) << 4 | HexValue(text[i + 2])));
                    i += 2;
                }
                else
                {
                    bytes.Add((byte)text[i]);
                }
            }

            return bytes.ToArray();
        }

        private static int HexValue(char c)
        {
            if (c >= '0' && c <= '9')
            {
                return c - '0';
            }

            if (c >= 'A' && c <= 'F')
            {
                return c - 'A' + 10;
            }

            if (c >= 'a' && c <= 'f')
            {
                return c - 'a' + 10;
            }

            return 0;
        }

        private static Encoding GetEncoding(string charset)
        {
            if (string.IsNullOrEmpty(charset))
            {
                return Encoding.UTF8;
            }

            try
            {
                return TextEncodings.Get(charset);
            }
            catch
            {
                return Encoding.UTF8;
            }
        }

        private static bool IsWhitespaceOnly(string text)
        {
            foreach (char c in text)
            {
                if (c != ' ' && c != '\t' && c != '\r' && c != '\n')
                {
                    return false;
                }
            }

            return true;
        }

        private static void AppendRaw(StringBuilder sb, string text, int start, int end, bool previousWasEncodedWord)
        {
            sb.Append(text, start, end - start);
        }
    }
}
