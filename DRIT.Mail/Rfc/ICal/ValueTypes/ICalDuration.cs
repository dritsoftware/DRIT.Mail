namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     An iCalendar duration value (RFC 5545 §3.3.6, ISO 8601 duration). For example,
    ///     <c>P1DT2H30M</c> represents 1 day, 2 hours, and 30 minutes.
    /// </summary>
    public sealed class ICalDuration
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalDuration"/> class.
        /// </summary>
        /// <param name="value">The duration as a <see cref="TimeSpan"/>.</param>
        public ICalDuration(TimeSpan value)
        {
            this.Value = value;
            this.IsNegative = value < TimeSpan.Zero;
        }

        /// <summary>
        ///     Gets the duration as a <see cref="TimeSpan"/>.
        /// </summary>
        public TimeSpan Value { get; }

        /// <summary>
        ///     Gets a value indicating whether the duration is negative.
        /// </summary>
        public bool IsNegative { get; }

        /// <summary>
        ///     Parses an iCalendar duration string (RFC 5545 §3.3.6). Supports formats such as
        ///     <c>P1D</c>, <c>P1W</c>, <c>PT1H30M</c>, <c>P1DT2H30M</c>, <c>-P1D</c>.
        /// </summary>
        /// <param name="text">Specifies the text value.</param>
        public static ICalDuration Parse(string text)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            string v = text.Trim();
            bool negative = false;
            if (v.Length > 0 && (v[0] == '+' || v[0] == '-'))
            {
                negative = v[0] == '-';
                v = v.Substring(1);
            }

            if (v.Length == 0 || v[0] != 'P')
            {
                throw new FormatException("Invalid duration: " + text);
            }

            int pos = 1;
            int weeks = 0, days = 0, hours = 0, minutes = 0, seconds = 0;

            bool inTime = false;
            while (pos < v.Length)
            {
                char c = v[pos];
                if (c == 'T')
                {
                    inTime = true;
                    pos++;
                    continue;
                }

                int numStart = pos;
                while (pos < v.Length && (char.IsDigit(v[pos]) || v[pos] == '.'))
                {
                    pos++;
                }

                if (pos == numStart || pos >= v.Length)
                {
                    throw new FormatException("Invalid duration: " + text);
                }

                double num = double.Parse(v.Substring(numStart, pos - numStart), CultureInfo.InvariantCulture);
                char unit = v[pos];
                pos++;

                switch (unit)
                {
                    case 'W':
                        weeks = (int)num;
                        break;
                    case 'D':
                        days = (int)num;
                        break;
                    case 'H':
                        hours = (int)num;
                        break;
                    case 'M':
                        minutes = (int)num;
                        break;
                    case 'S':
                        seconds = (int)num;
                        break;
                    default:
                        throw new FormatException("Invalid duration unit '" + unit + "' in: " + text);
                }
            }

            TimeSpan ts = new TimeSpan(weeks * 7 + days, hours, minutes, seconds);
            if (negative)
            {
                ts = ts.Negate();
            }

            return new ICalDuration(ts);
        }

        /// <summary>
        ///     Formats this duration for iCalendar serialization (e.g. <c>P1DT2H30M</c>).
        /// </summary>
        public override string ToString()
        {
            TimeSpan ts = this.Value;
            if (ts == TimeSpan.Zero)
            {
                return "PT0S";
            }

            var sb = new StringBuilder();
            if (ts < TimeSpan.Zero)
            {
                sb.Append('-');
                ts = ts.Negate();
            }

            sb.Append('P');
            if (ts.Days > 0)
            {
                sb.Append(ts.Days).Append('D');
            }

            if (ts.Hours > 0 || ts.Minutes > 0 || ts.Seconds > 0)
            {
                sb.Append('T');
                if (ts.Hours > 0)
                {
                    sb.Append(ts.Hours).Append('H');
                }

                if (ts.Minutes > 0)
                {
                    sb.Append(ts.Minutes).Append('M');
                }

                if (ts.Seconds > 0)
                {
                    sb.Append(ts.Seconds).Append('S');
                }
            }

            if (sb.Length == 1)
            {
                return "PT0S";
            }

            return sb.ToString();
        }
    }
}
