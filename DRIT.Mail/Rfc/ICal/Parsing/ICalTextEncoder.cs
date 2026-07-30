namespace DRIT.Mail.Rfc.ICal.Parsing
{
    using DRIT.Mail.Rfc.Shared;

    /// <summary>
    ///     Encodes (escapes) iCalendar text values for serialization (RFC 5545 §3.3.11).
    ///     Delegates to the shared <see cref="TextEscape"/> implementation which is identical
    ///     for iCalendar and vCard.
    /// </summary>
    public static class ICalTextEncoder
    {
        /// <summary>
        ///     Escapes special characters (backslash, comma, semicolon, newline) in an
        ///     iCalendar text value.
        /// </summary>
        /// <param name="text">The text to escape.</param>
        /// <returns>The escaped text.</returns>
        public static string Escape(string text)
        {
            return TextEscape.Escape(text);
        }
    }
}