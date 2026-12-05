namespace DRIT.Mail.Mapi.API.Calendar
{
    /// <summary>
    /// Provides time zone item adjustment functionality.
    /// </summary>
    public class PidLidTimeZoneItemAdjustment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PidLidTimeZoneItemAdjustment"/> class.
        /// </summary>
        /// <param name="month">Specifies the month value.</param>
        /// <param name="dayOfWeek">The day of week used by the operation.</param>
        /// <param name="day">Specifies the day value.</param>
        /// <param name="hour">Specifies the hour value.</param>
        public PidLidTimeZoneItemAdjustment(byte month, byte dayOfWeek, byte day, byte hour)
        {
            Month = month;
            DayOfWeek = dayOfWeek;
            Day = day;
            Hour = hour;
        }

        /// <summary>
        /// Gets or sets the month value.
        /// </summary>
        public byte Month { get; set; }

        /// <summary>
        /// Gets or sets the day of week value.
        /// </summary>
        public byte DayOfWeek { get; set; }

        /// <summary>
        /// Gets or sets the day value.
        /// </summary>
        public byte Day { get; set; }

        /// <summary>
        /// Gets or sets the hour value.
        /// </summary>
        public byte Hour { get; set; }
    }
}
