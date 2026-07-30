namespace DRIT.Mail.Mapi.API.Calendar
{
    /// <summary>
    /// Represents the PidLidTimeZoneItemAdjustment class.
    /// </summary>
    public class PidLidTimeZoneItemAdjustment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PidLidTimeZoneItemAdjustment"/> class.
        /// </summary>
        public PidLidTimeZoneItemAdjustment(byte month, byte dayOfWeek, byte day, byte hour)
        {
            Month = month;
            DayOfWeek = dayOfWeek;
            Day = day;
            Hour = hour;
        }

        /// <summary>
        /// Gets or sets the Month.
        /// </summary>
        public byte Month { get; set; }

        /// <summary>
        /// Gets or sets the DayOfWeek.
        /// </summary>
        public byte DayOfWeek { get; set; }

        /// <summary>
        /// Gets or sets the Day.
        /// </summary>
        public byte Day { get; set; }

        /// <summary>
        /// Gets or sets the Hour.
        /// </summary>
        public byte Hour { get; set; }
    }
}
