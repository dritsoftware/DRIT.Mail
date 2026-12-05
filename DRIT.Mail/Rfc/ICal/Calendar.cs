namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     An iCalendar (RFC 5545). Immutable after parsing. Construct via
    ///     <see cref="CalendarBuilder"/> for writing.
    /// </summary>
    public sealed class Calendar
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Calendar"/> class.
        /// </summary>
        public Calendar(
            string? productId,
            string? version,
            string? calendarScale,
            CalendarMethod method,
            IReadOnlyList<CalendarEvent> events,
            IReadOnlyList<Todo> todos,
            IReadOnlyList<Journal> journals,
            IReadOnlyList<FreeBusy> freeBusyEntries,
            IReadOnlyList<VTimeZone> timeZones,
            IReadOnlyList<ICalProperty> extendedProperties)
        {
            this.ProductId = productId;
            this.Version = version;
            this.CalendarScale = calendarScale;
            this.Method = method;
            this.Events = events;
            this.Todos = todos;
            this.Journals = journals;
            this.FreeBusyEntries = freeBusyEntries;
            this.TimeZones = timeZones;
            this.ExtendedProperties = extendedProperties;
        }

        /// <summary>
        ///     Gets the product identifier (PRODID), or null.
        /// </summary>
        public string? ProductId { get; }

        /// <summary>
        ///     Gets the iCalendar version (VERSION), or null.
        /// </summary>
        public string? Version { get; }

        /// <summary>
        ///     Gets the calendar scale (CALSCALE), or null. Default is <c>GREGORIAN</c>.
        /// </summary>
        public string? CalendarScale { get; }

        /// <summary>
        ///     Gets the calendar method (METHOD).
        /// </summary>
        public CalendarMethod Method { get; }

        /// <summary>
        ///     Gets the events (VEVENT). May be empty.
        /// </summary>
        public IReadOnlyList<CalendarEvent> Events { get; }

        /// <summary>
        ///     Gets the to-do items (VTODO). May be empty.
        /// </summary>
        public IReadOnlyList<Todo> Todos { get; }

        /// <summary>
        ///     Gets the journal entries (VJOURNAL). May be empty.
        /// </summary>
        public IReadOnlyList<Journal> Journals { get; }

        /// <summary>
        ///     Gets the free/busy entries (VFREEBUSY). May be empty.
        /// </summary>
        public IReadOnlyList<FreeBusy> FreeBusyEntries { get; }

        /// <summary>
        ///     Gets the timezone definitions (VTIMEZONE). May be empty.
        /// </summary>
        public IReadOnlyList<VTimeZone> TimeZones { get; }

        /// <summary>
        ///     Gets the X-* extension properties. May be empty.
        /// </summary>
        public IReadOnlyList<ICalProperty> ExtendedProperties { get; }

        /// <summary>
        ///     Loads a single <see cref="Calendar"/> from the specified file. If the file
        ///     contains multiple calendars, the first is returned.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        public static Calendar Load(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.OpenRead(fileName);
            return Load(stream);
        }

        /// <summary>
        ///     Loads a single <see cref="Calendar"/> from the specified stream. If the stream
        ///     contains multiple calendars, the first is returned.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public static Calendar Load(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var reader = new CalendarReader(stream);
            return reader.Read();
        }

        /// <summary>
        ///     Loads all calendars from the specified stream.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public static IReadOnlyList<Calendar> LoadAll(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var reader = new CalendarReader(stream);
            return reader.ReadAll();
        }

        /// <summary>
        ///     Loads all calendars from the specified file.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        public static IReadOnlyList<Calendar> LoadAll(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.OpenRead(fileName);
            return LoadAll(stream);
        }

        /// <summary>
        ///     Writes this calendar to the specified stream.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public void Write(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using var writer = new CalendarWriter(stream, true);
            writer.Write(this);
        }

        /// <summary>
        ///     Writes this calendar to the specified file.
        /// </summary>
        /// <param name="fileName">The file or path to process.</param>
        public void Write(string fileName)
        {
            if (fileName == null)
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            using var stream = File.Create(fileName);
            this.Write(stream);
        }
    }
}
