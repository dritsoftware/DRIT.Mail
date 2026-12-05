namespace DRIT.Mail.Rfc.Mime.Encodings
{
    using System.Text;

    /// <summary>
    ///     Encodes binary data to Base64 with MIME line wrapping (76 characters per line).
    /// </summary>
    public static class Base64Encoder
    {
        private const int MaxLineLength = 76;

        /// <summary>
        ///     Encodes binary data to a Base64 string with lines wrapped at 76 characters,
        ///     separated by CRLF.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static string Encode(byte[] data)
        {
            string encoded = Shared.Base64.Encode(data);
            if (encoded.Length <= MaxLineLength)
            {
                return encoded;
            }

            var sb = new StringBuilder(encoded.Length + encoded.Length / MaxLineLength * 2);
            for (int i = 0; i < encoded.Length; i += MaxLineLength)
            {
                int len = System.Math.Min(MaxLineLength, encoded.Length - i);
                if (sb.Length > 0)
                {
                    sb.Append("\r\n");
                }

                sb.Append(encoded, i, len);
            }

            return sb.ToString();
        }
    }
}
