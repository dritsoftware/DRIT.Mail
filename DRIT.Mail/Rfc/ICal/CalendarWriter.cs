namespace DRIT.Mail.Rfc.ICal
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.ICal.Parsing;

    /// <summary>
    ///     Writes iCalendar data (RFC 5545) to a stream.
    /// </summary>
    public sealed class CalendarWriter : IDisposable
    {
        private const int MaxLineOctets = 75;

        private readonly Stream stream;
        private readonly bool leaveOpen;

        /// <summary>
        ///     Initializes a new instance of the <see cref="CalendarWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public CalendarWriter(Stream stream)
            : this(stream, false)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CalendarWriter"/> class.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="leaveOpen">The leave open used by the operation.</param>
        public CalendarWriter(Stream stream, bool leaveOpen)
        {
            this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
            this.leaveOpen = leaveOpen;
        }

        /// <summary>
        ///     Writes a single calendar to the stream.
        /// </summary>
        /// <param name="calendar">Specifies the calendar value.</param>
        public void Write(Calendar calendar)
        {
            if (calendar == null)
            {
                throw new ArgumentNullException(nameof(calendar));
            }

            var sb = new StringBuilder();
            sb.Append("BEGIN:VCALENDAR\r\n");
            sb.Append("VERSION:").Append(calendar.Version ?? "2.0").Append("\r\n");
            sb.Append("PRODID:").Append(calendar.ProductId ?? "-//DRIT.Mail//iCal Library//EN").Append("\r\n");

            if (calendar.CalendarScale != null)
            {
                WriteProperty(sb, "CALSCALE", null, calendar.CalendarScale);
            }

            if (calendar.Method != CalendarMethod.None)
            {
                WriteProperty(sb, "METHOD", null, FormatMethod(calendar.Method));
            }

            foreach (var ext in calendar.ExtendedProperties)
            {
                WriteRawProperty(sb, ext);
            }

            foreach (var tz in calendar.TimeZones)
            {
                WriteTimeZone(sb, tz);
            }

            foreach (var ev in calendar.Events)
            {
                WriteEvent(sb, ev);
            }

            foreach (var todo in calendar.Todos)
            {
                WriteTodo(sb, todo);
            }

            foreach (var journal in calendar.Journals)
            {
                WriteJournal(sb, journal);
            }

            foreach (var fb in calendar.FreeBusyEntries)
            {
                WriteFreeBusy(sb, fb);
            }

            sb.Append("END:VCALENDAR\r\n");

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            this.stream.Write(bytes, 0, bytes.Length);
        }

        private static void WriteEvent(StringBuilder sb, CalendarEvent ev)
        {
            sb.Append("BEGIN:VEVENT\r\n");

            if (ev.Uid != null)
            {
                WriteProperty(sb, "UID", null, ICalTextEncoder.Escape(ev.Uid));
            }

            if (ev.DateTimeStamp != null)
            {
                WriteDateTime(sb, "DTSTAMP", ev.DateTimeStamp);
            }

            if (ev.Created != null)
            {
                WriteDateTime(sb, "CREATED", ev.Created);
            }

            if (ev.LastModified != null)
            {
                WriteDateTime(sb, "LAST-MODIFIED", ev.LastModified);
            }

            if (ev.Sequence.HasValue)
            {
                WriteProperty(sb, "SEQUENCE", null, ev.Sequence.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (ev.Start != null)
            {
                WriteDateTime(sb, "DTSTART", ev.Start);
            }

            if (ev.End != null)
            {
                WriteDateTime(sb, "DTEND", ev.End);
            }
            else if (ev.Duration != null)
            {
                WriteProperty(sb, "DURATION", null, ev.Duration.ToString());
            }

            if (ev.Summary != null)
            {
                WriteProperty(sb, "SUMMARY", null, ICalTextEncoder.Escape(ev.Summary));
            }

            if (ev.Description != null)
            {
                WriteProperty(sb, "DESCRIPTION", null, ICalTextEncoder.Escape(ev.Description));
            }

            if (ev.Location != null)
            {
                WriteProperty(sb, "LOCATION", null, ICalTextEncoder.Escape(ev.Location));
            }

            if (ev.Url != null)
            {
                WriteProperty(sb, "URL", null, ev.Url);
            }

            if (ev.Status.HasValue)
            {
                WriteProperty(sb, "STATUS", null, FormatEventStatus(ev.Status.Value));
            }

            if (ev.Transparency.HasValue)
            {
                WriteProperty(sb, "TRANSP", null, FormatTransparency(ev.Transparency.Value));
            }

            if (ev.Priority.HasValue)
            {
                WriteProperty(sb, "PRIORITY", null, ev.Priority.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (ev.Classification.HasValue)
            {
                WriteProperty(sb, "CLASS", null, FormatClassification(ev.Classification.Value));
            }

            if (ev.Categories.Count > 0)
            {
                WriteProperty(sb, "CATEGORIES", null, FormatTextList(ev.Categories));
            }

            if (ev.Comment != null)
            {
                WriteProperty(sb, "COMMENT", null, ICalTextEncoder.Escape(ev.Comment));
            }

            if (ev.Contact != null)
            {
                WriteProperty(sb, "CONTACT", null, ICalTextEncoder.Escape(ev.Contact));
            }

            if (ev.Resources.Count > 0)
            {
                WriteProperty(sb, "RESOURCES", null, FormatTextList(ev.Resources));
            }

            if (ev.Geo != null)
            {
                WriteProperty(sb, "GEO", null, FormatGeo(ev.Geo));
            }

            if (ev.Organizer != null)
            {
                WriteOrganizer(sb, ev.Organizer);
            }

            foreach (var attendee in ev.Attendees)
            {
                WriteAttendee(sb, attendee);
            }

            if (ev.RecurrenceRule != null)
            {
                WriteProperty(sb, "RRULE", null, ev.RecurrenceRule.ToString());
            }

            if (ev.RecurrenceDates.Count > 0)
            {
                WriteDateList(sb, "RDATE", ev.RecurrenceDates);
            }

            if (ev.ExceptionDates.Count > 0)
            {
                WriteDateList(sb, "EXDATE", ev.ExceptionDates);
            }

            if (ev.RecurrenceId != null)
            {
                WriteDateTime(sb, "RECURRENCE-ID", ev.RecurrenceId);
            }

            foreach (var ext in ev.ExtendedProperties)
            {
                WriteRawProperty(sb, ext);
            }

            foreach (var alarm in ev.Alarms)
            {
                WriteAlarm(sb, alarm);
            }

            sb.Append("END:VEVENT\r\n");
        }

        private static void WriteTodo(StringBuilder sb, Todo todo)
        {
            sb.Append("BEGIN:VTODO\r\n");

            if (todo.Uid != null)
            {
                WriteProperty(sb, "UID", null, ICalTextEncoder.Escape(todo.Uid));
            }

            if (todo.Start != null)
            {
                WriteDateTime(sb, "DTSTART", todo.Start);
            }

            if (todo.Due != null)
            {
                WriteDateTime(sb, "DUE", todo.Due);
            }
            else if (todo.Duration != null)
            {
                WriteProperty(sb, "DURATION", null, todo.Duration.ToString());
            }

            if (todo.Summary != null)
            {
                WriteProperty(sb, "SUMMARY", null, ICalTextEncoder.Escape(todo.Summary));
            }

            if (todo.Description != null)
            {
                WriteProperty(sb, "DESCRIPTION", null, ICalTextEncoder.Escape(todo.Description));
            }

            if (todo.Completed != null)
            {
                WriteDateTime(sb, "COMPLETED", todo.Completed);
            }

            if (todo.PercentComplete.HasValue)
            {
                WriteProperty(sb, "PERCENT-COMPLETE", null, todo.PercentComplete.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (todo.Status.HasValue)
            {
                WriteProperty(sb, "STATUS", null, FormatTodoStatus(todo.Status.Value));
            }

            if (todo.Priority.HasValue)
            {
                WriteProperty(sb, "PRIORITY", null, todo.Priority.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (todo.Classification.HasValue)
            {
                WriteProperty(sb, "CLASS", null, FormatClassification(todo.Classification.Value));
            }

            if (todo.Organizer != null)
            {
                WriteOrganizer(sb, todo.Organizer);
            }

            foreach (var attendee in todo.Attendees)
            {
                WriteAttendee(sb, attendee);
            }

            if (todo.RecurrenceRule != null)
            {
                WriteProperty(sb, "RRULE", null, todo.RecurrenceRule.ToString());
            }

            foreach (var ext in todo.ExtendedProperties)
            {
                WriteRawProperty(sb, ext);
            }

            foreach (var alarm in todo.Alarms)
            {
                WriteAlarm(sb, alarm);
            }

            sb.Append("END:VTODO\r\n");
        }

        private static void WriteJournal(StringBuilder sb, Journal journal)
        {
            sb.Append("BEGIN:VJOURNAL\r\n");

            if (journal.Uid != null)
            {
                WriteProperty(sb, "UID", null, ICalTextEncoder.Escape(journal.Uid));
            }

            if (journal.DateTimeStamp != null)
            {
                WriteDateTime(sb, "DTSTAMP", journal.DateTimeStamp);
            }

            if (journal.Start != null)
            {
                WriteDateTime(sb, "DTSTART", journal.Start);
            }

            if (journal.Summary != null)
            {
                WriteProperty(sb, "SUMMARY", null, ICalTextEncoder.Escape(journal.Summary));
            }

            if (journal.Description != null)
            {
                WriteProperty(sb, "DESCRIPTION", null, ICalTextEncoder.Escape(journal.Description));
            }

            if (journal.Status.HasValue)
            {
                WriteProperty(sb, "STATUS", null, FormatJournalStatus(journal.Status.Value));
            }

            if (journal.Classification.HasValue)
            {
                WriteProperty(sb, "CLASS", null, FormatClassification(journal.Classification.Value));
            }

            foreach (var ext in journal.ExtendedProperties)
            {
                WriteRawProperty(sb, ext);
            }

            sb.Append("END:VJOURNAL\r\n");
        }

        private static void WriteFreeBusy(StringBuilder sb, FreeBusy fb)
        {
            sb.Append("BEGIN:VFREEBUSY\r\n");

            if (fb.Uid != null)
            {
                WriteProperty(sb, "UID", null, ICalTextEncoder.Escape(fb.Uid));
            }

            if (fb.DateTimeStamp != null)
            {
                WriteDateTime(sb, "DTSTAMP", fb.DateTimeStamp);
            }

            if (fb.Start != null)
            {
                WriteDateTime(sb, "DTSTART", fb.Start);
            }

            if (fb.End != null)
            {
                WriteDateTime(sb, "DTEND", fb.End);
            }
            else if (fb.Duration != null)
            {
                WriteProperty(sb, "DURATION", null, fb.Duration.ToString());
            }

            if (fb.Organizer != null)
            {
                WriteOrganizer(sb, fb.Organizer);
            }

            if (fb.Url != null)
            {
                WriteProperty(sb, "URL", null, fb.Url);
            }

            if (fb.Contact != null)
            {
                WriteProperty(sb, "CONTACT", null, ICalTextEncoder.Escape(fb.Contact));
            }

            foreach (var ext in fb.ExtendedProperties)
            {
                WriteRawProperty(sb, ext);
            }

            sb.Append("END:VFREEBUSY\r\n");
        }

        private static void WriteTimeZone(StringBuilder sb, VTimeZone tz)
        {
            sb.Append("BEGIN:VTIMEZONE\r\n");
            WriteProperty(sb, "TZID", null, tz.TimeZoneId);

            foreach (var component in tz.Components)
            {
                sb.Append("BEGIN:").Append(component.Type).Append("\r\n");

                if (component.Start != null)
                {
                    WriteDateTime(sb, "DTSTART", component.Start);
                }

                if (component.OffsetFrom != null)
                {
                    WriteProperty(sb, "TZOFFSETFROM", null, component.OffsetFrom.ToString());
                }

                if (component.OffsetTo != null)
                {
                    WriteProperty(sb, "TZOFFSETTO", null, component.OffsetTo.ToString());
                }

                if (component.RecurrenceRule != null)
                {
                    WriteProperty(sb, "RRULE", null, component.RecurrenceRule.ToString());
                }

                if (component.TimeZoneName != null)
                {
                    WriteProperty(sb, "TZNAME", null, ICalTextEncoder.Escape(component.TimeZoneName));
                }

                sb.Append("END:").Append(component.Type).Append("\r\n");
            }

            sb.Append("END:VTIMEZONE\r\n");
        }

        private static void WriteAlarm(StringBuilder sb, Alarm alarm)
        {
            sb.Append("BEGIN:VALARM\r\n");
            WriteProperty(sb, "ACTION", null, FormatAlarmAction(alarm.Action));
            WriteTrigger(sb, alarm.Trigger);

            if (alarm.Description != null)
            {
                WriteProperty(sb, "DESCRIPTION", null, ICalTextEncoder.Escape(alarm.Description));
            }

            if (alarm.Summary != null)
            {
                WriteProperty(sb, "SUMMARY", null, ICalTextEncoder.Escape(alarm.Summary));
            }

            foreach (var attendee in alarm.Attendees)
            {
                WriteAttendee(sb, attendee);
            }

            if (alarm.Repeat.HasValue)
            {
                WriteProperty(sb, "REPEAT", null, alarm.Repeat.Value.ToString(CultureInfo.InvariantCulture));
            }

            if (alarm.Duration != null)
            {
                WriteProperty(sb, "DURATION", null, alarm.Duration.ToString());
            }

            if (alarm.Attach != null)
            {
                WriteProperty(sb, "ATTACH", null, alarm.Attach);
            }

            sb.Append("END:VALARM\r\n");
        }

        private static void WriteDateTime(StringBuilder sb, string name, ICalDateTime dateTime)
        {
            string? parameters = null;
            if (dateTime.IsDateOnly)
            {
                parameters = "VALUE=DATE";
            }
            else if (dateTime.TimeZoneId != null)
            {
                parameters = "TZID=" + QuoteParameter(dateTime.TimeZoneId);
            }

            WriteProperty(sb, name, parameters, dateTime.ToString());
        }

        private static void WriteDateList(StringBuilder sb, string name, IReadOnlyList<ICalDateTime> dates)
        {
            if (dates.Count == 0)
            {
                return;
            }

            // the values of one line share the parameters: dates in another zone, dates without a time and UTC times
            // are lines of their own
            var groups = new List<string>();
            var lines = new Dictionary<string, StringBuilder>(StringComparer.Ordinal);
            foreach (ICalDateTime date in dates)
            {
                string parameters = date.IsDateOnly ? "VALUE=DATE" : (date.TimeZoneId != null && !date.IsUtc ? "TZID=" + QuoteParameter(date.TimeZoneId) : string.Empty);
                StringBuilder value;
                if (!lines.TryGetValue(parameters, out value))
                {
                    lines[parameters] = value = new StringBuilder();
                    groups.Add(parameters);
                }
                else
                {
                    value.Append(',');
                }

                value.Append(date.ToString());
            }

            foreach (string parameters in groups)
            {
                WriteProperty(sb, name, parameters.Length == 0 ? null : parameters, lines[parameters].ToString());
            }
        }

        /// <summary>A parameter value with a colon, semicolon or comma is quoted (RFC 5545 3.2).</summary>
        private static string QuoteParameter(string value)
        {
            return value.IndexOfAny(new[] { ':', ';', ',' }) >= 0 ? "\"" + value + "\"" : value;
        }

        private static void WriteOrganizer(StringBuilder sb, Organizer organizer)
        {
            var parameters = new List<string>();
            if (organizer.CommonName != null)
            {
                parameters.Add("CN=" + organizer.CommonName);
            }

            if (organizer.SentBy != null)
            {
                parameters.Add("SENT-BY=\"mailto:" + organizer.SentBy + "\"");
            }

            if (organizer.DirectoryUri != null)
            {
                parameters.Add("DIR=\"" + organizer.DirectoryUri + "\"");
            }

            if (organizer.Language != null)
            {
                parameters.Add("LANGUAGE=" + organizer.Language);
            }

            string paramStr = parameters.Count > 0 ? string.Join(";", parameters) : null;
            WriteProperty(sb, "ORGANIZER", paramStr, "mailto:" + organizer.Email);
        }

        private static void WriteAttendee(StringBuilder sb, Attendee attendee)
        {
            var parameters = new List<string>();
            if (attendee.CommonName != null)
            {
                parameters.Add("CN=" + attendee.CommonName);
            }

            if (attendee.CalendarUserType.HasValue)
            {
                parameters.Add("CUTYPE=" + FormatCalendarUserType(attendee.CalendarUserType.Value));
            }

            if (attendee.Role.HasValue)
            {
                parameters.Add("ROLE=" + FormatParticipationRole(attendee.Role.Value));
            }

            if (attendee.ParticipationStatus.HasValue)
            {
                parameters.Add("PARTSTAT=" + FormatParticipationStatus(attendee.ParticipationStatus.Value));
            }

            if (attendee.Rsvp.HasValue)
            {
                parameters.Add("RSVP=" + (attendee.Rsvp.Value ? "TRUE" : "FALSE"));
            }

            if (attendee.SentBy != null)
            {
                parameters.Add("SENT-BY=\"mailto:" + attendee.SentBy + "\"");
            }

            if (attendee.DirectoryUri != null)
            {
                parameters.Add("DIR=\"" + attendee.DirectoryUri + "\"");
            }

            if (attendee.Language != null)
            {
                parameters.Add("LANGUAGE=" + attendee.Language);
            }

            string paramStr = parameters.Count > 0 ? string.Join(";", parameters) : null;
            WriteProperty(sb, "ATTENDEE", paramStr, "mailto:" + attendee.Email);
        }

        private static void WriteTrigger(StringBuilder sb, AlarmTrigger trigger)
        {
            if (trigger.Type == AlarmTriggerType.DateTime)
            {
                WriteProperty(sb, "TRIGGER", "VALUE=DATE-TIME", trigger.DateTime!.ToString());
            }
            else
            {
                string? parameters = trigger.Related == AlarmTriggerRelated.End ? "RELATED=END" : null;
                WriteProperty(sb, "TRIGGER", parameters, trigger.Duration!.ToString());
            }
        }

        private static void WriteProperty(StringBuilder sb, string name, string? parameters, string value)
        {
            string header = name;
            if (!string.IsNullOrEmpty(parameters))
            {
                header = name + ";" + parameters;
            }

            string line = header + ":" + value;
            FoldAndAppend(sb, line);
            sb.Append("\r\n");
        }

        private static void WriteRawProperty(StringBuilder sb, ICalProperty property)
        {
            var sb2 = new StringBuilder();
            sb2.Append(property.Name);
            foreach (var p in property.Parameters)
            {
                sb2.Append(';').Append(p.Name);
                if (p.Value.Length > 0)
                {
                    sb2.Append('=').Append(p.Value);
                }
            }

            sb2.Append(':').Append(property.Value);
            FoldAndAppend(sb, sb2.ToString());
            sb.Append("\r\n");
        }

        private static string FormatMethod(CalendarMethod method)
        {
            switch (method)
            {
                case CalendarMethod.Publish:
                    return "PUBLISH";
                case CalendarMethod.Request:
                    return "REQUEST";
                case CalendarMethod.Reply:
                    return "REPLY";
                case CalendarMethod.Cancel:
                    return "CANCEL";
                case CalendarMethod.Add:
                    return "ADD";
                case CalendarMethod.Refresh:
                    return "REFRESH";
                case CalendarMethod.Counter:
                    return "COUNTER";
                case CalendarMethod.DeclineCounter:
                    return "DECLINECOUNTER";
                default:
                    return "PUBLISH";
            }
        }

        private static string FormatEventStatus(EventStatus status)
        {
            switch (status)
            {
                case EventStatus.Tentative:
                    return "TENTATIVE";
                case EventStatus.Confirmed:
                    return "CONFIRMED";
                case EventStatus.Cancelled:
                    return "CANCELLED";
                default:
                    return "CONFIRMED";
            }
        }

        private static string FormatTodoStatus(TodoStatus status)
        {
            switch (status)
            {
                case TodoStatus.NeedsAction:
                    return "NEEDS-ACTION";
                case TodoStatus.Completed:
                    return "COMPLETED";
                case TodoStatus.InProcess:
                    return "IN-PROCESS";
                case TodoStatus.Cancelled:
                    return "CANCELLED";
                default:
                    return "NEEDS-ACTION";
            }
        }

        private static string FormatJournalStatus(JournalStatus status)
        {
            switch (status)
            {
                case JournalStatus.Draft:
                    return "DRAFT";
                case JournalStatus.Final:
                    return "FINAL";
                case JournalStatus.Cancelled:
                    return "CANCELLED";
                default:
                    return "DRAFT";
            }
        }

        private static string FormatTransparency(Transparency transp)
        {
            switch (transp)
            {
                case Transparency.Opaque:
                    return "OPAQUE";
                case Transparency.Transparent:
                    return "TRANSPARENT";
                default:
                    return "OPAQUE";
            }
        }

        private static string FormatClassification(Classification classification)
        {
            switch (classification)
            {
                case Classification.Public:
                    return "PUBLIC";
                case Classification.Private:
                    return "PRIVATE";
                case Classification.Confidential:
                    return "CONFIDENTIAL";
                default:
                    return "PUBLIC";
            }
        }

        private static string FormatCalendarUserType(CalendarUserType type)
        {
            switch (type)
            {
                case CalendarUserType.Individual:
                    return "INDIVIDUAL";
                case CalendarUserType.Group:
                    return "GROUP";
                case CalendarUserType.Resource:
                    return "RESOURCE";
                case CalendarUserType.Room:
                    return "ROOM";
                case CalendarUserType.Unknown:
                    return "UNKNOWN";
                default:
                    return "INDIVIDUAL";
            }
        }

        private static string FormatParticipationRole(ParticipationRole role)
        {
            switch (role)
            {
                case ParticipationRole.Chair:
                    return "CHAIR";
                case ParticipationRole.RequiredParticipant:
                    return "REQ-PARTICIPANT";
                case ParticipationRole.OptionalParticipant:
                    return "OPT-PARTICIPANT";
                case ParticipationRole.NonParticipant:
                    return "NON-PARTICIPANT";
                default:
                    return "REQ-PARTICIPANT";
            }
        }

        private static string FormatParticipationStatus(ParticipationStatus status)
        {
            switch (status)
            {
                case ParticipationStatus.NeedsAction:
                    return "NEEDS-ACTION";
                case ParticipationStatus.Accepted:
                    return "ACCEPTED";
                case ParticipationStatus.Declined:
                    return "DECLINED";
                case ParticipationStatus.Tentative:
                    return "TENTATIVE";
                case ParticipationStatus.Delegated:
                    return "DELEGATED";
                case ParticipationStatus.Completed:
                    return "COMPLETED";
                case ParticipationStatus.InProcess:
                    return "IN-PROCESS";
                default:
                    return "NEEDS-ACTION";
            }
        }

        private static string FormatAlarmAction(AlarmAction action)
        {
            switch (action)
            {
                case AlarmAction.Audio:
                    return "AUDIO";
                case AlarmAction.Display:
                    return "DISPLAY";
                case AlarmAction.Email:
                    return "EMAIL";
                case AlarmAction.Procedure:
                    return "PROCEDURE";
                default:
                    return "DISPLAY";
            }
        }

        private static string FormatTextList(IReadOnlyList<string> values)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < values.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                }

                sb.Append(ICalTextEncoder.Escape(values[i]));
            }

            return sb.ToString();
        }

        private static string FormatGeo(ICalGeo geo)
        {
            return FormatDouble(geo.Latitude) + ";" + FormatDouble(geo.Longitude);
        }

        private static string FormatDouble(double value)
        {
            return value.ToString("0.######", CultureInfo.InvariantCulture);
        }

        private static void FoldAndAppend(StringBuilder sb, string line)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(line);
            if (bytes.Length <= MaxLineOctets)
            {
                sb.Append(line);
                return;
            }

            int pos = 0;
            bool first = true;
            while (pos < bytes.Length)
            {
                int chunkSize = Math.Min(MaxLineOctets, bytes.Length - pos);

                if (!first)
                {
                    chunkSize = Math.Min(MaxLineOctets - 1, bytes.Length - pos);
                }

                chunkSize = AdjustForUtf8Boundary(bytes, pos, chunkSize);

                string chunk = Encoding.UTF8.GetString(bytes, pos, chunkSize);
                if (!first)
                {
                    sb.Append("\r\n ");
                }

                sb.Append(chunk);
                pos += chunkSize;
                first = false;
            }
        }

        private static int AdjustForUtf8Boundary(byte[] bytes, int pos, int size)
        {
            if (size <= 0)
            {
                return size;
            }

            int end = pos + size;
            if (end >= bytes.Length)
            {
                return size;
            }

            while (end > pos + 1 && (bytes[end] & 0xC0) == 0x80)
            {
                end--;
            }

            return end - pos;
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
