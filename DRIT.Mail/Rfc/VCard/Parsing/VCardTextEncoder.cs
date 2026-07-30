namespace DRIT.Mail.Rfc.VCard.Parsing
{
    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Encodes (escapes) vCard text values for serialization (RFC 6350 §3.4). Delegates to
    ///     the shared <see cref="TextEscape"/> implementation which is identical for iCalendar
    ///     and vCard.
    /// </summary>
    public static class VCardTextEncoder
    {
        /// <summary>
        ///     Escapes special characters (backslash, comma, semicolon, newline) in a vCard
        ///     text value.
        /// </summary>
        /// <param name="text">The text to escape.</param>
        /// <returns>The escaped text.</returns>
        public static string Escape(string text)
        {
            return TextEscape.Escape(text);
        }
    }
}