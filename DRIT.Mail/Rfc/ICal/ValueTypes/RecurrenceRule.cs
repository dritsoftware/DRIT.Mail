namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     A recurrence rule (RFC 5545 §3.3.10). Parsed but NOT evaluated in Phase 3.
    ///     Evaluation (generating occurrence dates) is Phase 4.
    /// </summary>
    public sealed class RecurrenceRule
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="RecurrenceRule"/> class.
        /// </summary>
        /// <param name="frequency">The recurrence frequency.</param>
        public RecurrenceRule(RecurrenceFrequency frequency)
        {
            this.Frequency = frequency;
            this.Interval = 1;
            this.WeekStart = DayOfWeek.Monday;
        }

        /// <summary>
        ///     Gets the recurrence frequency (DAILY, WEEKLY, MONTHLY, YEARLY, etc.).
        /// </summary>
        public RecurrenceFrequency Frequency { get; internal set; }

        /// <summary>
        ///     Gets the interval between recurrences (default 1).
        /// </summary>
        public int Interval { get; internal set; }

        /// <summary>
        ///     Gets the number of occurrences, or null if not specified.
        /// </summary>
        public int? Count { get; internal set; }

        /// <summary>
        ///     Gets the end date of the recurrence, or null if not specified.
        /// </summary>
        public ICalDateTime? Until { get; internal set; }

        /// <summary>
        ///     Gets the BYDAY list (weekdays with optional ordinals).
        /// </summary>
        public IReadOnlyList<WeekDay> ByDays { get; internal set; } = Array.Empty<WeekDay>();

        /// <summary>
        ///     Gets the BYMONTH list (1-12).
        /// </summary>
        public IReadOnlyList<int> ByMonths { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the BYMONTHDAY list (1-31, -1 to -31).
        /// </summary>
        public IReadOnlyList<int> ByMonthDays { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the BYWEEKNO list (1-53, -1 to -53).
        /// </summary>
        public IReadOnlyList<int> ByWeekNumbers { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the BYYEARDAY list (1-366, -1 to -366).
        /// </summary>
        public IReadOnlyList<int> ByYearDays { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the BYHOUR list (0-23).
        /// </summary>
        public IReadOnlyList<int> ByHours { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the BYMINUTE list (0-59).
        /// </summary>
        public IReadOnlyList<int> ByMinutes { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the BYSECOND list (0-60).
        /// </summary>
        public IReadOnlyList<int> BySeconds { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the BYSETPOS list (1-366, -1 to -366).
        /// </summary>
        public IReadOnlyList<int> BySetPositions { get; internal set; } = Array.Empty<int>();

        /// <summary>
        ///     Gets the week start day (default Monday).
        /// </summary>
        public DayOfWeek WeekStart { get; internal set; }

        /// <summary>
        ///     Parses a recurrence rule string (RFC 5545 §3.3.10). For example,
        ///     <c>FREQ=WEEKLY;INTERVAL=2;BYDAY=MO,WE,FR;COUNT=10</c>.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static RecurrenceRule Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            var rule = new RecurrenceRule(RecurrenceFrequency.Daily);
            string[] parts = text.Split(';');
            bool freqSet = false;

            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                int eq = trimmed.IndexOf('=');
                if (eq < 0)
                {
                    continue;
                }

                string name = trimmed.Substring(0, eq).Trim().ToUpperInvariant();
                string value = trimmed.Substring(eq + 1).Trim();

                switch (name)
                {
                    case "FREQ":
                        rule.Frequency = ParseFrequency(value);
                        freqSet = true;
                        break;
                    case "INTERVAL":
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int interval))
                        {
                            rule.Interval = interval;
                        }

                        break;
                    case "COUNT":
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count))
                        {
                            rule.Count = count;
                        }

                        break;
                    case "UNTIL":
                        rule.Until = ICalDateTime.Parse(value);
                        break;
                    case "BYDAY":
                        rule.ByDays = ParseWeekDays(value);
                        break;
                    case "BYMONTH":
                        rule.ByMonths = ParseIntList(value);
                        break;
                    case "BYMONTHDAY":
                        rule.ByMonthDays = ParseIntList(value);
                        break;
                    case "BYWEEKNO":
                        rule.ByWeekNumbers = ParseIntList(value);
                        break;
                    case "BYYEARDAY":
                        rule.ByYearDays = ParseIntList(value);
                        break;
                    case "BYHOUR":
                        rule.ByHours = ParseIntList(value);
                        break;
                    case "BYMINUTE":
                        rule.ByMinutes = ParseIntList(value);
                        break;
                    case "BYSECOND":
                        rule.BySeconds = ParseIntList(value);
                        break;
                    case "BYSETPOS":
                        rule.BySetPositions = ParseIntList(value);
                        break;
                    case "WKST":
                        rule.WeekStart = WeekDay.ParseDayName(value);
                        break;
                }
            }

            if (!freqSet)
            {
                throw new FormatException("Recurrence rule is missing FREQ: " + text);
            }

            return rule;
        }

        /// <summary>
        ///     Formats this recurrence rule for iCalendar serialization.
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("FREQ=").Append(FormatFrequency(this.Frequency));

            if (this.Interval != 1)
            {
                sb.Append(";INTERVAL=").Append(this.Interval.ToString(CultureInfo.InvariantCulture));
            }

            if (this.Count.HasValue)
            {
                sb.Append(";COUNT=").Append(this.Count.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (this.Until != null)
            {
                sb.Append(";UNTIL=").Append(this.Until.ToString());
            }

            if (this.ByDays.Count > 0)
            {
                sb.Append(";BYDAY=");
                for (int i = 0; i < this.ByDays.Count; i++)
                {
                    if (i > 0)
                    {
                        sb.Append(',');
                    }

                    sb.Append(this.ByDays[i].ToString());
                }
            }

            if (this.ByMonths.Count > 0)
            {
                sb.Append(";BYMONTH=").Append(JoinInts(this.ByMonths));
            }

            if (this.ByMonthDays.Count > 0)
            {
                sb.Append(";BYMONTHDAY=").Append(JoinInts(this.ByMonthDays));
            }

            if (this.ByWeekNumbers.Count > 0)
            {
                sb.Append(";BYWEEKNO=").Append(JoinInts(this.ByWeekNumbers));
            }

            if (this.ByYearDays.Count > 0)
            {
                sb.Append(";BYYEARDAY=").Append(JoinInts(this.ByYearDays));
            }

            if (this.ByHours.Count > 0)
            {
                sb.Append(";BYHOUR=").Append(JoinInts(this.ByHours));
            }

            if (this.ByMinutes.Count > 0)
            {
                sb.Append(";BYMINUTE=").Append(JoinInts(this.ByMinutes));
            }

            if (this.BySeconds.Count > 0)
            {
                sb.Append(";BYSECOND=").Append(JoinInts(this.BySeconds));
            }

            if (this.BySetPositions.Count > 0)
            {
                sb.Append(";BYSETPOS=").Append(JoinInts(this.BySetPositions));
            }

            if (this.WeekStart != DayOfWeek.Monday)
            {
                sb.Append(";WKST=").Append(WeekDay.FormatDayName(this.WeekStart));
            }

            return sb.ToString();
        }

        private static RecurrenceFrequency ParseFrequency(string value)
        {
            switch (value.ToUpperInvariant())
            {
                case "SECONDLY":
                    return RecurrenceFrequency.Secondly;
                case "MINUTELY":
                    return RecurrenceFrequency.Minutely;
                case "HOURLY":
                    return RecurrenceFrequency.Hourly;
                case "DAILY":
                    return RecurrenceFrequency.Daily;
                case "WEEKLY":
                    return RecurrenceFrequency.Weekly;
                case "MONTHLY":
                    return RecurrenceFrequency.Monthly;
                case "YEARLY":
                    return RecurrenceFrequency.Yearly;
                default:
                    throw new FormatException("Unknown FREQ: " + value);
            }
        }

        private static string FormatFrequency(RecurrenceFrequency freq)
        {
            switch (freq)
            {
                case RecurrenceFrequency.Secondly:
                    return "SECONDLY";
                case RecurrenceFrequency.Minutely:
                    return "MINUTELY";
                case RecurrenceFrequency.Hourly:
                    return "HOURLY";
                case RecurrenceFrequency.Daily:
                    return "DAILY";
                case RecurrenceFrequency.Weekly:
                    return "WEEKLY";
                case RecurrenceFrequency.Monthly:
                    return "MONTHLY";
                case RecurrenceFrequency.Yearly:
                    return "YEARLY";
                default:
                    return "DAILY";
            }
        }

        private static IReadOnlyList<WeekDay> ParseWeekDays(string value)
        {
            var list = new List<WeekDay>();
            foreach (string part in value.Split(','))
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0)
                {
                    list.Add(WeekDay.Parse(trimmed));
                }
            }

            return list;
        }

        private static IReadOnlyList<int> ParseIntList(string value)
        {
            var list = new List<int>();
            foreach (string part in value.Split(','))
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0 && int.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                {
                    list.Add(n);
                }
            }

            return list;
        }

        private static string JoinInts(IReadOnlyList<int> values)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < values.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                }

                sb.Append(values[i].ToString(CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }
    }
}
