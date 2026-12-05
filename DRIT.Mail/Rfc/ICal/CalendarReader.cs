namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.ICal.Parsing;

    /// <summary>
    ///     Reads iCalendar data (RFC 5545) from a stream.
    /// </summary>
    public sealed class CalendarReader : IDisposable
    {
        private readonly Stream stream;
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CalendarReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public CalendarReader(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CalendarReader"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public CalendarReader(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Reads the first calendar from the stream. Returns null if no calendar is found.
        /// </summary>
        public Calendar? Read()
        {
            var all = this.ReadAll();
            return all.Count > 0 ? all[0] : null;
        }

        /// <summary>
        ///     Reads all calendars from the stream.
        /// </summary>
        public IReadOnlyList<Calendar> ReadAll()
        {
            if (this.stream.CanSeek)
            {
                this.stream.Position = 0;
            }

            using var componentReader = new ICalComponentReader(this.stream, Encoding.UTF8, true);
            var components = componentReader.ReadAll();

            var calendars = new List<Calendar>();
            foreach (var component in components)
            {
                if (string.Equals(component.Name, "VCALENDAR", StringComparison.OrdinalIgnoreCase))
                {
                    var calendar = BuildCalendar(component);
                    if (calendar != null)
                    {
                        calendars.Add(calendar);
                    }
                }
            }

            return calendars;
        }

        internal static Calendar BuildCalendar(ICalComponent component)
        {
            string? productId = null;
            string? version = null;
            string? calendarScale = null;
            CalendarMethod method = CalendarMethod.None;
            var extended = new List<ICalProperty>();

            foreach (var prop in component.Properties)
            {
                string name = prop.Name.ToUpperInvariant();
                switch (name)
                {
                    case "PRODID":
                        productId = Unescape(prop.Value);
                        break;
                    case "VERSION":
                        version = Unescape(prop.Value);
                        break;
                    case "CALSCALE":
                        calendarScale = Unescape(prop.Value);
                        break;
                    case "METHOD":
                        method = ParseMethod(prop.Value);
                        break;
                    default:
                        if (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase))
                        {
                            extended.Add(prop);
                        }

                        break;
                }
            }

            var events = new List<CalendarEvent>();
            var todos = new List<Todo>();
            var journals = new List<Journal>();
            var freeBusy = new List<FreeBusy>();
            var timeZones = new List<VTimeZone>();

            foreach (var sub in component.Components)
            {
                switch (sub.Name.ToUpperInvariant())
                {
                    case "VEVENT":
                        var ev = BuildEvent(sub);
                        if (ev != null)
                        {
                            events.Add(ev);
                        }

                        break;
                    case "VTODO":
                        var todo = BuildTodo(sub);
                        if (todo != null)
                        {
                            todos.Add(todo);
                        }

                        break;
                    case "VJOURNAL":
                        var journal = BuildJournal(sub);
                        if (journal != null)
                        {
                            journals.Add(journal);
                        }

                        break;
                    case "VFREEBUSY":
                        var fb = BuildFreeBusy(sub);
                        if (fb != null)
                        {
                            freeBusy.Add(fb);
                        }

                        break;
                    case "VTIMEZONE":
                        var tz = BuildTimeZone(sub);
                        if (tz != null)
                        {
                            timeZones.Add(tz);
                        }

                        break;
                }
            }

            return new Calendar(
                productId,
                version,
                calendarScale,
                method,
                events,
                todos,
                journals,
                freeBusy,
                timeZones,
                extended);
        }

        internal static CalendarEvent? BuildEvent(ICalComponent component)
        {
            string? uid = null;
            ICalDateTime? start = null;
            ICalDateTime? end = null;
            ICalDuration? duration = null;
            bool allDay = false;
            string? summary = null;
            string? description = null;
            string? location = null;
            string? url = null;
            ICalDateTime? dateTimeStamp = null;
            ICalDateTime? created = null;
            ICalDateTime? lastModified = null;
            int? sequence = null;
            EventStatus? status = null;
            Transparency? transparency = null;
            int? priority = null;
            Classification? classification = null;
            var categories = new List<string>();
            string? comment = null;
            string? contact = null;
            var resources = new List<string>();
            ICalGeo? geo = null;
            Organizer? organizer = null;
            var attendees = new List<Attendee>();
            RecurrenceRule? recurrenceRule = null;
            var recurrenceDates = new List<ICalDateTime>();
            var exceptionDates = new List<ICalDateTime>();
            ICalDateTime? recurrenceId = null;
            var extended = new List<ICalProperty>();

            foreach (var prop in component.Properties)
            {
                string name = prop.Name.ToUpperInvariant();
                switch (name)
                {
                    case "UID":
                        uid = Unescape(prop.Value);
                        break;
                    case "DTSTART":
                        start = ParseDateTime(prop);
                        if (start != null)
                        {
                            allDay = start.IsDateOnly;
                        }

                        break;
                    case "DTEND":
                        end = ParseDateTime(prop);
                        break;
                    case "DURATION":
                        duration = ParseDuration(prop.Value);
                        break;
                    case "SUMMARY":
                        summary = Unescape(prop.Value);
                        break;
                    case "DESCRIPTION":
                        description = Unescape(prop.Value);
                        break;
                    case "LOCATION":
                        location = Unescape(prop.Value);
                        break;
                    case "URL":
                        url = Unescape(prop.Value);
                        break;
                    case "DTSTAMP":
                        dateTimeStamp = ParseDateTime(prop);
                        break;
                    case "CREATED":
                        created = ParseDateTime(prop);
                        break;
                    case "LAST-MODIFIED":
                        lastModified = ParseDateTime(prop);
                        break;
                    case "SEQUENCE":
                        sequence = ParseInt(prop.Value);
                        break;
                    case "STATUS":
                        status = ParseEventStatus(prop.Value);
                        break;
                    case "TRANSP":
                        transparency = ParseTransparency(prop.Value);
                        break;
                    case "PRIORITY":
                        priority = ParseInt(prop.Value);
                        break;
                    case "CLASS":
                        classification = ParseClassification(prop.Value);
                        break;
                    case "CATEGORIES":
                        categories.AddRange(ParseTextList(prop.Value));
                        break;
                    case "COMMENT":
                        comment = Unescape(prop.Value);
                        break;
                    case "CONTACT":
                        contact = Unescape(prop.Value);
                        break;
                    case "RESOURCES":
                        resources.AddRange(ParseTextList(prop.Value));
                        break;
                    case "GEO":
                        geo = ParseGeo(prop.Value);
                        break;
                    case "ORGANIZER":
                        organizer = ParseOrganizer(prop);
                        break;
                    case "ATTENDEE":
                        var attendee = ParseAttendee(prop);
                        if (attendee != null)
                        {
                            attendees.Add(attendee);
                        }

                        break;
                    case "RRULE":
                        recurrenceRule = ParseRecurrenceRule(prop.Value);
                        break;
                    case "RDATE":
                        recurrenceDates.AddRange(ParseDateTimes(prop));
                        break;
                    case "EXDATE":
                        exceptionDates.AddRange(ParseDateTimes(prop));
                        break;
                    case "RECURRENCE-ID":
                        recurrenceId = ParseDateTime(prop);
                        break;
                    default:
                        if (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase))
                        {
                            extended.Add(prop);
                        }

                        break;
                }
            }

            var alarms = new List<Alarm>();
            foreach (var sub in component.Components)
            {
                if (string.Equals(sub.Name, "VALARM", StringComparison.OrdinalIgnoreCase))
                {
                    var alarm = BuildAlarm(sub);
                    if (alarm != null)
                    {
                        alarms.Add(alarm);
                    }
                }
            }

            return new CalendarEvent(
                uid,
                start,
                end,
                duration,
                allDay,
                summary,
                description,
                location,
                url,
                dateTimeStamp,
                created,
                lastModified,
                sequence,
                status,
                transparency,
                priority,
                classification,
                categories,
                comment,
                contact,
                resources,
                geo,
                organizer,
                attendees,
                recurrenceRule,
                recurrenceDates,
                exceptionDates,
                recurrenceId,
                alarms,
                extended);
        }

        internal static Todo? BuildTodo(ICalComponent component)
        {
            string? uid = null;
            ICalDateTime? start = null;
            ICalDateTime? due = null;
            ICalDuration? duration = null;
            string? summary = null;
            string? description = null;
            ICalDateTime? completed = null;
            int? percentComplete = null;
            TodoStatus? status = null;
            int? priority = null;
            Classification? classification = null;
            Organizer? organizer = null;
            var attendees = new List<Attendee>();
            RecurrenceRule? recurrenceRule = null;
            var extended = new List<ICalProperty>();

            foreach (var prop in component.Properties)
            {
                string name = prop.Name.ToUpperInvariant();
                switch (name)
                {
                    case "UID":
                        uid = Unescape(prop.Value);
                        break;
                    case "DTSTART":
                        start = ParseDateTime(prop);
                        break;
                    case "DUE":
                        due = ParseDateTime(prop);
                        break;
                    case "DURATION":
                        duration = ParseDuration(prop.Value);
                        break;
                    case "SUMMARY":
                        summary = Unescape(prop.Value);
                        break;
                    case "DESCRIPTION":
                        description = Unescape(prop.Value);
                        break;
                    case "COMPLETED":
                        completed = ParseDateTime(prop);
                        break;
                    case "PERCENT-COMPLETE":
                        percentComplete = ParseInt(prop.Value);
                        break;
                    case "STATUS":
                        status = ParseTodoStatus(prop.Value);
                        break;
                    case "PRIORITY":
                        priority = ParseInt(prop.Value);
                        break;
                    case "CLASS":
                        classification = ParseClassification(prop.Value);
                        break;
                    case "ORGANIZER":
                        organizer = ParseOrganizer(prop);
                        break;
                    case "ATTENDEE":
                        var attendee = ParseAttendee(prop);
                        if (attendee != null)
                        {
                            attendees.Add(attendee);
                        }

                        break;
                    case "RRULE":
                        recurrenceRule = ParseRecurrenceRule(prop.Value);
                        break;
                    default:
                        if (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase))
                        {
                            extended.Add(prop);
                        }

                        break;
                }
            }

            var alarms = new List<Alarm>();
            foreach (var sub in component.Components)
            {
                if (string.Equals(sub.Name, "VALARM", StringComparison.OrdinalIgnoreCase))
                {
                    var alarm = BuildAlarm(sub);
                    if (alarm != null)
                    {
                        alarms.Add(alarm);
                    }
                }
            }

            return new Todo(
                uid,
                start,
                due,
                duration,
                summary,
                description,
                completed,
                percentComplete,
                status,
                priority,
                classification,
                organizer,
                attendees,
                recurrenceRule,
                alarms,
                extended);
        }

        internal static Journal? BuildJournal(ICalComponent component)
        {
            string? uid = null;
            ICalDateTime? start = null;
            ICalDateTime? dateTimeStamp = null;
            string? summary = null;
            string? description = null;
            JournalStatus? status = null;
            Classification? classification = null;
            var extended = new List<ICalProperty>();

            foreach (var prop in component.Properties)
            {
                string name = prop.Name.ToUpperInvariant();
                switch (name)
                {
                    case "UID":
                        uid = Unescape(prop.Value);
                        break;
                    case "DTSTART":
                        start = ParseDateTime(prop);
                        break;
                    case "DTSTAMP":
                        dateTimeStamp = ParseDateTime(prop);
                        break;
                    case "SUMMARY":
                        summary = Unescape(prop.Value);
                        break;
                    case "DESCRIPTION":
                        description = Unescape(prop.Value);
                        break;
                    case "STATUS":
                        status = ParseJournalStatus(prop.Value);
                        break;
                    case "CLASS":
                        classification = ParseClassification(prop.Value);
                        break;
                    default:
                        if (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase))
                        {
                            extended.Add(prop);
                        }

                        break;
                }
            }

            return new Journal(
                uid,
                start,
                dateTimeStamp,
                summary,
                description,
                status,
                classification,
                extended);
        }

        internal static FreeBusy? BuildFreeBusy(ICalComponent component)
        {
            string? uid = null;
            ICalDateTime? start = null;
            ICalDateTime? end = null;
            ICalDuration? duration = null;
            ICalDateTime? dateTimeStamp = null;
            Organizer? organizer = null;
            string? url = null;
            string? contact = null;
            var extended = new List<ICalProperty>();

            foreach (var prop in component.Properties)
            {
                string name = prop.Name.ToUpperInvariant();
                switch (name)
                {
                    case "UID":
                        uid = Unescape(prop.Value);
                        break;
                    case "DTSTART":
                        start = ParseDateTime(prop);
                        break;
                    case "DTEND":
                        end = ParseDateTime(prop);
                        break;
                    case "DURATION":
                        duration = ParseDuration(prop.Value);
                        break;
                    case "DTSTAMP":
                        dateTimeStamp = ParseDateTime(prop);
                        break;
                    case "ORGANIZER":
                        organizer = ParseOrganizer(prop);
                        break;
                    case "URL":
                        url = Unescape(prop.Value);
                        break;
                    case "CONTACT":
                        contact = Unescape(prop.Value);
                        break;
                    default:
                        if (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase))
                        {
                            extended.Add(prop);
                        }

                        break;
                }
            }

            return new FreeBusy(
                uid,
                start,
                end,
                duration,
                dateTimeStamp,
                organizer,
                url,
                contact,
                extended);
        }

        internal static VTimeZone? BuildTimeZone(ICalComponent component)
        {
            string? tzId = null;
            var subComponents = new List<TimeZoneComponent>();

            foreach (var prop in component.Properties)
            {
                if (string.Equals(prop.Name, "TZID", StringComparison.OrdinalIgnoreCase))
                {
                    tzId = Unescape(prop.Value);
                }
            }

            foreach (var sub in component.Components)
            {
                string type = sub.Name.ToUpperInvariant();
                if (type == "STANDARD" || type == "DAYLIGHT")
                {
                    var tzc = BuildTimeZoneComponent(sub, type);
                    if (tzc != null)
                    {
                        subComponents.Add(tzc);
                    }
                }
            }

            if (tzId == null)
            {
                return null;
            }

            return new VTimeZone(tzId, subComponents);
        }

        internal static TimeZoneComponent? BuildTimeZoneComponent(ICalComponent component, string type)
        {
            ICalDateTime? start = null;
            UtcOffset? offsetFrom = null;
            UtcOffset? offsetTo = null;
            RecurrenceRule? rrule = null;
            string? tzName = null;

            foreach (var prop in component.Properties)
            {
                switch (prop.Name.ToUpperInvariant())
                {
                    case "DTSTART":
                        start = ParseDateTime(prop);
                        break;
                    case "TZOFFSETFROM":
                        offsetFrom = ParseUtcOffset(prop.Value);
                        break;
                    case "TZOFFSETTO":
                        offsetTo = ParseUtcOffset(prop.Value);
                        break;
                    case "RRULE":
                        rrule = ParseRecurrenceRule(prop.Value);
                        break;
                    case "TZNAME":
                        tzName = Unescape(prop.Value);
                        break;
                }
            }

            if (start == null || offsetFrom == null || offsetTo == null)
            {
                return null;
            }

            return new TimeZoneComponent(type, start, offsetFrom, offsetTo, rrule, tzName);
        }

        internal static Alarm? BuildAlarm(ICalComponent component)
        {
            AlarmAction action = AlarmAction.Display;
            AlarmTrigger? trigger = null;
            string? description = null;
            string? summary = null;
            int? repeat = null;
            ICalDuration? duration = null;
            var attendees = new List<Attendee>();
            string? attach = null;

            foreach (var prop in component.Properties)
            {
                switch (prop.Name.ToUpperInvariant())
                {
                    case "ACTION":
                        action = ParseAlarmAction(prop.Value);
                        break;
                    case "TRIGGER":
                        trigger = ParseTrigger(prop);
                        break;
                    case "DESCRIPTION":
                        description = Unescape(prop.Value);
                        break;
                    case "SUMMARY":
                        summary = Unescape(prop.Value);
                        break;
                    case "REPEAT":
                        repeat = ParseInt(prop.Value);
                        break;
                    case "DURATION":
                        duration = ParseDuration(prop.Value);
                        break;
                    case "ATTENDEE":
                        var attendee = ParseAttendee(prop);
                        if (attendee != null)
                        {
                            attendees.Add(attendee);
                        }

                        break;
                    case "ATTACH":
                        attach = Unescape(prop.Value);
                        break;
                }
            }

            if (trigger == null)
            {
                return null;
            }

            return new Alarm(action, trigger, description, summary, repeat, duration, attendees, attach);
        }

        internal static ICalDateTime? ParseDateTime(ICalProperty property)
        {
            string value = property.Value.Trim();
            if (value.Length == 0)
            {
                return null;
            }

            string? valueParam = ICalPropertyParser.GetParameterValue(property.Parameters, "VALUE");
            string? tzid = ICalPropertyParser.GetParameterValue(property.Parameters, "TZID");

            bool isDateOnly = valueParam != null &&
                              valueParam.Equals("DATE", StringComparison.OrdinalIgnoreCase);
            if (!isDateOnly && value.Length == 8 && value.IndexOf('T') < 0)
            {
                isDateOnly = true;
            }

            try
            {
                if (isDateOnly)
                {
                    DateTime dt = DateTime.ParseExact(value, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None);
                    return new ICalDateTime(dt, false, true, null);
                }

                bool isUtc = value.Length > 0 && value[value.Length - 1] == 'Z';
                string v = isUtc ? value.Substring(0, value.Length - 1) : value;
                DateTime dateTime = DateTime.ParseExact(v, "yyyyMMddTHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None);
                return new ICalDateTime(dateTime, isUtc, false, isUtc ? null : tzid);
            }
            catch (FormatException)
            {
                try
                {
                    return ICalDateTime.Parse(value);
                }
                catch (FormatException)
                {
                    return null;
                }
            }
        }

        internal static IReadOnlyList<ICalDateTime> ParseDateTimes(ICalProperty property)
        {
            var result = new List<ICalDateTime>();
            foreach (string part in property.Value.Split(','))
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0)
                {
                    // each value of the list is read with the parameters of the property (VALUE, TZID)
                    var dt = ParseDateTime(new ICalProperty(property.Name, trimmed, property.Parameters));
                    if (dt != null)
                    {
                        result.Add(dt);
                    }
                }
            }

            return result;
        }

        internal static ICalDuration? ParseDuration(string value)
        {
            string v = value.Trim();
            if (v.Length == 0)
            {
                return null;
            }

            try
            {
                return ICalDuration.Parse(v);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        internal static UtcOffset? ParseUtcOffset(string value)
        {
            string v = value.Trim();
            if (v.Length == 0)
            {
                return null;
            }

            try
            {
                return UtcOffset.Parse(v);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        internal static ICalGeo? ParseGeo(string value)
        {
            string[] parts = value.Split(';');
            if (parts.Length < 2)
            {
                return null;
            }

            if (!double.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double lat))
            {
                return null;
            }

            if (!double.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
            {
                return null;
            }

            return new ICalGeo(lat, lon);
        }

        internal static Organizer? ParseOrganizer(ICalProperty property)
        {
            string email = NormalizeMailto(property.Value.Trim());
            if (email.Length == 0)
            {
                return null;
            }

            string? cn = ICalPropertyParser.GetParameterValue(property.Parameters, "CN");
            string? sentBy = ICalPropertyParser.GetParameterValue(property.Parameters, "SENT-BY");
            string? dir = ICalPropertyParser.GetParameterValue(property.Parameters, "DIR");
            string? language = ICalPropertyParser.GetParameterValue(property.Parameters, "LANGUAGE");

            return new Organizer(email, cn, sentBy, dir, language);
        }

        internal static Attendee? ParseAttendee(ICalProperty property)
        {
            string email = NormalizeMailto(property.Value.Trim());
            if (email.Length == 0)
            {
                return null;
            }

            string? cn = ICalPropertyParser.GetParameterValue(property.Parameters, "CN");
            string? sentBy = ICalPropertyParser.GetParameterValue(property.Parameters, "SENT-BY");
            string? dir = ICalPropertyParser.GetParameterValue(property.Parameters, "DIR");
            string? language = ICalPropertyParser.GetParameterValue(property.Parameters, "LANGUAGE");
            CalendarUserType? cutype = ParseCalendarUserType(ICalPropertyParser.GetParameterValue(property.Parameters, "CUTYPE"));
            ParticipationRole? role = ParseParticipationRole(ICalPropertyParser.GetParameterValue(property.Parameters, "ROLE"));
            ParticipationStatus? partstat = ParseParticipationStatus(ICalPropertyParser.GetParameterValue(property.Parameters, "PARTSTAT"));
            bool? rsvp = ParseRsvp(ICalPropertyParser.GetParameterValue(property.Parameters, "RSVP"));

            var delegatedFrom = ParseMailtoList(ICalPropertyParser.GetParameterValues(property.Parameters, "DELEGATED-FROM"));
            var delegatedTo = ParseMailtoList(ICalPropertyParser.GetParameterValues(property.Parameters, "DELEGATED-TO"));
            var members = ParseMailtoList(ICalPropertyParser.GetParameterValues(property.Parameters, "MEMBER"));

            return new Attendee(
                email,
                cn,
                cutype,
                role,
                partstat,
                rsvp,
                sentBy,
                dir,
                language,
                delegatedFrom,
                delegatedTo,
                members);
        }

        internal static AlarmTrigger? ParseTrigger(ICalProperty property)
        {
            string value = property.Value.Trim();
            if (value.Length == 0)
            {
                return null;
            }

            string? valueParam = ICalPropertyParser.GetParameterValue(property.Parameters, "VALUE");
            if (valueParam != null && valueParam.Equals("DATE-TIME", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    return new AlarmTrigger(ICalDateTime.Parse(value));
                }
                catch (FormatException)
                {
                    return null;
                }
            }

            try
            {
                var duration = ICalDuration.Parse(value);
                string? related = ICalPropertyParser.GetParameterValue(property.Parameters, "RELATED");
                AlarmTriggerRelated rel = AlarmTriggerRelated.Start;
                if (related != null && related.Equals("END", StringComparison.OrdinalIgnoreCase))
                {
                    rel = AlarmTriggerRelated.End;
                }

                return new AlarmTrigger(duration, rel);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        internal static RecurrenceRule? ParseRecurrenceRule(string value)
        {
            string v = value.Trim();
            if (v.Length == 0)
            {
                return null;
            }

            try
            {
                return RecurrenceRule.Parse(v);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        internal static CalendarMethod ParseMethod(string value)
        {
            switch (value.Trim().ToUpperInvariant())
            {
                case "PUBLISH":
                    return CalendarMethod.Publish;
                case "REQUEST":
                    return CalendarMethod.Request;
                case "REPLY":
                    return CalendarMethod.Reply;
                case "CANCEL":
                    return CalendarMethod.Cancel;
                case "ADD":
                    return CalendarMethod.Add;
                case "REFRESH":
                    return CalendarMethod.Refresh;
                case "COUNTER":
                    return CalendarMethod.Counter;
                case "DECLINECOUNTER":
                    return CalendarMethod.DeclineCounter;
                default:
                    return CalendarMethod.None;
            }
        }

        internal static EventStatus? ParseEventStatus(string value)
        {
            switch (value.Trim().ToUpperInvariant())
            {
                case "TENTATIVE":
                    return EventStatus.Tentative;
                case "CONFIRMED":
                    return EventStatus.Confirmed;
                case "CANCELLED":
                    return EventStatus.Cancelled;
                default:
                    return null;
            }
        }

        internal static TodoStatus? ParseTodoStatus(string value)
        {
            switch (value.Trim().ToUpperInvariant())
            {
                case "NEEDS-ACTION":
                    return TodoStatus.NeedsAction;
                case "COMPLETED":
                    return TodoStatus.Completed;
                case "IN-PROCESS":
                    return TodoStatus.InProcess;
                case "CANCELLED":
                    return TodoStatus.Cancelled;
                default:
                    return null;
            }
        }

        internal static JournalStatus? ParseJournalStatus(string value)
        {
            switch (value.Trim().ToUpperInvariant())
            {
                case "DRAFT":
                    return JournalStatus.Draft;
                case "FINAL":
                    return JournalStatus.Final;
                case "CANCELLED":
                    return JournalStatus.Cancelled;
                default:
                    return null;
            }
        }

        internal static Transparency? ParseTransparency(string value)
        {
            switch (value.Trim().ToUpperInvariant())
            {
                case "OPAQUE":
                    return Transparency.Opaque;
                case "TRANSPARENT":
                    return Transparency.Transparent;
                default:
                    return null;
            }
        }

        internal static Classification? ParseClassification(string value)
        {
            switch (value.Trim().ToUpperInvariant())
            {
                case "PUBLIC":
                    return Classification.Public;
                case "PRIVATE":
                    return Classification.Private;
                case "CONFIDENTIAL":
                    return Classification.Confidential;
                default:
                    return null;
            }
        }

        internal static CalendarUserType? ParseCalendarUserType(string? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.ToUpperInvariant())
            {
                case "INDIVIDUAL":
                    return CalendarUserType.Individual;
                case "GROUP":
                    return CalendarUserType.Group;
                case "RESOURCE":
                    return CalendarUserType.Resource;
                case "ROOM":
                    return CalendarUserType.Room;
                case "UNKNOWN":
                    return CalendarUserType.Unknown;
                default:
                    return null;
            }
        }

        internal static ParticipationRole? ParseParticipationRole(string? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.ToUpperInvariant())
            {
                case "CHAIR":
                    return ParticipationRole.Chair;
                case "REQ-PARTICIPANT":
                    return ParticipationRole.RequiredParticipant;
                case "OPT-PARTICIPANT":
                    return ParticipationRole.OptionalParticipant;
                case "NON-PARTICIPANT":
                    return ParticipationRole.NonParticipant;
                default:
                    return null;
            }
        }

        internal static ParticipationStatus? ParseParticipationStatus(string? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.ToUpperInvariant())
            {
                case "NEEDS-ACTION":
                    return ParticipationStatus.NeedsAction;
                case "ACCEPTED":
                    return ParticipationStatus.Accepted;
                case "DECLINED":
                    return ParticipationStatus.Declined;
                case "TENTATIVE":
                    return ParticipationStatus.Tentative;
                case "DELEGATED":
                    return ParticipationStatus.Delegated;
                case "COMPLETED":
                    return ParticipationStatus.Completed;
                case "IN-PROCESS":
                    return ParticipationStatus.InProcess;
                default:
                    return null;
            }
        }

        internal static bool? ParseRsvp(string? value)
        {
            if (value == null)
            {
                return null;
            }

            string v = value.ToUpperInvariant();
            if (v == "TRUE")
            {
                return true;
            }

            if (v == "FALSE")
            {
                return false;
            }

            return null;
        }

        internal static AlarmAction ParseAlarmAction(string value)
        {
            switch (value.Trim().ToUpperInvariant())
            {
                case "AUDIO":
                    return AlarmAction.Audio;
                case "DISPLAY":
                    return AlarmAction.Display;
                case "EMAIL":
                    return AlarmAction.Email;
                case "PROCEDURE":
                    return AlarmAction.Procedure;
                default:
                    return AlarmAction.Display;
            }
        }

        internal static int? ParseInt(string value)
        {
            if (int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
            {
                return n;
            }

            return null;
        }

        internal static IReadOnlyList<string> ParseTextList(string value)
        {
            var result = new List<string>();
            string[] parts = ICalPropertyParser.SplitStructured(value, ',');
            foreach (string part in parts)
            {
                string unescaped = Unescape(part);
                if (unescaped.Length > 0)
                {
                    result.Add(unescaped);
                }
            }

            return result;
        }

        internal static IReadOnlyList<string> ParseMailtoList(IReadOnlyList<string> values)
        {
            var result = new List<string>();
            foreach (string v in values)
            {
                string normalized = NormalizeMailto(v);
                if (normalized.Length > 0)
                {
                    result.Add(normalized);
                }
            }

            return result;
        }

        internal static string NormalizeMailto(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            string v = value.Trim();
            if (v.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            {
                return v.Substring(7);
            }

            return v;
        }

        internal static string Unescape(string text)
        {
            return ICalTextDecoder.Unescape(text);
        }

        /// <summary>
        /// Processes the dispose data.
        /// </summary>
        public void Dispose()
        {
            if (!this.leaveOpen)
            {
                this.stream.Dispose();
            }
        }
    }
}
