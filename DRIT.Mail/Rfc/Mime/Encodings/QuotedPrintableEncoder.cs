namespace DRIT.Mail.Rfc.Mime.Encodings
{
    /// <summary>
    ///     Encodes binary data to Quoted-Printable (RFC 2045 §6.7).
    /// </summary>
    public static class QuotedPrintableEncoder
    {
        /// <summary>
        ///     Encodes binary data to a Quoted-Printable string with lines wrapped at 76 characters.
        /// </summary>
        /// <param name="data">The data to process.</param>
        public static string Encode(byte[] data)
        {
            return Shared.QuotedPrintable.Encode(data);
        }
    }
}
