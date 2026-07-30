namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     A timezone definition (RFC 5545 §3.6.5), the value of a <c>VTIMEZONE</c>
    ///     component. Contains <c>STANDARD</c> and <c>DAYLIGHT</c> sub-components.
    /// </summary>
    public sealed class VTimeZone
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VTimeZone"/> class.
        /// </summary>
        /// <param name="timeZoneId">The timezone identifier (TZID).</param>
        /// <param name="components">The STANDARD and DAYLIGHT sub-components.</param>
        public VTimeZone(string timeZoneId, IReadOnlyList<TimeZoneComponent> components)
        {
            this.TimeZoneId = timeZoneId;
            this.Components = components;
        }

        /// <summary>
        ///     Gets the timezone identifier (TZID).
        /// </summary>
        public string TimeZoneId { get; }

        /// <summary>
        ///     Gets the STANDARD and DAYLIGHT sub-components.
        /// </summary>
        public IReadOnlyList<TimeZoneComponent> Components { get; }
    }
}