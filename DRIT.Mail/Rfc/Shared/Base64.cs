namespace DRIT.Mail.Rfc.Shared
{
    using System;
    using System.Text;

    /// <summary>
    ///     Provides Base64 encoding and decoding (RFC 2045 §6.8). The decode method is
    ///     tolerant of embedded whitespace (CRLF, spaces) as permitted in MIME bodies.
    /// </summary>
    public static class Base64
    {
        /// <summary>
        ///     Encodes binary data to a Base64 string without line wrapping.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static string Encode(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            return Convert.ToBase64String(data);
        }

        /// <summary>
        ///     Decodes a Base64 string to binary data. Whitespace characters (space, tab, CR, LF)
        ///     within the input are silently skipped, as permitted by RFC 2045 §6.8.
        ///     Malformed input is handled gracefully.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static byte[] Decode(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            var sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (!char.IsWhiteSpace(c))
                {
                    sb.Append(c);
                }
            }

            string cleaned = sb.ToString();
            if (cleaned.Length == 0)
            {
                return Array.Empty<byte>();
            }

            int remainder = cleaned.Length % 4;
            if (remainder != 0)
            {
                cleaned = cleaned.PadRight(cleaned.Length + (4 - remainder), '=');
            }

            try
            {
                return Convert.FromBase64String(cleaned);
            }
            catch (FormatException)
            {
                return Array.Empty<byte>();
            }
        }
    }
}
