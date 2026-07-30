namespace DRIT.Mail.Rfc.VCard.Parsing
{
    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Decodes (unescapes) vCard text values (RFC 6350 §3.4). Delegates to the shared
    ///     <see cref="TextEscape"/> implementation which is identical for iCalendar and vCard.
    /// </summary>
    public static class VCardTextDecoder
    {
        /// <summary>
        ///     Unescapes special characters (<c>\n</c>, <c>\,</c>, <c>\;</c>, <c>\\</c>) in a
        ///     vCard text value.
        /// </summary>
        /// <param name="text">The escaped text.</param>
        /// <returns>The unescaped text.</returns>
        public static string Unescape(string text)
        {
            return TextEscape.Unescape(text);
        }
    }
}