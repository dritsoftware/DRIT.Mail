namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Builder for constructing <see cref="Todo"/> instances.
    /// </summary>
    public sealed class TodoBuilder
    {
        private string? uid;
        private ICalDateTime? start;
        private ICalDateTime? due;
        private ICalDuration? duration;
        private string? summary;
        private string? description;
        private ICalDateTime? completed;
        private int? percentComplete;
        private TodoStatus? status;
        private int? priority;
        private Classification? classification;
        private Organizer? organizer;
        private readonly List<Attendee> attendees = new List<Attendee>();
        private RecurrenceRule? recurrenceRule;
        private readonly List<Alarm> alarms = new List<Alarm>();
        private readonly List<ICalProperty> extendedProperties = new List<ICalProperty>();

        /// <summary>
        ///     Sets the unique identifier (UID).
        /// </summary>
        /// <param name="uid">The uid identifier.</param>
        public TodoBuilder Uid(string uid)
        {
            this.uid = uid;
            return this;
        }

        /// <summary>
        ///     Sets the start date-time (DTSTART).
        /// </summary>
        /// <param name="start">Specifies the start value.</param>
        public TodoBuilder Start(ICalDateTime start)
        {
            this.start = start;
            return this;
        }

        /// <summary>
        ///     Sets the due date-time (DUE).
        /// </summary>
        /// <param name="due">Specifies the due value.</param>
        public TodoBuilder Due(ICalDateTime due)
        {
            this.due = due;
            return this;
        }

        /// <summary>
        ///     Sets the duration (DURATION).
        /// </summary>
        /// <param name="duration">Specifies the duration value.</param>
        public TodoBuilder Duration(ICalDuration? duration)
        {
            this.duration = duration;
            return this;
        }

        /// <summary>
        ///     Sets the summary (SUMMARY).
        /// </summary>
        /// <param name="summary">Specifies the summary value.</param>
        public TodoBuilder Summary(string summary)
        {
            this.summary = summary;
            return this;
        }

        /// <summary>
        ///     Sets the description (DESCRIPTION).
        /// </summary>
        /// <param name="description">Specifies the description value.</param>
        public TodoBuilder Description(string description)
        {
            this.description = description;
            return this;
        }

        /// <summary>
        ///     Sets the completion date-time (COMPLETED).
        /// </summary>
        /// <param name="completed">Specifies the completed value.</param>
        public TodoBuilder Completed(ICalDateTime? completed)
        {
            this.completed = completed;
            return this;
        }

        /// <summary>
        ///     Sets the percent complete (PERCENT-COMPLETE, 0-100).
        /// </summary>
        /// <param name="percent">Specifies the percent value.</param>
        public TodoBuilder PercentComplete(int percent)
        {
            this.percentComplete = percent;
            return this;
        }

        /// <summary>
        ///     Sets the status (STATUS).
        /// </summary>
        /// <param name="status">Specifies the status value.</param>
        public TodoBuilder Status(TodoStatus status)
        {
            this.status = status;
            return this;
        }

        /// <summary>
        ///     Sets the priority (PRIORITY, 0-9).
        /// </summary>
        /// <param name="priority">Specifies the priority value.</param>
        public TodoBuilder Priority(int priority)
        {
            this.priority = priority;
            return this;
        }

        /// <summary>
        ///     Sets the classification (CLASS).
        /// </summary>
        /// <param name="classification">Specifies the classification value.</param>
        public TodoBuilder Classification(Classification classification)
        {
            this.classification = classification;
            return this;
        }

        /// <summary>
        ///     Sets the organizer (ORGANIZER).
        /// </summary>
        /// <param name="email">Specifies the email value.</param>
        /// <param name="name">Specifies the name value.</param>
        public TodoBuilder Organizer(string email, string? name = null)
        {
            this.organizer = new Organizer(email, name);
            return this;
        }

        /// <summary>
        ///     Adds an attendee (ATTENDEE).
        /// </summary>
        /// <param name="email">Specifies the email value.</param>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="role">Specifies the role value.</param>
        /// <param name="status">Specifies the status value.</param>
        public TodoBuilder Attendee(string email, string? name = null, ParticipationRole? role = null, ParticipationStatus? status = null)
        {
            this.attendees.Add(new Attendee(email, name, null, role, status));
            return this;
        }

        /// <summary>
        ///     Sets the recurrence rule (RRULE).
        /// </summary>
        /// <param name="rule">Specifies the rule value.</param>
        public TodoBuilder RecurrenceRule(RecurrenceRule? rule)
        {
            this.recurrenceRule = rule;
            return this;
        }

        /// <summary>
        ///     Adds an alarm (VALARM) configured by the specified callback.
        /// </summary>
        /// <param name="configure">Specifies the configure value.</param>
        public TodoBuilder Alarm(Action<AlarmBuilder> configure)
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
        public TodoBuilder ExtendedProperty(string name, string value)
        {
            this.extendedProperties.Add(new ICalProperty(name, value));
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="Todo"/>.
        /// </summary>
        public Todo Build()
        {
            return new Todo(
                this.uid,
                this.start,
                this.due,
                this.duration,
                this.summary,
                this.description,
                this.completed,
                this.percentComplete,
                this.status,
                this.priority,
                this.classification,
                this.organizer,
                this.attendees,
                this.recurrenceRule,
                this.alarms,
                this.extendedProperties);
        }
    }
}
