namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     A to-do item (RFC 5545 §3.6.2), the value of a <c>VTODO</c> component.
    /// </summary>
    public sealed class Todo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Todo"/> class.
        /// </summary>
        public Todo(
            string? uid,
            ICalDateTime? start,
            ICalDateTime? due,
            ICalDuration? duration,
            string? summary,
            string? description,
            ICalDateTime? completed,
            int? percentComplete,
            TodoStatus? status,
            int? priority,
            Classification? classification,
            Organizer? organizer,
            IReadOnlyList<Attendee> attendees,
            RecurrenceRule? recurrenceRule,
            IReadOnlyList<Alarm> alarms,
            IReadOnlyList<ICalProperty> extendedProperties)
        {
            this.Uid = uid;
            this.Start = start;
            this.Due = due;
            this.Duration = duration;
            this.Summary = summary;
            this.Description = description;
            this.Completed = completed;
            this.PercentComplete = percentComplete;
            this.Status = status;
            this.Priority = priority;
            this.Classification = classification;
            this.Organizer = organizer;
            this.Attendees = attendees;
            this.RecurrenceRule = recurrenceRule;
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
        ///     Gets the due date-time (DUE), or null.
        /// </summary>
        public ICalDateTime? Due { get; }

        /// <summary>
        ///     Gets the duration (DURATION), or null.
        /// </summary>
        public ICalDuration? Duration { get; }

        /// <summary>
        ///     Gets the summary (SUMMARY), or null.
        /// </summary>
        public string? Summary { get; }

        /// <summary>
        ///     Gets the description (DESCRIPTION), or null.
        /// </summary>
        public string? Description { get; }

        /// <summary>
        ///     Gets the completion date-time (COMPLETED), or null.
        /// </summary>
        public ICalDateTime? Completed { get; }

        /// <summary>
        ///     Gets the percent complete (PERCENT-COMPLETE, 0-100), or null.
        /// </summary>
        public int? PercentComplete { get; }

        /// <summary>
        ///     Gets the status (STATUS), or null.
        /// </summary>
        public TodoStatus? Status { get; }

        /// <summary>
        ///     Gets the priority (PRIORITY, 0-9), or null.
        /// </summary>
        public int? Priority { get; }

        /// <summary>
        ///     Gets the classification (CLASS), or null.
        /// </summary>
        public Classification? Classification { get; }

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
        ///     Gets the alarms (VALARM). May be empty.
        /// </summary>
        public IReadOnlyList<Alarm> Alarms { get; }

        /// <summary>
        ///     Gets the X-* extension properties. May be empty.
        /// </summary>
        public IReadOnlyList<ICalProperty> ExtendedProperties { get; }
    }
}
