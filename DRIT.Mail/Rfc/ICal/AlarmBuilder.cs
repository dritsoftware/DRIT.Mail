namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Builder for constructing <see cref="Alarm"/> instances.
    /// </summary>
    public sealed class AlarmBuilder
    {
        private AlarmAction action = AlarmAction.Display;
        private AlarmTrigger? trigger;
        private string? description;
        private string? summary;
        private int? repeat;
        private ICalDuration? duration;
        private readonly List<Attendee> attendees = new List<Attendee>();
        private string? attach;

        /// <summary>
        ///     Sets the alarm action. Defaults to <see cref="AlarmAction.Display"/>.
        /// </summary>
        /// <param name="action">Specifies the action value.</param>
        public AlarmBuilder Action(AlarmAction action)
        {
            this.action = action;
            return this;
        }

        /// <summary>
        ///     Sets the trigger as a duration relative to the start of the component.
        /// </summary>
        /// <param name="duration">Specifies the duration value.</param>
        public AlarmBuilder Trigger(ICalDuration duration)
        {
            this.trigger = new AlarmTrigger(duration);
            return this;
        }

        /// <summary>
        ///     Sets the trigger as a duration relative to the specified point.
        /// </summary>
        /// <param name="duration">Specifies the duration value.</param>
        /// <param name="related">Specifies the related value.</param>
        public AlarmBuilder Trigger(ICalDuration duration, AlarmTriggerRelated related)
        {
            this.trigger = new AlarmTrigger(duration, related);
            return this;
        }

        /// <summary>
        ///     Sets the trigger as an absolute date-time.
        /// </summary>
        /// <param name="dateTime">The date time used by the operation.</param>
        public AlarmBuilder Trigger(ICalDateTime dateTime)
        {
            this.trigger = new AlarmTrigger(dateTime);
            return this;
        }

        /// <summary>
        ///     Sets the description (for DISPLAY/EMAIL actions).
        /// </summary>
        /// <param name="description">Specifies the description value.</param>
        public AlarmBuilder Description(string? description)
        {
            this.description = description;
            return this;
        }

        /// <summary>
        ///     Sets the summary (for EMAIL action).
        /// </summary>
        /// <param name="summary">Specifies the summary value.</param>
        public AlarmBuilder Summary(string? summary)
        {
            this.summary = summary;
            return this;
        }

        /// <summary>
        ///     Sets the repeat count.
        /// </summary>
        /// <param name="count">The count value.</param>
        public AlarmBuilder Repeat(int count)
        {
            this.repeat = count;
            return this;
        }

        /// <summary>
        ///     Sets the repeat duration.
        /// </summary>
        /// <param name="duration">Specifies the duration value.</param>
        public AlarmBuilder Duration(ICalDuration? duration)
        {
            this.duration = duration;
            return this;
        }

        /// <summary>
        ///     Adds an attendee (for EMAIL action).
        /// </summary>
        /// <param name="attendee">Specifies the attendee value.</param>
        public AlarmBuilder Attendee(Attendee attendee)
        {
            if (attendee != null)
            {
                this.attendees.Add(attendee);
            }

            return this;
        }

        /// <summary>
        ///     Sets the attachment URI (for AUDIO/EMAIL/PROCEDURE actions).
        /// </summary>
        /// <param name="attach">Specifies the attach value.</param>
        public AlarmBuilder Attach(string? attach)
        {
            this.attach = attach;
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="Alarm"/>.
        /// </summary>
        public Alarm Build()
        {
            if (this.trigger == null)
            {
                throw new InvalidOperationException("Alarm trigger is required.");
            }

            return new Alarm(
                this.action,
                this.trigger,
                this.description,
                this.summary,
                this.repeat,
                this.duration,
                this.attendees,
                this.attach);
        }
    }
}
