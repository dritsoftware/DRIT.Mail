namespace DRIT.Mail.Rfc.Mime.Writing
{
    using System;
    using System.Globalization;
    using System.Text;

    /// <summary>
    ///     Writes dates in RFC 5322 §3.6.1 format (e.g.
    ///     <c>Fri, 18 Jul 2026 14:30:00 +0200</c>).
    /// </summary>
    public static class DateWriter
    {
        /// <summary>
        ///     Writes an RFC 5322 date-time to the specified <see cref="StringBuilder"/>.
        /// </summary>
        /// <param name="sb">Specifies the sb value.</param>
        /// <param name="date">Specifies the date value.</param>
        public static void Write(StringBuilder sb, DateTimeOffset date)
        {
            if (sb == null)
            {
                throw new ArgumentNullException(nameof(sb));
            }

            string dayOfWeek = date.ToString("ddd", CultureInfo.InvariantCulture);
            string day = date.Day.ToString(CultureInfo.InvariantCulture);
            string month = date.ToString("MMM", CultureInfo.InvariantCulture);
            string year = date.Year.ToString(CultureInfo.InvariantCulture);
            string time = date.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

            int offsetMinutes = (int)date.Offset.TotalMinutes;
            string sign = offsetMinutes >= 0 ? "+" : "-";
            int absOffset = Math.Abs(offsetMinutes);
            string offset = string.Format(
                CultureInfo.InvariantCulture,
                "{0}{1:00}{2:00}",
                sign,
                absOffset / 60,
                absOffset % 60);

            sb.Append(dayOfWeek).Append(", ")
                .Append(day).Append(' ')
                .Append(month).Append(' ')
                .Append(year).Append(' ')
                .Append(time).Append(' ')
                .Append(offset);
        }
    }
}
