namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Globalization;

    /// <summary>
    ///     An iCalendar date-time value (RFC 5545 §3.3.5). Can be UTC, local (with a TZID
    ///     parameter), or date-only. Immutable after construction.
    /// </summary>
    public sealed class ICalDateTime
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalDateTime"/> class.
        /// </summary>
        /// <param name="value">The date-time value.</param>
        /// <param name="isUtc"><c>true</c> if the value is in UTC.</param>
        /// <param name="isDateOnly"><c>true</c> if the value is a date with no time component.</param>
        /// <param name="timeZoneId">The TZID parameter value, or null for UTC/floating.</param>
        public ICalDateTime(DateTime value, bool isUtc, bool isDateOnly, string? timeZoneId)
        {
            this.Value = value;
            this.IsUtc = isUtc;
            this.IsDateOnly = isDateOnly;
            this.TimeZoneId = timeZoneId;
        }

        /// <summary>
        ///     Gets the date-time value.
        /// </summary>
        public DateTime Value { get; }

        /// <summary>
        ///     Gets a value indicating whether the date-time is in UTC (has a trailing <c>Z</c>).
        /// </summary>
        public bool IsUtc { get; }

        /// <summary>
        ///     Gets a value indicating whether the value is a date with no time component
        ///     (<c>VALUE=DATE</c>).
        /// </summary>
        public bool IsDateOnly { get; }

        /// <summary>
        ///     Gets the TZID parameter value, or null if the date-time is UTC or floating.
        /// </summary>
        public string? TimeZoneId { get; }

        /// <summary>
        ///     Converts this date-time to a <see cref="DateTimeOffset"/>. If this date-time is
        ///     UTC, the offset is <see cref="TimeSpan.Zero"/>. If a <paramref name="tz"/> is
        ///     provided and has a matching <see cref="TimeZoneId"/>, that timezone's offset is
        ///     used. Otherwise the local offset is assumed.
        /// </summary>
        /// <param name="tz">Specifies the tz value.</param>
        public DateTimeOffset AsDateTimeOffset(TimeZoneInfo? tz = null)
        {
            if (this.IsUtc)
            {
                return new DateTimeOffset(DateTime.SpecifyKind(this.Value, DateTimeKind.Utc), TimeSpan.Zero);
            }

            if (this.IsDateOnly)
            {
                return new DateTimeOffset(this.Value.Date);
            }

            if (tz != null)
            {
                return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(this.Value, DateTimeKind.Unspecified), tz);
            }

            return new DateTimeOffset(DateTime.SpecifyKind(this.Value, DateTimeKind.Local));
        }

        /// <summary>
        ///     Parses an iCalendar date-time or date value (RFC 5545 §3.3.5). Supports:
        ///     <c>YYYYMMDDTHHMMSSZ</c> (UTC), <c>YYYYMMDDTHHMMSS</c> (local), and
        ///     <c>YYYYMMDD</c> (date only). The TZID is set separately from the parsing of the
        ///     property's TZID parameter; this method only parses the raw value text.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static ICalDateTime Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            string v = text.Trim();

            if (v.Length == 8 && v.IndexOf('T') < 0)
            {
                DateTime date = DateTime.ParseExact(v, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None);
                return new ICalDateTime(date, false, true, null);
            }

            bool isUtc = v.Length > 0 && v[v.Length - 1] == 'Z';
            if (isUtc)
            {
                v = v.Substring(0, v.Length - 1);
            }

            string format = DetermineDateTimeFormat(v);
            DateTime dt = DateTime.ParseExact(v, format, CultureInfo.InvariantCulture, DateTimeStyles.None);
            return new ICalDateTime(dt, isUtc, false, null);
        }

        /// <summary>
        ///     Formats this date-time for iCalendar serialization. Date-only produces
        ///     <c>YYYYMMDD</c>; UTC produces <c>YYYYMMDDTHHMMSSZ</c>; local produces
        ///     <c>YYYYMMDDTHHMMSS</c>.
        /// </summary>
        public override string ToString()
        {
            if (this.IsDateOnly)
            {
                return this.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            }

            string s = this.Value.ToString("yyyyMMddTHHmmss", CultureInfo.InvariantCulture);
            if (this.IsUtc)
            {
                s += "Z";
            }

            return s;
        }

        private static string DetermineDateTimeFormat(string v)
        {
            int tIndex = v.IndexOf('T');
            if (tIndex < 0)
            {
                return "yyyyMMdd";
            }

            int timeLen = v.Length - (tIndex + 1);
            switch (timeLen)
            {
                case 6:
                    return "yyyyMMddTHHmmss";
                case 4:
                    return "yyyyMMddTHHmm";
                case 9:
                    return "yyyyMMddTHHmmssfff";
                default:
                    return "yyyyMMddTHHmmss";
            }
        }
    }
}
