namespace DRIT.Mail.Rfc.Mbox
{
    using System;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     A parsed MBOX "From " delimiter line (RFC 4155 §2). Carries the
    ///     envelope sender and the delivery timestamp.
    /// </summary>
    public sealed class MboxFromLine
    {
        private static readonly string[] CtimeFormats =
        {
            "ddd MMM d HH:mm:ss yyyy",
            "ddd MMM d HH:mm:ss zzz yyyy",
            "ddd MMM  d HH:mm:ss yyyy",
            "ddd MMM  d HH:mm:ss zzz yyyy",
            "ddd MMM d HH:mm:ss zzz 'GMT' yyyy",
            "ddd MMM d HH:mm:ss 'GMT' yyyy",
            "ddd MMM d HH:mm:ss zzzz yyyy",
            "ddd MMM d HH:mm:ss zzzz 'GMT' yyyy",
        };

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxFromLine"/> class.
        /// </summary>
        /// <param name="envelopeSender">The envelope sender (return path) without angle brackets.</param>
        /// <param name="timestamp">The delivery timestamp, or null if not present.</param>
        /// <param name="rawLine">The raw From line text, including the leading "From " but excluding the line terminator.</param>
        public MboxFromLine(string envelopeSender, DateTimeOffset? timestamp, string rawLine)
        {
            this.EnvelopeSender = envelopeSender ?? throw new ArgumentNullException(nameof(envelopeSender));
            this.Timestamp = timestamp;
            this.RawLine = rawLine ?? throw new ArgumentNullException(nameof(rawLine));
        }

        /// <summary>
        ///     Gets the envelope sender (return path) without angle brackets.
        /// </summary>
        public string EnvelopeSender { get; }

        /// <summary>
        ///     Gets the delivery timestamp, or null if the From line had no
        ///     parseable timestamp.
        /// </summary>
        public DateTimeOffset? Timestamp { get; }

        /// <summary>
        ///     Gets the raw From line text, including the leading "From " but
        ///     excluding the line terminator.
        /// </summary>
        public string RawLine { get; }

        /// <summary>
        ///     Formats this From line for writing: the envelope sender and the time in UTC
        ///     as <c>asctime</c> (<c>Fri Nov 21 10:00:00 2025</c>), the form that mbox readers
        ///     expect (RFC 4155 §3).
        /// </summary>
        public string ToCanonicalString()
        {
            var sb = new StringBuilder();
            sb.Append("From ");
            sb.Append(this.EnvelopeSender);

            if (this.Timestamp.HasValue)
            {
                sb.Append(' ');
                sb.Append(FormatTimestamp(this.Timestamp.Value));
            }

            return sb.ToString();
        }

        /// <summary>
        ///     Parses a raw From line (with or without the leading "From ")
        ///     into an <see cref="MboxFromLine"/>.
        /// </summary>
        /// <param name="rawLine">The raw From line text, without the line terminator.</param>
        /// <returns>The parsed From line, or null if <paramref name="rawLine"/> is not a valid From line.</returns>
        internal static MboxFromLine? Parse(string? rawLine)
        {
            if (rawLine == null)
            {
                return null;
            }

            string line = rawLine;
            bool hadFromPrefix = line.StartsWith("From ", StringComparison.Ordinal);
            if (hadFromPrefix)
            {
                line = line.Substring(5);
            }

            line = line.Trim();

            if (line.Length == 0)
            {
                if (hadFromPrefix)
                {
                    return new MboxFromLine(string.Empty, null, rawLine);
                }

                return null;
            }

            int spaceIndex = line.IndexOf(' ');
            string sender;
            string? timestampPart = null;

            if (spaceIndex < 0)
            {
                sender = line;
            }
            else
            {
                sender = line.Substring(0, spaceIndex);
                timestampPart = line.Substring(spaceIndex + 1).Trim();

                if (timestampPart.Length == 0)
                {
                    timestampPart = null;
                }
            }

            if (sender.Length >= 2 && sender[0] == '<' && sender[sender.Length - 1] == '>')
            {
                sender = sender.Substring(1, sender.Length - 2);
            }

            DateTimeOffset? timestamp = null;
            if (timestampPart != null)
            {
                timestamp = ParseTimestamp(timestampPart);
            }

            return new MboxFromLine(sender, timestamp, rawLine);
        }

        private static DateTimeOffset? ParseTimestamp(string timestampPart)
        {
            if (DateTimeOffset.TryParse(timestampPart, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset isoResult))
            {
                return isoResult;
            }

            foreach (string format in CtimeFormats)
            {
                if (DateTimeOffset.TryParseExact(timestampPart, format, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset ctimeResult))
                {
                    return ctimeResult;
                }
            }

            return null;
        }

        private static string FormatTimestamp(DateTimeOffset timestamp)
        {
            DateTime utc = timestamp.UtcDateTime;
            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} {1} {2,2} {3:HH:mm:ss} {4}",
                utc.ToString("ddd", CultureInfo.InvariantCulture),
                utc.ToString("MMM", CultureInfo.InvariantCulture),
                utc.Day,
                utc,
                utc.Year);
        }
    }
}