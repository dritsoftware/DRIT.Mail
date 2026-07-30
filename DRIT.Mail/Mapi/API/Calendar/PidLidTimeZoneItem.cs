namespace DRIT.Mail.Mapi.API.Calendar
{
    /// <summary>
    /// Represents the PidLidTimeZoneItem class.
    /// </summary>
    public class PidLidTimeZoneItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PidLidTimeZoneItem"/> class.
        /// </summary>
        public PidLidTimeZoneItem(int standardOffsetMinutes)
        {
            StandardOffsetMinutes = standardOffsetMinutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PidLidTimeZoneItem"/> class.
        /// </summary>
        public PidLidTimeZoneItem(int standardOffsetMinutes, PidLidTimeZoneItemAdjustment standardDate, PidLidTimeZoneItemAdjustment daylightDate)
        {
            StandardOffsetMinutes = standardOffsetMinutes;
            StandardDate = standardDate;
            DaylightDate = daylightDate;
        }

        /// <summary>
        /// Gets or sets the StandardOffsetMinutes.
        /// </summary>
        public int StandardOffsetMinutes { get; set; }

        /// <summary>
        /// Gets or sets the StandardDate.
        /// </summary>
        public PidLidTimeZoneItemAdjustment StandardDate { get; set; }

        /// <summary>
        /// Gets or sets the DaylightDate.
        /// </summary>
        public PidLidTimeZoneItemAdjustment DaylightDate { get; set; }
    }
}
