namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Globalization;

    /// <summary>
    ///     A UTC offset value (RFC 5545 §3.3.14), the difference between local time and UTC.
    ///     Serialized as <c>+HHMM</c> or <c>-HHMM</c> (optionally with seconds:
    ///     <c>+HHMMSS</c>).
    /// </summary>
    public sealed class UtcOffset
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="UtcOffset"/> class.
        /// </summary>
        /// <param name="offset">The offset from UTC.</param>
        public UtcOffset(TimeSpan offset)
        {
            this.Offset = offset;
        }

        /// <summary>
        ///     Gets the offset from UTC.
        /// </summary>
        public TimeSpan Offset { get; }

        /// <summary>
        ///     Parses a UTC offset string (RFC 5545 §3.3.14). Supports <c>+HHMM</c>,
        ///     <c>-HHMM</c>, and <c>+HHMMSS</c> / <c>-HHMMSS</c>.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static UtcOffset Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            string v = text.Trim();
            if (v.Length < 5 || (v[0] != '+' && v[0] != '-'))
            {
                throw new FormatException("Invalid UTC offset: " + text);
            }

            bool negative = v[0] == '-';
            int hours = int.Parse(v.Substring(1, 2), CultureInfo.InvariantCulture);
            int minutes = 0;
            int seconds = 0;

            if (v.Length >= 5)
            {
                minutes = int.Parse(v.Substring(3, 2), CultureInfo.InvariantCulture);
            }

            if (v.Length >= 7)
            {
                seconds = int.Parse(v.Substring(5, 2), CultureInfo.InvariantCulture);
            }

            TimeSpan ts = new TimeSpan(hours, minutes, seconds);
            if (negative)
            {
                ts = ts.Negate();
            }

            return new UtcOffset(ts);
        }

        /// <summary>
        ///     Formats this offset for iCalendar serialization (e.g. <c>+0200</c>).
        /// </summary>
        public override string ToString()
        {
            var ts = this.Offset;
            var sb = new System.Text.StringBuilder();
            if (ts < TimeSpan.Zero)
            {
                sb.Append('-');
                ts = ts.Negate();
            }
            else
            {
                sb.Append('+');
            }

            sb.Append(ts.Hours.ToString("D2", CultureInfo.InvariantCulture));
            sb.Append(ts.Minutes.ToString("D2", CultureInfo.InvariantCulture));
            if (ts.Seconds > 0)
            {
                sb.Append(ts.Seconds.ToString("D2", CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }
    }
}
