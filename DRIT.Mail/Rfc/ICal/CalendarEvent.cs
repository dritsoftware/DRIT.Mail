namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     A calendar event (RFC 5545 §3.6.1), the value of a <c>VEVENT</c> component.
    /// </summary>
    public sealed class CalendarEvent
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CalendarEvent"/> class.
        /// </summary>
        public CalendarEvent(
            string? uid,
            ICalDateTime? start,
            ICalDateTime? end,
            ICalDuration? duration,
            bool allDay,
            string? summary,
            string? description,
            string? location,
            string? url,
            ICalDateTime? dateTimeStamp,
            ICalDateTime? created,
            ICalDateTime? lastModified,
            int? sequence,
            EventStatus? status,
            Transparency? transparency,
            int? priority,
            Classification? classification,
            IReadOnlyList<string> categories,
            string? comment,
            string? contact,
            IReadOnlyList<string> resources,
            ICalGeo? geo,
            Organizer? organizer,
            IReadOnlyList<Attendee> attendees,
            RecurrenceRule? recurrenceRule,
            IReadOnlyList<ICalDateTime> recurrenceDates,
            IReadOnlyList<ICalDateTime> exceptionDates,
            ICalDateTime? recurrenceId,
            IReadOnlyList<Alarm> alarms,
            IReadOnlyList<ICalProperty> extendedProperties)
        {
            this.Uid = uid;
            this.Start = start;
            this.End = end;
            this.Duration = duration;
            this.AllDay = allDay;
            this.Summary = summary;
            this.Description = description;
            this.Location = location;
            this.Url = url;
            this.DateTimeStamp = dateTimeStamp;
            this.Created = created;
            this.LastModified = lastModified;
            this.Sequence = sequence;
            this.Status = status;
            this.Transparency = transparency;
            this.Priority = priority;
            this.Classification = classification;
            this.Categories = categories;
            this.Comment = comment;
            this.Contact = contact;
            this.Resources = resources;
            this.Geo = geo;
            this.Organizer = organizer;
            this.Attendees = attendees;
            this.RecurrenceRule = recurrenceRule;
            this.RecurrenceDates = recurrenceDates;
            this.ExceptionDates = exceptionDates;
            this.RecurrenceId = recurrenceId;
            this.Alarms = alarms;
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
        ///     Gets a value indicating whether this is an all-day event (DTSTART has
        ///     VALUE=DATE).
        /// </summary>
        public bool AllDay { get; }

        /// <summary>
        ///     Gets the summary (SUMMARY), or null.
        /// </summary>
        public string? Summary { get; }

        /// <summary>
        ///     Gets the description (DESCRIPTION), or null.
        /// </summary>
        public string? Description { get; }

        /// <summary>
        ///     Gets the location (LOCATION), or null.
        /// </summary>
        public string? Location { get; }

        /// <summary>
        ///     Gets the URL, or null.
        /// </summary>
        public string? Url { get; }

        /// <summary>
        ///     Gets the last modification timestamp (DTSTAMP), or null.
        /// </summary>
        public ICalDateTime? DateTimeStamp { get; }

        /// <summary>
        ///     Gets the creation timestamp (CREATED), or null.
        /// </summary>
        public ICalDateTime? Created { get; }

        /// <summary>
        ///     Gets the last modification timestamp (LAST-MODIFIED), or null.
        /// </summary>
        public ICalDateTime? LastModified { get; }

        /// <summary>
        ///     Gets the revision sequence number (SEQUENCE), or null.
        /// </summary>
        public int? Sequence { get; }

        /// <summary>
        ///     Gets the status (STATUS), or null.
        /// </summary>
        public EventStatus? Status { get; }

        /// <summary>
        ///     Gets the time transparency (TRANSP), or null.
        /// </summary>
        public Transparency? Transparency { get; }

        /// <summary>
        ///     Gets the priority (PRIORITY, 0-9), or null.
        /// </summary>
        public int? Priority { get; }

        /// <summary>
        ///     Gets the classification (CLASS), or null.
        /// </summary>
        public Classification? Classification { get; }

        /// <summary>
        ///     Gets the categories (CATEGORIES). May be empty.
        /// </summary>
        public IReadOnlyList<string> Categories { get; }

        /// <summary>
        ///     Gets the comment (COMMENT), or null.
        /// </summary>
        public string? Comment { get; }

        /// <summary>
        ///     Gets the contact (CONTACT), or null.
        /// </summary>
        public string? Contact { get; }

        /// <summary>
        ///     Gets the resources (RESOURCES). May be empty.
        /// </summary>
        public IReadOnlyList<string> Resources { get; }

        /// <summary>
        ///     Gets the geographic position (GEO), or null.
        /// </summary>
        public ICalGeo? Geo { get; }

        /// <summary>
        ///     Gets the organizer (ORGANIZER), or null.
        /// </summary>
        public Organizer? Organizer { get; }

        /// <summary>
        ///     Gets the attendees (ATTENDEE). May be empty.
        /// </summary>
        public IReadOnlyList<Attendee> Attendees { get; }

        /// <summary>
        ///     Gets the recurrence rule (RRULE), or null.
        /// </summary>
        public RecurrenceRule? RecurrenceRule { get; }

        /// <summary>
        ///     Gets the recurrence dates (RDATE). May be empty.
        /// </summary>
        public IReadOnlyList<ICalDateTime> RecurrenceDates { get; }

        /// <summary>
        ///     Gets the exception dates (EXDATE). May be empty.
        /// </summary>
        public IReadOnlyList<ICalDateTime> ExceptionDates { get; }

        /// <summary>
        ///     Gets the recurrence identifier (RECURRENCE-ID), or null.
        /// </summary>
        public ICalDateTime? RecurrenceId { get; }

        /// <summary>
        ///     Gets the alarms (VALARM). May be empty.
        /// </summary>
        public IReadOnlyList<Alarm> Alarms { get; }

        /// <summary>
        ///     Gets the X-* extension properties. May be empty.
        /// </summary>
        public IReadOnlyList<ICalProperty> ExtendedProperties { get; }

        /// <summary>
        ///     Gets all occurrence date-times of this event, evaluated from the
        ///     <see cref="RecurrenceRule"/>, <see cref="RecurrenceDates"/> (RDATE), and
        ///     <see cref="ExceptionDates"/> (EXDATE). The first occurrence is always
        ///     <see cref="Start"/>. If this event has no recurrence rule and no recurrence
        ///     dates, a single-element list containing <see cref="Start"/> is returned (or an
        ///     empty list if <see cref="Start"/> is null).
        /// </summary>
        /// <param name="rangeStart">
        ///     The inclusive lower bound of the range, or null for no lower bound. Occurrences
        ///     before this bound are still counted toward <c>COUNT</c> but are not returned.
        /// </param>
        /// <param name="rangeEnd">
        ///     The inclusive upper bound of the range, or null for no upper bound.
        /// </param>
        /// <param name="maxOccurrences">
        ///     The maximum number of occurrences to generate. Defaults to
        ///     <see cref="RecurrenceEvaluator.DefaultMaxOccurrences"/>.
        /// </param>
        /// <returns>
        ///     An ordered list of occurrence date-times within the specified range.
        /// </returns>
        public IReadOnlyList<ICalDateTime> GetOccurrences(
            ICalDateTime? rangeStart = null,
            ICalDateTime? rangeEnd = null,
            int maxOccurrences = RecurrenceEvaluator.DefaultMaxOccurrences)
        {
            if (this.Start == null)
            {
                return System.Array.Empty<ICalDateTime>();
            }

            var result = new System.Collections.Generic.List<ICalDateTime>();

            if (this.RecurrenceRule != null)
            {
                result.AddRange(RecurrenceEvaluator.Evaluate(this.RecurrenceRule, this.Start, rangeStart, rangeEnd, maxOccurrences));
            }
            else
            {
                result.Add(this.Start);
            }

            // Add RDATE occurrences (additional dates not generated by the rule).
            foreach (var rdate in this.RecurrenceDates)
            {
                if (!result.Contains(rdate) && IsInRange(rdate, rangeStart, rangeEnd))
                {
                    result.Add(rdate);
                }
            }

            // Remove EXDATE occurrences (exception dates).
            if (this.ExceptionDates.Count > 0)
            {
                var exceptionSet = new System.Collections.Generic.HashSet<string>();
                foreach (var exdate in this.ExceptionDates)
                {
                    exceptionSet.Add(exdate.ToString());
                }

                result.RemoveAll(d => exceptionSet.Contains(d.ToString()));
            }

            result.Sort((a, b) => a.Value.CompareTo(b.Value));
            return result;
        }

        private static bool IsInRange(ICalDateTime date, ICalDateTime? rangeStart, ICalDateTime? rangeEnd)
        {
            if (rangeStart != null && date.Value < rangeStart.Value)
            {
                return false;
            }

            if (rangeEnd != null && date.Value > rangeEnd.Value)
            {
                return false;
            }

            return true;
        }
    }
}
