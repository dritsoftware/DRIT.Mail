namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Builder for constructing <see cref="CalendarEvent"/> instances.
    /// </summary>
    public sealed class CalendarEventBuilder
    {
        private string? uid;
        private ICalDateTime? start;
        private ICalDateTime? end;
        private ICalDuration? duration;
        private bool allDay;
        private string? summary;
        private string? description;
        private string? location;
        private string? url;
        private ICalDateTime? dateTimeStamp;
        private ICalDateTime? created;
        private ICalDateTime? lastModified;
        private int? sequence;
        private EventStatus? status;
        private Transparency? transparency;
        private int? priority;
        private Classification? classification;
        private readonly List<string> categories = new List<string>();
        private string? comment;
        private string? contact;
        private readonly List<string> resources = new List<string>();
        private ICalGeo? geo;
        private Organizer? organizer;
        private readonly List<Attendee> attendees = new List<Attendee>();
        private RecurrenceRule? recurrenceRule;
        private readonly List<ICalDateTime> recurrenceDates = new List<ICalDateTime>();
        private readonly List<ICalDateTime> exceptionDates = new List<ICalDateTime>();
        private ICalDateTime? recurrenceId;
        private readonly List<Alarm> alarms = new List<Alarm>();
        private readonly List<ICalProperty> extendedProperties = new List<ICalProperty>();

        /// <summary>
        ///     Sets the unique identifier (UID).
        /// </summary>
        /// <param name="uid">The uid identifier.</param>
        public CalendarEventBuilder Uid(string uid)
        {
            this.uid = uid;
            return this;
        }

        /// <summary>
        ///     Sets the start date-time (DTSTART).
        /// </summary>
        /// <param name="start">Specifies the start value.</param>
        public CalendarEventBuilder Start(ICalDateTime start)
        {
            this.start = start;
            this.allDay = start.IsDateOnly;
            return this;
        }

        /// <summary>
        ///     Sets the end date-time (DTEND).
        /// </summary>
        /// <param name="end">Specifies the end value.</param>
        public CalendarEventBuilder End(ICalDateTime end)
        {
            this.end = end;
            return this;
        }

        /// <summary>
        ///     Sets the duration (DURATION).
        /// </summary>
        /// <param name="duration">Specifies the duration value.</param>
        public CalendarEventBuilder Duration(ICalDuration? duration)
        {
            this.duration = duration;
            return this;
        }

        /// <summary>
        ///     Sets whether this is an all-day event.
        /// </summary>
        /// <param name="allDay">The all day used by the operation.</param>
        public CalendarEventBuilder AllDay(bool allDay)
        {
            this.allDay = allDay;
            return this;
        }

        /// <summary>
        ///     Sets the summary (SUMMARY).
        /// </summary>
        /// <param name="summary">Specifies the summary value.</param>
        public CalendarEventBuilder Summary(string summary)
        {
            this.summary = summary;
            return this;
        }

        /// <summary>
        ///     Sets the description (DESCRIPTION).
        /// </summary>
        /// <param name="description">Specifies the description value.</param>
        public CalendarEventBuilder Description(string description)
        {
            this.description = description;
            return this;
        }

        /// <summary>
        ///     Sets the location (LOCATION).
        /// </summary>
        /// <param name="location">Specifies the location value.</param>
        public CalendarEventBuilder Location(string location)
        {
            this.location = location;
            return this;
        }

        /// <summary>
        ///     Sets the URL.
        /// </summary>
        /// <param name="url">Specifies the url value.</param>
        public CalendarEventBuilder Url(string url)
        {
            this.url = url;
            return this;
        }

        /// <summary>
        ///     Sets the last modification timestamp (DTSTAMP).
        /// </summary>
        /// <param name="dateTimeStamp">The date time stamp used by the operation.</param>
        public CalendarEventBuilder DateTimeStamp(ICalDateTime dateTimeStamp)
        {
            this.dateTimeStamp = dateTimeStamp;
            return this;
        }

        /// <summary>
        ///     Sets the creation timestamp (CREATED).
        /// </summary>
        /// <param name="created">Specifies the created value.</param>
        public CalendarEventBuilder Created(ICalDateTime created)
        {
            this.created = created;
            return this;
        }

        /// <summary>
        ///     Sets the last modification timestamp (LAST-MODIFIED).
        /// </summary>
        /// <param name="lastModified">The last modified used by the operation.</param>
        public CalendarEventBuilder LastModified(ICalDateTime lastModified)
        {
            this.lastModified = lastModified;
            return this;
        }

        /// <summary>
        ///     Sets the revision sequence number (SEQUENCE).
        /// </summary>
        /// <param name="sequence">Specifies the sequence value.</param>
        public CalendarEventBuilder Sequence(int sequence)
        {
            this.sequence = sequence;
            return this;
        }

        /// <summary>
        ///     Sets the status (STATUS).
        /// </summary>
        /// <param name="status">Specifies the status value.</param>
        public CalendarEventBuilder Status(EventStatus status)
        {
            this.status = status;
            return this;
        }

        /// <summary>
        ///     Sets the time transparency (TRANSP).
        /// </summary>
        /// <param name="transparency">Specifies the transparency value.</param>
        public CalendarEventBuilder Transparency(Transparency transparency)
        {
            this.transparency = transparency;
            return this;
        }

        /// <summary>
        ///     Sets the priority (PRIORITY, 0-9).
        /// </summary>
        /// <param name="priority">Specifies the priority value.</param>
        public CalendarEventBuilder Priority(int priority)
        {
            this.priority = priority;
            return this;
        }

        /// <summary>
        ///     Sets the classification (CLASS).
        /// </summary>
        /// <param name="classification">Specifies the classification value.</param>
        public CalendarEventBuilder Classification(Classification classification)
        {
            this.classification = classification;
            return this;
        }

        /// <summary>
        ///     Adds categories (CATEGORIES).
        /// </summary>
        /// <param name="categories">Specifies the categories value.</param>
        public CalendarEventBuilder Categories(params string[] categories)
        {
            this.categories.AddRange(categories);
            return this;
        }

        /// <summary>
        ///     Sets the comment (COMMENT).
        /// </summary>
        /// <param name="comment">Specifies the comment value.</param>
        public CalendarEventBuilder Comment(string comment)
        {
            this.comment = comment;
            return this;
        }

        /// <summary>
        ///     Sets the contact (CONTACT).
        /// </summary>
        /// <param name="contact">Specifies the contact value.</param>
        public CalendarEventBuilder Contact(string contact)
        {
            this.contact = contact;
            return this;
        }

        /// <summary>
        ///     Adds resources (RESOURCES).
        /// </summary>
        /// <param name="resources">Specifies the resources value.</param>
        public CalendarEventBuilder Resources(params string[] resources)
        {
            this.resources.AddRange(resources);
            return this;
        }

        /// <summary>
        ///     Sets the geographic position (GEO).
        /// </summary>
        /// <param name="latitude">Specifies the latitude value.</param>
        /// <param name="longitude">Specifies the longitude value.</param>
        public CalendarEventBuilder Geo(double latitude, double longitude)
        {
            this.geo = new ICalGeo(latitude, longitude);
            return this;
        }

        /// <summary>
        ///     Sets the organizer (ORGANIZER).
        /// </summary>
        /// <param name="email">Specifies the email value.</param>
        /// <param name="name">Specifies the name value.</param>
        public CalendarEventBuilder Organizer(string email, string? name = null)
        {
            this.organizer = new Organizer(email, name);
            return this;
        }

        /// <summary>
        ///     Sets the organizer (ORGANIZER).
        /// </summary>
        /// <param name="organizer">Specifies the organizer value.</param>
        public CalendarEventBuilder Organizer(Organizer? organizer)
        {
            this.organizer = organizer;
            return this;
        }

        /// <summary>
        ///     Adds an attendee (ATTENDEE).
        /// </summary>
        /// <param name="email">Specifies the email value.</param>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="role">Specifies the role value.</param>
        /// <param name="status">Specifies the status value.</param>
        public CalendarEventBuilder Attendee(string email, string? name = null, ParticipationRole? role = null, ParticipationStatus? status = null)
        {
            this.attendees.Add(new Attendee(email, name, null, role, status));
            return this;
        }

        /// <summary>
        ///     Adds an attendee (ATTENDEE).
        /// </summary>
        /// <param name="attendee">Specifies the attendee value.</param>
        public CalendarEventBuilder Attendee(Attendee attendee)
        {
            if (attendee != null)
            {
                this.attendees.Add(attendee);
            }

            return this;
        }

        /// <summary>
        ///     Sets the recurrence rule (RRULE).
        /// </summary>
        /// <param name="rule">Specifies the rule value.</param>
        public CalendarEventBuilder RecurrenceRule(RecurrenceRule? rule)
        {
            this.recurrenceRule = rule;
            return this;
        }

        /// <summary>
        ///     Adds a recurrence date (RDATE).
        /// </summary>
        /// <param name="date">Specifies the date value.</param>
        public CalendarEventBuilder RecurrenceDate(ICalDateTime date)
        {
            this.recurrenceDates.Add(date);
            return this;
        }

        /// <summary>
        ///     Adds an exception date (EXDATE).
        /// </summary>
        /// <param name="date">Specifies the date value.</param>
        public CalendarEventBuilder ExceptionDate(ICalDateTime date)
        {
            this.exceptionDates.Add(date);
            return this;
        }

        /// <summary>
        ///     Sets the recurrence identifier (RECURRENCE-ID).
        /// </summary>
        /// <param name="recurrenceId">The recurrence id identifier.</param>
        public CalendarEventBuilder RecurrenceId(ICalDateTime? recurrenceId)
        {
            this.recurrenceId = recurrenceId;
            return this;
        }

        /// <summary>
        ///     Adds an alarm (VALARM) configured by the specified callback.
        /// </summary>
        /// <param name="configure">Specifies the configure value.</param>
        public CalendarEventBuilder Alarm(Action<AlarmBuilder> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var builder = new AlarmBuilder();
            configure(builder);
            this.alarms.Add(builder.Build());
            return this;
        }

        /// <summary>
        ///     Adds an X-* extension property.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public CalendarEventBuilder ExtendedProperty(string name, string value)
        {
            this.extendedProperties.Add(new ICalProperty(name, value));
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="CalendarEvent"/>.
        /// </summary>
        public CalendarEvent Build()
        {
            return new CalendarEvent(
                this.uid,
                this.start,
                this.end,
                this.duration,
                this.allDay,
                this.summary,
                this.description,
                this.location,
                this.url,
                this.dateTimeStamp,
                this.created,
                this.lastModified,
                this.sequence,
                this.status,
                this.transparency,
                this.priority,
                this.classification,
                this.categories,
                this.comment,
                this.contact,
                this.resources,
                this.geo,
                this.organizer,
                this.attendees,
                this.recurrenceRule,
                this.recurrenceDates,
                this.exceptionDates,
                this.recurrenceId,
                this.alarms,
                this.extendedProperties);
        }
    }
}
