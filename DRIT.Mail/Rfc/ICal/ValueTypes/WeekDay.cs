namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Globalization;

    /// <summary>
    ///     A weekday with an optional ordinal, used in <c>BYDAY</c> recurrence rule parts
    ///     (RFC 5545 §3.3.10). For example, <c>MO</c> is Monday with no ordinal;
    ///     <c>1MO</c> is the first Monday; <c>-1FR</c> is the last Friday.
    /// </summary>
    public readonly struct WeekDay
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="WeekDay"/> struct.
        /// </summary>
        /// <param name="day">The day of week.</param>
        /// <param name="ordinal">The ordinal (1-based) or null for all occurrences.</param>
        public WeekDay(DayOfWeek day, int? ordinal)
        {
            this.Day = day;
            this.Ordinal = ordinal;
        }

        /// <summary>
        ///     Gets the day of week.
        /// </summary>
        public DayOfWeek Day { get; }

        /// <summary>
        ///     Gets the ordinal (1-based, positive for first/second/...; negative for last/
        ///     second-to-last/...), or null to match every occurrence of the weekday.
        /// </summary>
        public int? Ordinal { get; }

        /// <summary>
        ///     Parses a <c>BYDAY</c> weekday token such as <c>MO</c>, <c>1MO</c>, or <c>-1FR</c>.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static WeekDay Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            string v = text.Trim();
            if (v.Length < 2)
            {
                throw new FormatException("Invalid weekday: " + text);
            }

            int nameStart = 0;
            int? ordinal = null;
            if (v[0] == '+' || v[0] == '-')
            {
                int end = 1;
                while (end < v.Length && char.IsDigit(v[end]))
                {
                    end++;
                }

                if (end > 1)
                {
                    ordinal = int.Parse(v.Substring(0, end), CultureInfo.InvariantCulture);
                    nameStart = end;
                }
            }
            else if (char.IsDigit(v[0]))
            {
                int end = 0;
                while (end < v.Length && char.IsDigit(v[end]))
                {
                    end++;
                }

                if (end > 0)
                {
                    ordinal = int.Parse(v.Substring(0, end), CultureInfo.InvariantCulture);
                    nameStart = end;
                }
            }

            string dayName = v.Substring(nameStart).ToUpperInvariant();
            DayOfWeek dow = ParseDayName(dayName);
            return new WeekDay(dow, ordinal);
        }

        /// <summary>
        ///     Formats this weekday for iCalendar serialization (e.g. <c>MO</c>,
        ///     <c>1MO</c>, <c>-1FR</c>).
        /// </summary>
        public override string ToString()
        {
            string name = FormatDayName(this.Day);
            if (this.Ordinal.HasValue)
            {
                int o = this.Ordinal.Value;
                if (o >= 0)
                {
                    return o.ToString(CultureInfo.InvariantCulture) + name;
                }

                return o.ToString(CultureInfo.InvariantCulture) + name;
            }

            return name;
        }

        /// <summary>
        ///     Parses a two-letter day-of-week abbreviation (MO, TU, WE, TH, FR, SA, SU).
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public static DayOfWeek ParseDayName(string name)
        {
            switch (name.ToUpperInvariant())
            {
                case "SU":
                    return DayOfWeek.Sunday;
                case "MO":
                    return DayOfWeek.Monday;
                case "TU":
                    return DayOfWeek.Tuesday;
                case "WE":
                    return DayOfWeek.Wednesday;
                case "TH":
                    return DayOfWeek.Thursday;
                case "FR":
                    return DayOfWeek.Friday;
                case "SA":
                    return DayOfWeek.Saturday;
                default:
                    throw new FormatException("Unknown weekday: " + name);
            }
        }

        /// <summary>
        ///     Formats a <see cref="DayOfWeek"/> as a two-letter abbreviation.
        /// </summary>
        /// <param name="day">Specifies the day value.</param>
        public static string FormatDayName(DayOfWeek day)
        {
            switch (day)
            {
                case DayOfWeek.Sunday:
                    return "SU";
                case DayOfWeek.Monday:
                    return "MO";
                case DayOfWeek.Tuesday:
                    return "TU";
                case DayOfWeek.Wednesday:
                    return "WE";
                case DayOfWeek.Thursday:
                    return "TH";
                case DayOfWeek.Friday:
                    return "FR";
                case DayOfWeek.Saturday:
                    return "SA";
                default:
                    return "MO";
            }
        }
    }
}
