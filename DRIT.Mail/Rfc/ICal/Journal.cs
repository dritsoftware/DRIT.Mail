namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     A journal entry (RFC 5545 §3.6.3), the value of a <c>VJOURNAL</c> component.
    /// </summary>
    public sealed class Journal
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Journal"/> class.
        /// </summary>
        public Journal(
            string? uid,
            ICalDateTime? start,
            ICalDateTime? dateTimeStamp,
            string? summary,
            string? description,
            JournalStatus? status,
            Classification? classification,
            IReadOnlyList<ICalProperty> extendedProperties)
        {
            this.Uid = uid;
            this.Start = start;
            this.DateTimeStamp = dateTimeStamp;
            this.Summary = summary;
            this.Description = description;
            this.Status = status;
            this.Classification = classification;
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
        ///     Gets the last modification timestamp (DTSTAMP), or null.
        /// </summary>
        public ICalDateTime? DateTimeStamp { get; }

        /// <summary>
        ///     Gets the summary (SUMMARY), or null.
        /// </summary>
        public string? Summary { get; }

        /// <summary>
        ///     Gets the description (DESCRIPTION), or null.
        /// </summary>
        public string? Description { get; }

        /// <summary>
        ///     Gets the status (STATUS), or null.
        /// </summary>
        public JournalStatus? Status { get; }

        /// <summary>
        ///     Gets the classification (CLASS), or null.
        /// </summary>
        public Classification? Classification { get; }

        /// <summary>
        ///     Gets the X-* extension properties. May be empty.
        /// </summary>
        public IReadOnlyList<ICalProperty> ExtendedProperties { get; }
    }
}
