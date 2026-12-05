using System;
using System.Runtime.InteropServices.ComTypes;

namespace DRIT.Mail.Pst.Shared.Date
{
    /// <summary>
    /// Provides date time convert functionality.
    /// </summary>
    internal class DateTimeConvert
    {
        /// <summary>
        /// Processes the from filetime data.
        /// </summary>
        /// <param name="filetime">Specifies the filetime value.</param>
        public static DateTime FromFILETIME(FILETIME filetime)
        {
            long hFT2 = (((long)filetime.dwHighDateTime) << 32) + filetime.dwLowDateTime;
            return DateTime.FromFileTime(hFT2);
        }
    }
}
