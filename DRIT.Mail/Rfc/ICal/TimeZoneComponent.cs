namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     A timezone sub-component (RFC 5545 §3.6.5), either <c>STANDARD</c> or
    ///     <c>DAYLIGHT</c>, defining the offset and recurrence rules for a period.
    /// </summary>
    public sealed class TimeZoneComponent
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="TimeZoneComponent"/> class.
        /// </summary>
        /// <param name="type">The component type (<c>STANDARD</c> or <c>DAYLIGHT</c>).</param>
        /// <param name="start">The start date-time of this sub-component.</param>
        /// <param name="offsetFrom">The offset that is in use before this sub-component.</param>
        /// <param name="offsetTo">The offset that is in use during this sub-component.</param>
        /// <param name="recurrenceRule">The recurrence rule for this sub-component, or null.</param>
        /// <param name="timeZoneName">The timezone name (TZNAME), or null.</param>
        public TimeZoneComponent(
            string type,
            ICalDateTime start,
            UtcOffset offsetFrom,
            UtcOffset offsetTo,
            RecurrenceRule? recurrenceRule,
            string? timeZoneName)
        {
            this.Type = type;
            this.Start = start;
            this.OffsetFrom = offsetFrom;
            this.OffsetTo = offsetTo;
            this.RecurrenceRule = recurrenceRule;
            this.TimeZoneName = timeZoneName;
        }

        /// <summary>
        ///     Gets the component type (<c>STANDARD</c> or <c>DAYLIGHT</c>).
        /// </summary>
        public string Type { get; }

        /// <summary>
        ///     Gets the start date-time of this sub-component.
        /// </summary>
        public ICalDateTime Start { get; }

        /// <summary>
        ///     Gets the offset that is in use before this sub-component (TZOFFSETFROM).
        /// </summary>
        public UtcOffset OffsetFrom { get; }

        /// <summary>
        ///     Gets the offset that is in use during this sub-component (TZOFFSETTO).
        /// </summary>
        public UtcOffset OffsetTo { get; }

        /// <summary>
        ///     Gets the recurrence rule for this sub-component (RRULE), or null.
        /// </summary>
        public RecurrenceRule? RecurrenceRule { get; }

        /// <summary>
        ///     Gets the timezone name (TZNAME), or null if not specified.
        /// </summary>
        public string? TimeZoneName { get; }
    }
}