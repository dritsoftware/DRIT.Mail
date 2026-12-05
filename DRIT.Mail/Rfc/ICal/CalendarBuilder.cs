namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Builder for constructing <see cref="Calendar"/> instances for writing.
    /// </summary>
    public sealed class CalendarBuilder
    {
        private string? productId;
        private string? version = "2.0";
        private string? calendarScale;
        private CalendarMethod method = CalendarMethod.None;
        private readonly List<CalendarEvent> events = new List<CalendarEvent>();
        private readonly List<Todo> todos = new List<Todo>();
        private readonly List<Journal> journals = new List<Journal>();
        private readonly List<FreeBusy> freeBusyEntries = new List<FreeBusy>();
        private readonly List<VTimeZone> timeZones = new List<VTimeZone>();
        private readonly List<ICalProperty> extendedProperties = new List<ICalProperty>();

        /// <summary>
        ///     Sets the product identifier (PRODID).
        /// </summary>
        /// <param name="productId">The product id identifier.</param>
        public CalendarBuilder ProductId(string productId)
        {
            this.productId = productId;
            return this;
        }

        /// <summary>
        ///     Sets the iCalendar version (VERSION). Defaults to <c>2.0</c>.
        /// </summary>
        /// <param name="version">Specifies the version value.</param>
        public CalendarBuilder Version(string version)
        {
            this.version = version;
            return this;
        }

        /// <summary>
        ///     Sets the calendar scale (CALSCALE).
        /// </summary>
        /// <param name="calendarScale">The calendar scale used by the operation.</param>
        public CalendarBuilder CalendarScale(string? calendarScale)
        {
            this.calendarScale = calendarScale;
            return this;
        }

        /// <summary>
        ///     Sets the calendar method (METHOD).
        /// </summary>
        /// <param name="method">Specifies the method value.</param>
        public CalendarBuilder Method(CalendarMethod method)
        {
            this.method = method;
            return this;
        }

        /// <summary>
        ///     Adds a timezone (VTIMEZONE) configured by the specified callback.
        /// </summary>
        /// <param name="configure">Specifies the configure value.</param>
        public CalendarBuilder TimeZone(Action<VTimeZoneBuilder> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var builder = new VTimeZoneBuilder();
            configure(builder);
            this.timeZones.Add(builder.Build());
            return this;
        }

        /// <summary>
        ///     Adds an event (VEVENT) configured by the specified callback.
        /// </summary>
        /// <param name="configure">Specifies the configure value.</param>
        public CalendarBuilder Event(Action<CalendarEventBuilder> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var builder = new CalendarEventBuilder();
            configure(builder);
            this.events.Add(builder.Build());
            return this;
        }

        /// <summary>
        ///     Adds a to-do (VTODO) configured by the specified callback.
        /// </summary>
        /// <param name="configure">Specifies the configure value.</param>
        public CalendarBuilder Todo(Action<TodoBuilder> configure)
        {
            if (configure == null)
            {
                throw new ArgumentNullException(nameof(configure));
            }

            var builder = new TodoBuilder();
            configure(builder);
            this.todos.Add(builder.Build());
            return this;
        }

        /// <summary>
        ///     Adds an X-* extension property.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public CalendarBuilder ExtendedProperty(string name, string value)
        {
            this.extendedProperties.Add(new ICalProperty(name, value));
            return this;
        }

        /// <summary>
        ///     Builds the <see cref="Calendar"/>.
        /// </summary>
        public Calendar Build()
        {
            return new Calendar(
                this.productId,
                this.version,
                this.calendarScale,
                this.method,
                this.events,
                this.todos,
                this.journals,
                this.freeBusyEntries,
                this.timeZones,
                this.extendedProperties);
        }
    }
}
