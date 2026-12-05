namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     A free/busy entry (RFC 5545 §3.6.4), the value of a <c>VFREEBUSY</c> component.
    /// </summary>
    public sealed class FreeBusy
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="FreeBusy"/> class.
        /// </summary>
        public FreeBusy(
            string? uid,
            ICalDateTime? start,
            ICalDateTime? end,
            ICalDuration? duration,
            ICalDateTime? dateTimeStamp,
            Organizer? organizer,
            string? url,
            string? contact,
            IReadOnlyList<ICalProperty> extendedProperties)
        {
            this.Uid = uid;
            this.Start = start;
            this.End = end;
            this.Duration = duration;
            this.DateTimeStamp = dateTimeStamp;
            this.Organizer = organizer;
            this.Url = url;
            this.Contact = contact;
            this.ExtendedProperties = extendedProperties;
        }

        /// <summary>
        ///     Gets the unique identifier (UID), or null.
        /// </summary>
        public string? Uid { get; }

        /// <summary>
        ///     Gets the start date-time (DTSTART), or null.
        /// </summary>
        public ICalDateTime? Start { get; }

        /// <summary>
        ///     Gets the end date-time (DTEND), or null.
        /// </summary>
        public ICalDateTime? End { get; }

        /// <summary>
        ///     Gets the duration (DURATION), or null.
        /// </summary>
        public ICalDuration? Duration { get; }

        /// <summary>
        ///     Gets the last modification timestamp (DTSTAMP), or null.
        /// </summary>
        public ICalDateTime? DateTimeStamp { get; }

        /// <summary>
        ///     Gets the organizer (ORGANIZER), or null.
        /// </summary>
        public Organizer? Organizer { get; }

        /// <summary>
        ///     Gets the URL, or null.
        /// </summary>
        public string? Url { get; }

        /// <summary>
        ///     Gets the contact (CONTACT), or null.
        /// </summary>
        public string? Contact { get; }

        /// <summary>
        ///     Gets the X-* extension properties. May be empty.
        /// </summary>
        public IReadOnlyList<ICalProperty> ExtendedProperties { get; }
    }
}
