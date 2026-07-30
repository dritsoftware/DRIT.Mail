namespace DRIT.Mail.Rfc.ICal.Parsing
{
    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Decodes (unescapes) iCalendar text values (RFC 5545 §3.3.11). Delegates to the
    ///     shared <see cref="TextEscape"/> implementation which is identical for iCalendar
    ///     and vCard.
    /// </summary>
    public static class ICalTextDecoder
    {
        /// <summary>
        ///     Unescapes special characters (<c>\n</c>, <c>\,</c>, <c>\;</c>, <c>\\</c>) in an
        ///     iCalendar text value.
        /// </summary>
        /// <param name="text">The escaped text.</param>
        /// <returns>The unescaped text.</returns>
        public static string Unescape(string text)
        {
            return TextEscape.Unescape(text);
        }
    }
}