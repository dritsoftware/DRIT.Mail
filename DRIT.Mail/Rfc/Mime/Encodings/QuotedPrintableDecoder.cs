namespace DRIT.Mail.Rfc.Mime.Encodings
{
    /// <summary>
    ///     Decodes Quoted-Printable content (RFC 2045 §6.7).
    /// </summary>
    public static class QuotedPrintableDecoder
    {
        /// <summary>
        ///     Decodes Quoted-Printable bytes to the original binary data.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static byte[] Decode(byte[] data)
        {
            return Shared.QuotedPrintable.Decode(data);
        }

        /// <summary>
        ///     Decodes a Quoted-Printable string to the original binary data.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static byte[] Decode(string text)
        {
            return Shared.QuotedPrintable.Decode(text);
        }
    }
}
