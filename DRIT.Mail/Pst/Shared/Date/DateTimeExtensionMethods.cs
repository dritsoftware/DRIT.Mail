using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Date
{
    /// <summary>
    /// Represents the DateTimeExtensionMethods class.
    /// </summary>
    internal static class DateTimeExtensionMethods
    {
        /// <summary>
        /// The ConvertToDateTimeFromMinutesSince1601 method.
        /// </summary>
        public static DateTime ConvertToDateTimeFromMinutesSince1601(uint numberOfMinutes)
        {
            return new DateTime(1601, 1, 1, 0, 0, 0).AddMinutes(Convert.ToDouble(numberOfMinutes));
        }

        /// <summary>
        /// The ConvertToMinutesSince1601 method.
        /// </summary>
        public static uint ConvertToMinutesSince1601(DateTime dateTime)
        {
            TimeSpan span = dateTime.Subtract(new DateTime(1601, 1, 1, 0, 0, 0));
            return Convert.ToUInt32(span.TotalMinutes);
        }

        /// <summary>
        /// Returns the first day of the week that the specified date 
        /// is in. 
        /// </summary>
        public static DateTime GetFirstDayOfWeek(this DateTime dayInWeek, DayOfWeek firstDay)
        {

            DateTime firstDayInWeek = dayInWeek.Date;
            while (firstDayInWeek.DayOfWeek != firstDay)
                firstDayInWeek = firstDayInWeek.AddDays(-1);

            return firstDayInWeek;
        }
    }
}
