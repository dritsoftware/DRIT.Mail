namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Builder for constructing <see cref="VTimeZone"/> instances.
    /// </summary>
    public sealed class VTimeZoneBuilder
    {
        private string? timeZoneId;
        private readonly List<TimeZoneComponent> components = new List<TimeZoneComponent>();

        /// <summary>
        ///     Sets the timezone identifier (TZID).
        /// </summary>
        /// <param name="timeZoneId">The time zone id identifier.</param>
        public VTimeZoneBuilder TimeZoneId(string timeZoneId)
        {
            this.timeZoneId = timeZoneId;
            return this;
        }

        /// <summary>
        ///     Adds a STANDARD or DAYLIGHT sub-component configured by the specified callback.
        /// </summary>
        /// <param name="type">The type to use.</param>
        /// <param name="configure">Specifies the configure value.</param>
        public VTimeZoneBuilder Component(string type, Action<TimeZoneComponentBuilder> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var builder = new TimeZoneComponentBuilder(type);
            configure(builder);
            this.components.Add(builder.Build());
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="VTimeZone"/>.
        /// </summary>
        public VTimeZone Build()
        {
            if (this.timeZoneId == null)
            {
                throw new InvalidOperationException("TimeZoneId is required.");
            }

            return new VTimeZone(this.timeZoneId, this.components);
        }
    }

    /// <summary>
    ///     Builder for constructing <see cref="TimeZoneComponent"/> instances.
    /// </summary>
    public sealed class TimeZoneComponentBuilder
    {
        private readonly string type;
        private ICalDateTime? start;
        private UtcOffset? offsetFrom;
        private UtcOffset? offsetTo;
        private RecurrenceRule? recurrenceRule;
        private string? timeZoneName;

        /// <summary>
        ///     Initializes a new instance of the <see cref="TimeZoneComponentBuilder"/> class.
        /// </summary>
        /// <param name="type">The component type (<c>STANDARD</c> or <c>DAYLIGHT</c>).</param>
        public TimeZoneComponentBuilder(string type)
        {
            this.type = type;
        }

        /// <summary>
        ///     Sets the start date-time.
        /// </summary>
        /// <param name="start">Specifies the start value.</param>
        public TimeZoneComponentBuilder Start(ICalDateTime start)
        {
            this.start = start;
            return this;
        }

        /// <summary>
        ///     Sets the offset that is in use before this sub-component (TZOFFSETFROM).
        /// </summary>
        /// <param name="offset">The offset within the data.</param>
        public TimeZoneComponentBuilder OffsetFrom(UtcOffset offset)
        {
            this.offsetFrom = offset;
            return this;
        }

        /// <summary>
        ///     Sets the offset that is in use during this sub-component (TZOFFSETTO).
        /// </summary>
        /// <param name="offset">The offset within the data.</param>
        public TimeZoneComponentBuilder OffsetTo(UtcOffset offset)
        {
            this.offsetTo = offset;
            return this;
        }

        /// <summary>
        ///     Sets the recurrence rule.
        /// </summary>
        /// <param name="rule">Specifies the rule value.</param>
        public TimeZoneComponentBuilder RecurrenceRule(RecurrenceRule? rule)
        {
            this.recurrenceRule = rule;
            return this;
        }

        /// <summary>
        ///     Sets the timezone name (TZNAME).
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        public TimeZoneComponentBuilder TimeZoneName(string? name)
        {
            this.timeZoneName = name;
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="TimeZoneComponent"/>.
        /// </summary>
        public TimeZoneComponent Build()
        {
            if (this.start == null)
            {
                throw new InvalidOperationException("Start is required.");
            }

            if (this.offsetFrom == null)
            {
                throw new InvalidOperationException("OffsetFrom is required.");
            }

            if (this.offsetTo == null)
            {
                throw new InvalidOperationException("OffsetTo is required.");
            }

            return new TimeZoneComponent(
                this.type,
                this.start,
                this.offsetFrom,
                this.offsetTo,
                this.recurrenceRule,
                this.timeZoneName);
        }
    }
}
