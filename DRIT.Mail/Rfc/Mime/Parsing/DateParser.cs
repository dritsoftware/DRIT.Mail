namespace DRIT.Mail.Rfc.Mime.Parsing
{
    using System;
    using System.Globalization;

    /// <summary>
    ///     Parses RFC 5322 §3.6.1 date-time values (e.g.
    ///     <c>Fri, 18 Jul 2026 14:30:00 +0200</c>).
    /// </summary>
    public static class DateParser
    {
        /// <summary>
        ///     Parses an RFC 5322 date-time string. Returns null if parsing fails.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static DateTimeOffset? Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            string cleaned = text.Trim();

            // Remove optional day-of-week prefix (e.g. "Fri, ")
            int comma = cleaned.IndexOf(',');
            if (comma >= 0 && comma < 10)
            {
                cleaned = cleaned.Substring(comma + 1).Trim();
            }

            // Normalize obsolete timezone names to numeric offsets
            cleaned = NormalizeTimeZone(cleaned);

            // Try several format patterns
            string[] formats =
            {
                "d MMM yyyy HH:mm:ss zzz",
                "d MMM yyyy HH:mm:ss zzzz",
                "d MMM yyyy HH:mm:ss 'UT'",
                "d MMM yyyy HH:mm:ss 'GMT'",
                "d MMM yyyy HH:mm:ss",
                "dd MMM yyyy HH:mm:ss zzz",
                "dd MMM yyyy HH:mm:ss zzzz",
                "dd MMM yyyy HH:mm:ss",
                "d MMM yyyy H:mm:ss zzz",
                "d MMM yyyy H:mm:ss",
            };

            try
            {
                var ci = CultureInfo.InvariantCulture;
                foreach (string fmt in formats)
                {
                    if (DateTimeOffset.TryParseExact(
                        cleaned,
                        fmt,
                        ci,
                        DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal,
                        out DateTimeOffset result))
                    {
                        return result;
                    }
                }

                // Last resort: try general parse
                if (DateTimeOffset.TryParse(cleaned, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset general))
                {
                    return general;
                }
            }
            catch
            {
                // Ignore parse errors
            }

            return null;
        }

        private static string NormalizeTimeZone(string text)
        {
            // Replace common obsolete timezone abbreviations with numeric offsets
            var replacements = new[]
            {
                (" UT ", " +0000 "),
                (" GMT ", " +0000 "),
                (" UTC ", " +0000 "),
                (" EST ", " -0500 "),
                (" EDT ", " -0400 "),
                (" CST ", " -0600 "),
                (" CDT ", " -0500 "),
                (" MST ", " -0700 "),
                (" MDT ", " -0600 "),
                (" PST ", " -0800 "),
                (" PDT ", " -0700 "),
            };

            string result = " " + text + " ";
            foreach (var (abbrev, offset) in replacements)
            {
                result = result.Replace(abbrev, offset);
            }

            return result.Trim();
        }
    }
}
