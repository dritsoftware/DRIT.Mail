using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DRIT.Mail.Pst.Shared.Date
{
    /// <summary>
    /// Provides date time extension methods functionality.
    /// </summary>
    internal static class DateTimeExtensionMethods
    {
        /// <summary>
        /// Converts the to date time from minutes since1601.
        /// </summary>
        /// <param name="numberOfMinutes">The number of minutes used by the operation.</param>
        public static DateTime ConvertToDateTimeFromMinutesSince1601(uint numberOfMinutes)
        {
            return new DateTime(1601, 1, 1, 0, 0, 0).AddMinutes(Convert.ToDouble(numberOfMinutes));
        }

        /// <summary>
        /// Converts the to minutes since1601.
        /// </summary>
        /// <param name="dateTime">The date time used by the operation.</param>
        public static uint ConvertToMinutesSince1601(DateTime dateTime)
        {
            TimeSpan span = dateTime.Subtract(new DateTime(1601, 1, 1, 0, 0, 0));
            return Convert.ToUInt32(span.TotalMinutes);
        }

        /// <summary>
        /// Returns the first day of the week that the specified date 
        /// is in. 
        /// </summary>
        /// <param name="dayInWeek">The day in week used by the operation.</param>
        /// <param name="firstDay">The first day used by the operation.</param>
        public static DateTime GetFirstDayOfWeek(this DateTime dayInWeek, DayOfWeek firstDay)
        {

            DateTime firstDayInWeek = dayInWeek.Date;
            while (firstDayInWeek.DayOfWeek != firstDay)
                firstDayInWeek = firstDayInWeek.AddDays(-1);

            return firstDayInWeek;
        }
    }
}
