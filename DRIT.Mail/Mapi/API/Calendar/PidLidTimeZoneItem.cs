namespace DRIT.Mail.Mapi.API.Calendar
{
    /// <summary>
    /// Provides time zone item functionality.
    /// </summary>
    public class PidLidTimeZoneItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PidLidTimeZoneItem"/> class.
        /// </summary>
        /// <param name="standardOffsetMinutes">The standard offset minutes used by the operation.</param>
        public PidLidTimeZoneItem(int standardOffsetMinutes)
        {
            StandardOffsetMinutes = standardOffsetMinutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PidLidTimeZoneItem"/> class.
        /// </summary>
        /// <param name="standardOffsetMinutes">The standard offset minutes used by the operation.</param>
        /// <param name="standardDate">The standard date used by the operation.</param>
        /// <param name="daylightDate">The daylight date used by the operation.</param>
        public PidLidTimeZoneItem(int standardOffsetMinutes, PidLidTimeZoneItemAdjustment standardDate, PidLidTimeZoneItemAdjustment daylightDate)
        {
            StandardOffsetMinutes = standardOffsetMinutes;
            StandardDate = standardDate;
            DaylightDate = daylightDate;
        }

        /// <summary>
        /// Gets or sets the standard offset minutes value.
        /// </summary>
        public int StandardOffsetMinutes { get; set; }

        /// <summary>
        /// Gets or sets the standard date value.
        /// </summary>
        public PidLidTimeZoneItemAdjustment StandardDate { get; set; }

        /// <summary>
        /// Gets or sets the daylight date value.
        /// </summary>
        public PidLidTimeZoneItemAdjustment DaylightDate { get; set; }
    }
}
