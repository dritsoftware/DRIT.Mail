using System;
using System.Runtime.InteropServices.ComTypes;

namespace DRIT.Mail.Pst.Shared.Date
{
    /// <summary>
    /// Represents the DateTimeConvert class.
    /// </summary>
    internal class DateTimeConvert
    {
        /// <summary>
        /// The FromFILETIME method.
        /// </summary>
        public static DateTime FromFILETIME(FILETIME filetime)
        {
            long hFT2 = (((long)filetime.dwHighDateTime) << 32) + filetime.dwLowDateTime;
            return DateTime.FromFileTime(hFT2);
        }
    }
}
