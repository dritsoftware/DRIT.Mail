namespace DRIT.Mail.Rfc.Mime.Encodings
{
    /// <summary>
    ///     Decodes Base64-encoded content, tolerating embedded whitespace (RFC 2045 §6.8).
    /// </summary>
    public static class Base64Decoder
    {
        /// <summary>
        ///     Decodes a Base64 string to binary data. Whitespace within the input is skipped.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static byte[] Decode(string text)
        {
            return Shared.Base64.Decode(text);
        }
    }
}
