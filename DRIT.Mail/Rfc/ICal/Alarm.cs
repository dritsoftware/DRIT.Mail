namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     Specifies the type of an alarm trigger.
    /// </summary>
    public enum AlarmTriggerType
    {
        /// <summary>
        ///     The trigger is a duration relative to the start or end of the component.
        /// </summary>
        Duration,

        /// <summary>
        ///     The trigger is an absolute date-time.
        /// </summary>
        DateTime,
    }

    /// <summary>
    ///     Specifies what an alarm trigger duration is relative to.
    /// </summary>
    public enum AlarmTriggerRelated
    {
        /// <summary>
        ///     Relative to the start of the component (default).
        /// </summary>
        Start,

        /// <summary>
        ///     Relative to the end of the component.
        /// </summary>
        End,
    }

    /// <summary>
    ///     An alarm trigger (RFC 5545 §3.8.6.3). A trigger can be a duration relative to the
    ///     start or end of the component, or an absolute date-time.
    /// </summary>
    public sealed class AlarmTrigger
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AlarmTrigger"/> class as a
        ///     duration relative to the start of the component.
        /// </summary>
        /// <param name="duration">The trigger duration.</param>
        public AlarmTrigger(ICalDuration duration)
            : this(duration, AlarmTriggerRelated.Start, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AlarmTrigger"/> class as a
        ///     duration relative to the specified point.
        /// </summary>
        /// <param name="duration">The trigger duration.</param>
        /// <param name="related">What the duration is relative to.</param>
        public AlarmTrigger(ICalDuration duration, AlarmTriggerRelated related)
            : this(duration, related, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AlarmTrigger"/> class as an
        ///     absolute date-time.
        /// </summary>
        /// <param name="dateTime">The absolute trigger date-time.</param>
        public AlarmTrigger(ICalDateTime dateTime)
            : this(null, AlarmTriggerRelated.Start, dateTime)
        {
        }

        private AlarmTrigger(ICalDuration? duration, AlarmTriggerRelated related, ICalDateTime? dateTime)
        {
            if (dateTime != null)
            {
                this.Type = AlarmTriggerType.DateTime;
                this.DateTime = dateTime;
            }
            else
            {
                this.Type = AlarmTriggerType.Duration;
                this.Duration = duration;
            }

            this.Related = related;
        }

        /// <summary>
        ///     Gets the trigger type (duration or date-time).
        /// </summary>
        public AlarmTriggerType Type { get; }

        /// <summary>
        ///     Gets the trigger duration, or null if this is a date-time trigger.
        /// </summary>
        public ICalDuration? Duration { get; }

        /// <summary>
        ///     Gets the absolute trigger date-time, or null if this is a duration trigger.
        /// </summary>
        public ICalDateTime? DateTime { get; }

        /// <summary>
        ///     Gets what the duration is relative to (start or end). Only meaningful for
        ///     duration triggers.
        /// </summary>
        public AlarmTriggerRelated Related { get; }
    }

    /// <summary>
    ///     An alarm (RFC 5545 §3.6.6), a sub-component of <c>VEVENT</c> or <c>VTODO</c>.
    /// </summary>
    public sealed class Alarm
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Alarm"/> class.
        /// </summary>
        /// <param name="action">The alarm action (AUDIO, DISPLAY, EMAIL, PROCEDURE).</param>
        /// <param name="trigger">The alarm trigger.</param>
        /// <param name="description">The description (for DISPLAY/EMAIL), or null.</param>
        /// <param name="summary">The summary (for EMAIL), or null.</param>
        /// <param name="repeat">The repeat count, or null.</param>
        /// <param name="duration">The repeat duration, or null.</param>
        /// <param name="attendees">The attendees (for EMAIL). May be empty.</param>
        /// <param name="attach">The attachment URI (for AUDIO/EMAIL/PROCEDURE), or null.</param>
        public Alarm(
            AlarmAction action,
            AlarmTrigger trigger,
            string? description = null,
            string? summary = null,
            int? repeat = null,
            ICalDuration? duration = null,
            IReadOnlyList<Attendee>? attendees = null,
            string? attach = null)
        {
            this.Action = action;
            this.Trigger = trigger;
            this.Description = description;
            this.Summary = summary;
            this.Repeat = repeat;
            this.Duration = duration;
            this.Attendees = attendees ?? System.Array.Empty<Attendee>();
            this.Attach = attach;
        }

        /// <summary>
        ///     Gets the alarm action (AUDIO, DISPLAY, EMAIL, PROCEDURE).
        /// </summary>
        public AlarmAction Action { get; }

        /// <summary>
        ///     Gets the alarm trigger.
        /// </summary>
        public AlarmTrigger Trigger { get; }

        /// <summary>
        ///     Gets the description (for DISPLAY/EMAIL actions), or null.
        /// </summary>
        public string? Description { get; }

        /// <summary>
        ///     Gets the summary (for EMAIL action), or null.
        /// </summary>
        public string? Summary { get; }

        /// <summary>
        ///     Gets the repeat count, or null if the alarm does not repeat.
        /// </summary>
        public int? Repeat { get; }

        /// <summary>
        ///     Gets the repeat duration, or null.
        /// </summary>
        public ICalDuration? Duration { get; }

        /// <summary>
        ///     Gets the attendees (for EMAIL action). May be empty.
        /// </summary>
        public IReadOnlyList<Attendee> Attendees { get; }

        /// <summary>
        ///     Gets the attachment URI (for AUDIO/EMAIL/PROCEDURE actions), or null.
        /// </summary>
        public string? Attach { get; }
    }
}