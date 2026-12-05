namespace DRIT.Mail.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Rfc.ICal;
    using DRIT.Mail.Rfc.VCard;

    /// <summary>
    ///     Converts appointments to iCalendar events and contacts to vCards, and back. The times of a MAPI appointment
    ///     are UTC; an event of the whole day (<c>PidLidAppointmentSubType</c>) is a date without time.
    /// </summary>
    /// <remarks>
    ///     Not converted: recurrence (<c>RRULE</c> against the binary <c>PidLidAppointmentRecur</c>), reminders, the
    ///     contact photo and the departments of a vCard organization.
    /// </remarks>
    internal static class CalendarContactConverter
    {
        #region Appointments

        /// <summary>The iCalendar form of an appointment: the event, the instances of a series that were changed, the zone.</summary>
        internal sealed class EventExport
        {
            internal CalendarEvent Event;

            internal List<CalendarEvent> Overrides = new List<CalendarEvent>();

            internal VTimeZone Zone;
        }

        internal static CalendarEvent AppointmentToEvent(MapiAppointment appointment)
        {
            return AppointmentToEventExport(appointment).Event;
        }

        internal static EventExport AppointmentToEventExport(MapiAppointment appointment)
        {
            var export = new EventExport();
            var builder = new CalendarEventBuilder();

            byte[] objectId = appointment.CleanGlobalObjectId ?? appointment.GlobalObjectId;
            string uid = objectId != null && objectId.Length > 0 ? ToHex(objectId) : Guid.NewGuid().ToString("D");
            builder.Uid(uid);

            bool allDay = appointment.AppointmentSubType == true;
            DateTime? start = AsUtc(appointment.AppointmentStartWhole ?? appointment.CommonStart);
            DateTime? end = AsUtc(appointment.AppointmentEndWhole ?? appointment.CommonEnd);
            RecurrenceConverter.RecurrenceExport recurrence = null;
            if (appointment.Recurring == true)
            {
                recurrence = RecurrenceConverter.Export(appointment.AppointmentRecur, appointment.TimeZoneStruct, appointment.TimeZoneDescription);
            }

            if (recurrence != null)
            {
                // the series: the first instance in the zone of the series, the rule, the instances that do not take place
                Func<ICalDateTime, ICalDateTime> shape = value => allDay ? new ICalDateTime(value.Value.Date, false, true, null) : value;
                ICalDateTime seriesStart = shape(recurrence.Start);
                ICalDateTime seriesEnd = shape(recurrence.End);
                if (allDay && seriesEnd.Value <= seriesStart.Value)
                {
                    seriesEnd = new ICalDateTime(seriesStart.Value.AddDays(1), false, true, null);
                }

                builder.Start(seriesStart);
                builder.End(seriesEnd);
                builder.RecurrenceRule(recurrence.Rule);
                foreach (ICalDateTime date in recurrence.ExceptionDates)
                {
                    builder.ExceptionDate(shape(date));
                }

                if (!allDay)
                {
                    export.Zone = recurrence.Zone;
                }
            }
            else if (start.HasValue)
            {
                if (!end.HasValue && appointment.AppointmentDuration.HasValue)
                {
                    end = start.Value.AddMinutes(appointment.AppointmentDuration.Value);
                }

                if (allDay)
                {
                    builder.Start(new ICalDateTime(start.Value.Date, false, true, null));
                    DateTime endDate = end.HasValue ? end.Value.Date : start.Value.Date;
                    if (endDate <= start.Value.Date)
                    {
                        endDate = start.Value.Date.AddDays(1);
                    }

                    builder.End(new ICalDateTime(endDate, false, true, null));
                }
                else
                {
                    builder.Start(new ICalDateTime(start.Value, true, false, null));
                    if (end.HasValue)
                    {
                        builder.End(new ICalDateTime(end.Value, true, false, null));
                    }
                }
            }

            if (!string.IsNullOrEmpty(appointment.Subject))
            {
                builder.Summary(appointment.Subject);
            }

            if (!string.IsNullOrEmpty(appointment.Body))
            {
                builder.Description(appointment.Body);
            }

            if (!string.IsNullOrEmpty(appointment.Location))
            {
                builder.Location(appointment.Location);
            }

            string organizer = SmtpAddress(appointment.SenderEmailAddress, appointment.SenderSmtpAddress, appointment.SenderAddressType);
            if (organizer != null)
            {
                builder.Organizer(organizer, string.IsNullOrEmpty(appointment.SenderName) ? null : appointment.SenderName);
            }

            if (appointment.Recipients != null)
            {
                foreach (var recipient in appointment.Recipients)
                {
                    string address = SmtpAddress(recipient.EmailAddress, null, recipient.AddressType);
                    if (address == null)
                    {
                        continue;
                    }

                    int type = recipient.RecipientType ?? 1;
                    builder.Attendee(
                        address,
                        string.IsNullOrEmpty(recipient.DisplayName) || recipient.DisplayName == address ? null : recipient.DisplayName,
                        type == 2 ? ParticipationRole.OptionalParticipant : (type == 3 ? ParticipationRole.NonParticipant : ParticipationRole.RequiredParticipant),
                        null);
                }
            }

            switch (appointment.BusyStatus)
            {
                case 0:
                    builder.Transparency(Transparency.Transparent);
                    break;
                case 1:
                    builder.Status(EventStatus.Tentative);
                    break;
            }

            switch (appointment.Sensitivity)
            {
                case 2:
                    builder.Classification(Classification.Private);
                    break;
                case 3:
                    builder.Classification(Classification.Confidential);
                    break;
            }

            string[] keywords = appointment.Keywords;
            if (keywords != null && keywords.Length > 0)
            {
                builder.Categories(keywords);
            }

            // the reminder: minutes before the start
            bool? reminderSet = appointment.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderSet);
            int? reminderDelta = appointment.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta);
            if (reminderSet == true && reminderDelta.HasValue && reminderDelta.Value >= 0 && reminderDelta.Value < 525600 * 5)
            {
                string reminderText = appointment.Subject;
                builder.Alarm(a =>
                {
                    a.Action(AlarmAction.Display);
                    a.Trigger(new ICalDuration(TimeSpan.FromMinutes(-reminderDelta.Value)));
                    a.Description(string.IsNullOrEmpty(reminderText) ? "Reminder" : reminderText);
                });
            }

            export.Event = builder.Build();

            if (recurrence != null)
            {
                foreach (var instance in recurrence.Overrides)
                {
                    var changed = new CalendarEventBuilder();
                    changed.Uid(uid);
                    changed.RecurrenceId(instance.RecurrenceId);
                    changed.Start(instance.Start);
                    changed.End(instance.End);
                    string subject = instance.Subject ?? appointment.Subject;
                    if (!string.IsNullOrEmpty(subject))
                    {
                        changed.Summary(subject);
                    }

                    string location = instance.Location ?? appointment.Location;
                    if (!string.IsNullOrEmpty(location))
                    {
                        changed.Location(location);
                    }

                    export.Overrides.Add(changed.Build());
                }
            }

            return export;
        }

        internal static DRIT.Mail.Rfc.ICal.Calendar AppointmentsToCalendar(IEnumerable<MapiAppointment> appointments)
        {
            var builder = new CalendarBuilder();
            var zones = new HashSet<string>(StringComparer.Ordinal);
            foreach (var appointment in appointments)
            {
                EventExport export = AppointmentToEventExport(appointment);
                if (export.Zone != null && zones.Add(export.Zone.TimeZoneId))
                {
                    VTimeZone zone = export.Zone;
                    builder.TimeZone(z =>
                    {
                        z.TimeZoneId(zone.TimeZoneId);
                        foreach (var component in zone.Components)
                        {
                            TimeZoneComponent source = component;
                            z.Component(source.Type, c =>
                            {
                                c.Start(source.Start).OffsetFrom(source.OffsetFrom).OffsetTo(source.OffsetTo).RecurrenceRule(source.RecurrenceRule);
                                if (source.TimeZoneName != null)
                                {
                                    c.TimeZoneName(source.TimeZoneName);
                                }
                            });
                        }
                    });
                }

                CalendarEvent calendarEvent = export.Event;
                builder.Event(b => CopyEvent(b, calendarEvent));
                foreach (CalendarEvent changed in export.Overrides)
                {
                    CalendarEvent instance = changed;
                    builder.Event(b => CopyEvent(b, instance));
                }
            }

            return builder.Build();
        }

        private static void CopyEvent(CalendarEventBuilder b, CalendarEvent e)
        {
            if (e.Uid != null) b.Uid(e.Uid);
            if (e.Start != null) b.Start(e.Start);
            if (e.End != null) b.End(e.End);
            if (e.Summary != null) b.Summary(e.Summary);
            if (e.Description != null) b.Description(e.Description);
            if (e.Location != null) b.Location(e.Location);
            if (e.Organizer != null) b.Organizer(e.Organizer);
            foreach (var attendee in e.Attendees) b.Attendee(attendee);
            if (e.Status.HasValue) b.Status(e.Status.Value);
            if (e.Transparency.HasValue) b.Transparency(e.Transparency.Value);
            if (e.Classification.HasValue) b.Classification(e.Classification.Value);
            if (e.RecurrenceRule != null) b.RecurrenceRule(e.RecurrenceRule);
            if (e.RecurrenceId != null) b.RecurrenceId(e.RecurrenceId);
            foreach (var date in e.ExceptionDates) b.ExceptionDate(date);
            foreach (var alarm in e.Alarms)
            {
                Alarm source = alarm;
                b.Alarm(a =>
                {
                    a.Action(source.Action);
                    if (source.Trigger.Type == AlarmTriggerType.Duration && source.Trigger.Duration != null)
                    {
                        a.Trigger(source.Trigger.Duration, source.Trigger.Related);
                    }
                    else if (source.Trigger.DateTime != null)
                    {
                        a.Trigger(source.Trigger.DateTime);
                    }

                    a.Description(source.Description);
                });
            }

            if (e.Categories.Count > 0)
            {
                var categories = new string[e.Categories.Count];
                for (int i = 0; i < categories.Length; i++) categories[i] = e.Categories[i];
                b.Categories(categories);
            }
        }

        /// <summary>
        ///     The appointments of the events of a calendar. The instances of a series that were changed (events with a
        ///     <c>RECURRENCE-ID</c>) are separate appointments, and the instance that they replace does not take place in
        ///     the series.
        /// </summary>
        /// <param name="calendar">The calendar.</param>
        /// <param name="warnings">Receives what could not be converted, or null.</param>
        internal static IReadOnlyList<MapiAppointment> EventsToAppointments(DRIT.Mail.Rfc.ICal.Calendar calendar, IList<string> warnings = null)
        {
            var result = new List<MapiAppointment>();
            var replaced = new Dictionary<string, List<ICalDateTime>>(StringComparer.Ordinal);
            foreach (var calendarEvent in calendar.Events)
            {
                if (calendarEvent.RecurrenceId != null && calendarEvent.Uid != null)
                {
                    List<ICalDateTime> list;
                    if (!replaced.TryGetValue(calendarEvent.Uid, out list))
                    {
                        replaced[calendarEvent.Uid] = list = new List<ICalDateTime>();
                    }

                    list.Add(calendarEvent.RecurrenceId);
                }
            }

            foreach (var calendarEvent in calendar.Events)
            {
                List<ICalDateTime> excluded = null;
                if (calendarEvent.RecurrenceRule != null && calendarEvent.RecurrenceId == null && calendarEvent.Uid != null)
                {
                    replaced.TryGetValue(calendarEvent.Uid, out excluded);
                }

                result.Add(EventToAppointment(calendarEvent, calendar, excluded, warnings));
            }

            return result;
        }

        internal static MapiAppointment EventToAppointment(CalendarEvent e)
        {
            return EventToAppointment(e, null, null, null);
        }

        internal static MapiAppointment EventToAppointment(CalendarEvent e, DRIT.Mail.Rfc.ICal.Calendar calendar, IEnumerable<ICalDateTime> replaced, IList<string> warnings)
        {
            var appointment = new MapiAppointment();
            appointment.MessageClass = "IPM.Appointment";
            if (e.Summary != null)
            {
                appointment.Subject = e.Summary;
            }

            if (e.Description != null)
            {
                appointment.Body = e.Description;
            }

            if (e.Location != null)
            {
                appointment.Location = e.Location;
            }

            if (e.Start != null)
            {
                bool allDay = e.AllDay || e.Start.IsDateOnly;
                DateTime start = ToUtc(e.Start);
                DateTime end;
                if (e.End != null)
                {
                    end = ToUtc(e.End);
                }
                else if (e.Duration != null)
                {
                    end = start + (e.Duration.IsNegative ? -e.Duration.Value : e.Duration.Value);
                }
                else
                {
                    end = allDay ? start.AddDays(1) : start;
                }

                if (end < start)
                {
                    end = start;
                }

                RecurrenceConverter.RecurrenceImport recurrence = null;
                if (e.RecurrenceRule != null)
                {
                    string problem;
                    RecurrenceConverter.ZoneRule zone = ZoneOf(e, calendar);
                    var excluded = new List<ICalDateTime>(e.ExceptionDates);
                    if (replaced != null)
                    {
                        excluded.AddRange(replaced);
                    }

                    recurrence = RecurrenceConverter.Import(e, zone, excluded, out problem);
                    string label = (e.Summary ?? "(no subject)");
                    if (recurrence == null && warnings != null)
                    {
                        warnings.Add("Event '" + label + "': " + problem + "; it is imported as one appointment.");
                    }

                    if (e.RecurrenceDates.Count > 0 && warnings != null)
                    {
                        warnings.Add("Event '" + label + "': the additional dates (RDATE) are not kept.");
                    }
                }

                if (recurrence != null)
                {
                    start = recurrence.FirstStartUtc;
                    end = recurrence.FirstEndUtc;
                    appointment.Recurring = true;
                    appointment.AppointmentRecur = recurrence.Recurrence;
                    appointment.TimeZoneStruct = recurrence.TimeZone;
                    appointment.TimeZoneDescription = recurrence.TimeZoneDescription;
                    appointment.RecurrenceType = recurrence.RecurrenceType;
                    appointment.RecurrencePattern = recurrence.Description;
                    appointment.ClipStart = recurrence.ClipStartUtc;
                    appointment.ClipEnd = recurrence.ClipEndUtc;
                }

                appointment.AppointmentStartWhole = start;
                appointment.AppointmentEndWhole = end;
                appointment.CommonStart = start;
                appointment.CommonEnd = end;
                appointment.AppointmentDuration = (int)Math.Max(0, Math.Round((end - start).TotalMinutes));
                appointment.AppointmentSubType = allDay;

                // the reminder of the first alarm: minutes before the start
                foreach (var alarm in e.Alarms)
                {
                    double? minutes = null;
                    if (alarm.Trigger.Type == AlarmTriggerType.Duration && alarm.Trigger.Duration != null && alarm.Trigger.Related != AlarmTriggerRelated.End)
                    {
                        minutes = -alarm.Trigger.Duration.Value.TotalMinutes;
                    }
                    else if (alarm.Trigger.DateTime != null)
                    {
                        minutes = (start - ToUtc(alarm.Trigger.DateTime)).TotalMinutes;
                    }

                    if (minutes.HasValue && minutes.Value >= 0)
                    {
                        appointment.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderSet, true);
                        appointment.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta, (int)Math.Round(minutes.Value));
                        appointment.SetTime(PropertySetIdentifier.Common, Constants.PidLidReminderTime, start);
                        appointment.SetTime(PropertySetIdentifier.Common, Constants.PidLidReminderSignalTime, start.AddMinutes(-minutes.Value));
                        break;
                    }
                }
            }

            // 0 free, 1 tentative, 2 busy, 3 out of office
            if (e.Transparency == Transparency.Transparent)
            {
                appointment.BusyStatus = 0;
            }
            else if (e.Status == EventStatus.Tentative)
            {
                appointment.BusyStatus = 1;
            }
            else
            {
                appointment.BusyStatus = 2;
            }

            if (e.Classification == Classification.Private)
            {
                appointment.Sensitivity = 2;
            }
            else if (e.Classification == Classification.Confidential)
            {
                appointment.Sensitivity = 3;
            }

            if (e.Categories.Count > 0)
            {
                var keywords = new string[e.Categories.Count];
                for (int i = 0; i < keywords.Length; i++) keywords[i] = e.Categories[i];
                appointment.Keywords = keywords;
            }

            if (e.Organizer != null)
            {
                appointment.SenderEmailAddress = StripMailto(e.Organizer.Email);
                appointment.SenderAddressType = "SMTP";
                appointment.SenderSmtpAddress = StripMailto(e.Organizer.Email);
                appointment.SenderName = string.IsNullOrEmpty(e.Organizer.CommonName) ? StripMailto(e.Organizer.Email) : e.Organizer.CommonName;
            }

            var to = new List<string>();
            var cc = new List<string>();
            foreach (var attendee in e.Attendees)
            {
                string address = StripMailto(attendee.Email);
                if (string.IsNullOrEmpty(address))
                {
                    continue;
                }

                string name = string.IsNullOrEmpty(attendee.CommonName) ? address : attendee.CommonName;
                int type = attendee.Role == ParticipationRole.OptionalParticipant ? 2 : (attendee.Role == ParticipationRole.NonParticipant ? 3 : 1);
                var recipient = new MapiRecipient();
                recipient.EmailAddress = address;
                recipient.DisplayName = name;
                recipient.AddressType = "SMTP";
                recipient.RecipientType = type;
                recipient.ObjectType = 6;
                recipient.DisplayType = 0;
                appointment.Recipients.Add(recipient);
                (type == 2 ? cc : to).Add(name);
            }

            if (to.Count > 0)
            {
                appointment.ToAttendeesString = string.Join("; ", to);
            }

            if (cc.Count > 0)
            {
                appointment.CcAttendeesString = string.Join("; ", cc);
            }

            return appointment;
        }

        /// <summary>The zone of the times of an event: null for UTC, the zone of the TZID, else the zone of this computer.</summary>
        private static RecurrenceConverter.ZoneRule ZoneOf(CalendarEvent e, DRIT.Mail.Rfc.ICal.Calendar calendar)
        {
            ICalDateTime start = e.Start;
            if (start.IsUtc || start.IsDateOnly)
            {
                return null;
            }

            int year = start.Value.Year;
            if (!string.IsNullOrEmpty(start.TimeZoneId))
            {
                if (calendar != null)
                {
                    foreach (VTimeZone definition in calendar.TimeZones)
                    {
                        if (string.Equals(definition.TimeZoneId, start.TimeZoneId, StringComparison.Ordinal))
                        {
                            var fromDefinition = RecurrenceConverter.FromVTimeZone(definition, year);
                            if (fromDefinition != null)
                            {
                                return fromDefinition;
                            }
                        }
                    }
                }

                try
                {
                    return RecurrenceConverter.FromTimeZoneInfo(TimeZoneInfo.FindSystemTimeZoneById(start.TimeZoneId), start.Value);
                }
                catch (Exception)
                {
                    // a zone name that this system does not know
                }
            }

            return RecurrenceConverter.FromTimeZoneInfo(TimeZoneInfo.Local, start.Value);
        }

        private static DateTime ToUtc(ICalDateTime value)
        {
            if (value.IsDateOnly)
            {
                return DateTime.SpecifyKind(value.Value.Date, DateTimeKind.Utc);
            }

            if (value.IsUtc)
            {
                return DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
            }

            TimeZoneInfo zone = null;
            if (!string.IsNullOrEmpty(value.TimeZoneId))
            {
                try
                {
                    zone = TimeZoneInfo.FindSystemTimeZoneById(value.TimeZoneId);
                }
                catch (Exception)
                {
                    // an unknown zone name: the time is taken as a local time
                }
            }

            return value.AsDateTimeOffset(zone).UtcDateTime;
        }

        private static DateTime? AsUtc(DateTime? value)
        {
            if (!value.HasValue)
            {
                return null;
            }

            return value.Value.Kind == DateTimeKind.Local
                ? value.Value.ToUniversalTime()
                : DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);
        }

        private static string SmtpAddress(string address, string smtp, string addressType)
        {
            if (!string.IsNullOrEmpty(smtp) && smtp.IndexOf('@') > 0)
            {
                return smtp;
            }

            if (!string.IsNullOrEmpty(address) && address.IndexOf('@') > 0
                && (string.IsNullOrEmpty(addressType) || string.Equals(addressType, "SMTP", StringComparison.OrdinalIgnoreCase)))
            {
                return address;
            }

            return null;
        }

        private static string StripMailto(string value)
        {
            if (value != null && value.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            {
                return value.Substring(7);
            }

            return value;
        }

        private static string ToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("X2", CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }

        #endregion

        #region Contacts

        internal static VCard ContactToVCard(MapiContact contact)
        {
            var builder = new VCardBuilder();

            string displayName = contact.DisplayName;
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = JoinNonEmpty(" ", contact.GivenName, contact.MiddleName, contact.Surname);
            }

            builder.FormattedName(displayName ?? string.Empty);
            if (!string.IsNullOrEmpty(contact.GivenName) || !string.IsNullOrEmpty(contact.Surname)
                || !string.IsNullOrEmpty(contact.MiddleName))
            {
                builder.Name(contact.Surname, contact.GivenName, contact.MiddleName, contact.DisplayNamePrefix, contact.Generation);
            }

            if (!string.IsNullOrEmpty(contact.Nickname))
            {
                builder.Nicknames(contact.Nickname);
            }

            if (!string.IsNullOrEmpty(contact.CompanyName) || !string.IsNullOrEmpty(contact.DepartmentName))
            {
                builder.Organization(contact.CompanyName);
                if (!string.IsNullOrEmpty(contact.DepartmentName))
                {
                    builder.OrganizationalUnits(contact.DepartmentName);
                }
            }

            // the photo of the contact is an attachment that is marked as the contact photo
            if (contact.Attachments != null)
            {
                foreach (var attachment in contact.Attachments)
                {
                    byte[] image = attachment.AttachDataBinary;
                    if (attachment.AttachmentContactPhoto == true && image != null && image.Length > 0)
                    {
                        builder.Photo(image, ImageMediaType(image, attachment.AttachMimeTag));
                        break;
                    }
                }
            }

            if (!string.IsNullOrEmpty(contact.Title))
            {
                builder.Title(contact.Title);
            }

            if (contact.Birthday.HasValue)
            {
                builder.Birthday(contact.Birthday.Value);
            }

            var seenNumbers = new HashSet<string>(StringComparer.Ordinal);
            void Phone(string number, params VCardPhoneType[] types)
            {
                if (!string.IsNullOrWhiteSpace(number) && seenNumbers.Add(number))
                {
                    builder.PhoneNumber(number, types);
                }
            }

            Phone(contact.BusinessTelephoneNumber, VCardPhoneType.Work, VCardPhoneType.Voice);
            Phone(contact.Business2TelephoneNumber, VCardPhoneType.Work, VCardPhoneType.Voice);
            Phone(contact.CompanyMainTelephoneNumber, VCardPhoneType.Work, VCardPhoneType.Voice);
            Phone(contact.HomeTelephoneNumber, VCardPhoneType.Home, VCardPhoneType.Voice);
            Phone(contact.Home2TelephoneNumber, VCardPhoneType.Home, VCardPhoneType.Voice);
            Phone(contact.MobileTelephoneNumber, VCardPhoneType.Cell);
            Phone(contact.PagerTelephoneNumber, VCardPhoneType.Pager);
            Phone(contact.CarTelephoneNumber, VCardPhoneType.Car);
            Phone(contact.BusinessFaxNumber, VCardPhoneType.Work, VCardPhoneType.Fax);
            Phone(contact.HomeFaxNumber, VCardPhoneType.Home, VCardPhoneType.Fax);
            Phone(contact.PrimaryFaxNumber, VCardPhoneType.Fax);
            Phone(contact.IsdnNumber, VCardPhoneType.ISDN);
            Phone(contact.AssistantTelephoneNumber, VCardPhoneType.Voice);
            Phone(contact.OtherTelephoneNumber, VCardPhoneType.Voice);
            Phone(contact.PrimaryTelephoneNumber, VCardPhoneType.Voice);

            var seenEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string email in new[]
            {
                SmtpOnly(contact.Email1EmailAddress, contact.Email1AddressType),
                SmtpOnly(contact.Email2EmailAddress, contact.Email2AddressType),
                SmtpOnly(contact.Email3EmailAddress, contact.Email3AddressType),
            })
            {
                if (email != null && seenEmails.Add(email))
                {
                    builder.Email(email, VCardEmailType.Internet);
                }
            }

            AddAddress(builder, VCardAddressType.Work, contact.WorkAddressStreet, contact.WorkAddressCity, contact.WorkAddressState, contact.WorkAddressPostalCode, contact.WorkAddressCountry, contact.WorkAddressPostOfficeBox);
            AddAddress(builder, VCardAddressType.Home, contact.HomeAddressStreet, contact.HomeAddressCity, contact.HomeAddressStateOrProvince, contact.HomeAddressPostalCode, contact.HomeAddressCountry, contact.HomeAddressPostOfficeBox);
            AddAddress(builder, null, contact.OtherAddressStreet, contact.OtherAddressCity, contact.OtherAddressStateOrProvince, contact.OtherAddressPostalCode, contact.OtherAddressCountry, contact.OtherAddressPostOfficeBox);

            string url = !string.IsNullOrEmpty(contact.BusinessHomePage) ? contact.BusinessHomePage : contact.PersonalHomePage;
            if (!string.IsNullOrEmpty(url))
            {
                builder.Url(url);
            }

            if (!string.IsNullOrEmpty(contact.Body))
            {
                builder.Note(contact.Body);
            }

            string[] keywords = contact.Keywords;
            if (keywords != null && keywords.Length > 0)
            {
                builder.Categories(keywords);
            }

            return builder.Build();
        }

        internal static MapiContact VCardToContact(VCard vcard)
        {
            var contact = new MapiContact();
            contact.MessageClass = "IPM.Contact";

            if (vcard.Name != null)
            {
                if (!string.IsNullOrEmpty(vcard.Name.GivenName)) contact.GivenName = vcard.Name.GivenName;
                if (!string.IsNullOrEmpty(vcard.Name.FamilyName)) contact.Surname = vcard.Name.FamilyName;
                if (!string.IsNullOrEmpty(vcard.Name.AdditionalNames)) contact.MiddleName = vcard.Name.AdditionalNames;
                if (!string.IsNullOrEmpty(vcard.Name.HonorificPrefixes)) contact.DisplayNamePrefix = vcard.Name.HonorificPrefixes;
                if (!string.IsNullOrEmpty(vcard.Name.HonorificSuffixes)) contact.Generation = vcard.Name.HonorificSuffixes;
            }

            string displayName = vcard.FormattedName;
            if (string.IsNullOrWhiteSpace(displayName) && vcard.Name != null)
            {
                displayName = JoinNonEmpty(" ", vcard.Name.GivenName, vcard.Name.AdditionalNames, vcard.Name.FamilyName);
            }

            if (!string.IsNullOrEmpty(displayName))
            {
                contact.DisplayName = displayName;
            }

            if (vcard.Nicknames.Count > 0) contact.Nickname = vcard.Nicknames[0];
            if (!string.IsNullOrEmpty(vcard.Organization)) contact.CompanyName = vcard.Organization;
            if (vcard.OrganizationalUnits.Count > 0) contact.DepartmentName = vcard.OrganizationalUnits[0];
            if (!string.IsNullOrEmpty(vcard.Title)) contact.Title = vcard.Title;
            if (!string.IsNullOrEmpty(vcard.Note)) contact.Body = vcard.Note;
            if (!string.IsNullOrEmpty(vcard.Url)) contact.PersonalHomePage = vcard.Url;
            if (vcard.Birthday.HasValue) contact.Birthday = DateTime.SpecifyKind(vcard.Birthday.Value, DateTimeKind.Utc);
            if (vcard.Categories.Count > 0)
            {
                var keywords = new string[vcard.Categories.Count];
                for (int i = 0; i < keywords.Length; i++) keywords[i] = vcard.Categories[i];
                contact.Keywords = keywords;
            }

            if (vcard.Photo != null && vcard.Photo.Length > 0)
            {
                string mediaType = ImageMediaType(vcard.Photo, vcard.PhotoMediaType);
                var photo = new MapiAttachment();
                photo.AttachMethod = 1;
                photo.AttachLongFilename = "ContactPhoto" + ImageExtension(mediaType);
                photo.AttachFilename = "ContactPh" + ImageExtension(mediaType);
                photo.AttachExtension = ImageExtension(mediaType);
                photo.AttachMimeTag = mediaType;
                photo.AttachmentContactPhoto = true;
                photo.AttachmentHidden = true;
                photo.AttachDataBinary = vcard.Photo;
                contact.Attachments.Add(photo);
            }

            ImportPhones(contact, vcard);
            ImportEmails(contact, vcard);
            ImportAddresses(contact, vcard);
            return contact;
        }

        /// <summary>The media type of an image: from its first bytes, else from the declared type.</summary>
        private static string ImageMediaType(byte[] image, string declared)
        {
            if (image.Length > 3 && image[0] == 0xFF && image[1] == 0xD8)
            {
                return "image/jpeg";
            }

            if (image.Length > 7 && image[0] == 0x89 && image[1] == 0x50 && image[2] == 0x4E && image[3] == 0x47)
            {
                return "image/png";
            }

            if (image.Length > 3 && image[0] == 0x47 && image[1] == 0x49 && image[2] == 0x46)
            {
                return "image/gif";
            }

            if (!string.IsNullOrEmpty(declared))
            {
                return declared.IndexOf('/') >= 0 ? declared : "image/" + declared.ToLowerInvariant();
            }

            return "image/jpeg";
        }

        private static string ImageExtension(string mediaType)
        {
            switch (mediaType.ToLowerInvariant())
            {
                case "image/png": return ".png";
                case "image/gif": return ".gif";
                case "image/bmp": return ".bmp";
                default: return ".jpg";
            }
        }

        private static void ImportEmails(MapiContact contact, VCard vcard)
        {
            int slot = 0;
            foreach (var email in vcard.Emails)
            {
                if (string.IsNullOrWhiteSpace(email.Address) || slot >= 3)
                {
                    continue;
                }

                string display = string.IsNullOrEmpty(contact.DisplayName) ? email.Address : contact.DisplayName;
                switch (slot)
                {
                    case 0:
                        contact.Email1AddressType = "SMTP";
                        contact.Email1EmailAddress = email.Address;
                        contact.Email1DisplayName = display + " (" + email.Address + ")";
                        break;
                    case 1:
                        contact.Email2AddressType = "SMTP";
                        contact.Email2EmailAddress = email.Address;
                        contact.Email2DisplayName = display + " (" + email.Address + ")";
                        break;
                    default:
                        contact.Email3AddressType = "SMTP";
                        contact.Email3EmailAddress = email.Address;
                        contact.Email3DisplayName = display + " (" + email.Address + ")";
                        break;
                }

                slot++;
            }
        }

        private static void ImportPhones(MapiContact contact, VCard vcard)
        {
            foreach (var phone in vcard.PhoneNumbers)
            {
                string number = phone.Number;
                if (string.IsNullOrWhiteSpace(number))
                {
                    continue;
                }

                bool work = phone.Types.Contains(VCardPhoneType.Work);
                bool home = phone.Types.Contains(VCardPhoneType.Home);
                if (phone.Types.Contains(VCardPhoneType.Fax))
                {
                    if (home && contact.HomeFaxNumber == null) contact.HomeFaxNumber = number;
                    else if (contact.BusinessFaxNumber == null && !home) contact.BusinessFaxNumber = number;
                    else if (contact.PrimaryFaxNumber == null) contact.PrimaryFaxNumber = number;
                }
                else if (phone.Types.Contains(VCardPhoneType.Cell))
                {
                    if (contact.MobileTelephoneNumber == null) contact.MobileTelephoneNumber = number;
                    else if (contact.OtherTelephoneNumber == null) contact.OtherTelephoneNumber = number;
                }
                else if (phone.Types.Contains(VCardPhoneType.Pager))
                {
                    if (contact.PagerTelephoneNumber == null) contact.PagerTelephoneNumber = number;
                    else if (contact.OtherTelephoneNumber == null) contact.OtherTelephoneNumber = number;
                }
                else if (phone.Types.Contains(VCardPhoneType.Car))
                {
                    if (contact.CarTelephoneNumber == null) contact.CarTelephoneNumber = number;
                    else if (contact.OtherTelephoneNumber == null) contact.OtherTelephoneNumber = number;
                }
                else if (phone.Types.Contains(VCardPhoneType.ISDN))
                {
                    if (contact.IsdnNumber == null) contact.IsdnNumber = number;
                    else if (contact.OtherTelephoneNumber == null) contact.OtherTelephoneNumber = number;
                }
                else if (work)
                {
                    if (contact.BusinessTelephoneNumber == null) contact.BusinessTelephoneNumber = number;
                    else if (contact.Business2TelephoneNumber == null) contact.Business2TelephoneNumber = number;
                    else if (contact.OtherTelephoneNumber == null) contact.OtherTelephoneNumber = number;
                }
                else if (home)
                {
                    if (contact.HomeTelephoneNumber == null) contact.HomeTelephoneNumber = number;
                    else if (contact.Home2TelephoneNumber == null) contact.Home2TelephoneNumber = number;
                    else if (contact.OtherTelephoneNumber == null) contact.OtherTelephoneNumber = number;
                }
                else
                {
                    if (contact.OtherTelephoneNumber == null) contact.OtherTelephoneNumber = number;
                    else if (contact.PrimaryTelephoneNumber == null) contact.PrimaryTelephoneNumber = number;
                }
            }
        }

        private static void ImportAddresses(MapiContact contact, VCard vcard)
        {
            bool work = false, home = false, other = false;
            foreach (var address in vcard.Addresses)
            {
                string street = JoinNonEmpty("\n", address.ExtendedAddress, address.Street);
                if (address.Types.Contains(VCardAddressType.Work) && !work)
                {
                    work = true;
                    contact.WorkAddressStreet = street;
                    contact.WorkAddressCity = address.Locality;
                    contact.WorkAddressState = address.Region;
                    contact.WorkAddressPostalCode = address.PostalCode;
                    contact.WorkAddressCountry = address.Country;
                    contact.WorkAddressPostOfficeBox = address.PostOfficeBox;
                }
                else if (address.Types.Contains(VCardAddressType.Home) && !home)
                {
                    home = true;
                    contact.HomeAddressStreet = street;
                    contact.HomeAddressCity = address.Locality;
                    contact.HomeAddressStateOrProvince = address.Region;
                    contact.HomeAddressPostalCode = address.PostalCode;
                    contact.HomeAddressCountry = address.Country;
                    contact.HomeAddressPostOfficeBox = address.PostOfficeBox;
                }
                else if (!other)
                {
                    other = true;
                    contact.OtherAddressStreet = street;
                    contact.OtherAddressCity = address.Locality;
                    contact.OtherAddressStateOrProvince = address.Region;
                    contact.OtherAddressPostalCode = address.PostalCode;
                    contact.OtherAddressCountry = address.Country;
                    contact.OtherAddressPostOfficeBox = address.PostOfficeBox;
                }
            }
        }

        private static void AddAddress(VCardBuilder builder, VCardAddressType? type, string street, string city, string region, string postalCode, string country, string postOfficeBox)
        {
            if (string.IsNullOrEmpty(street) && string.IsNullOrEmpty(city) && string.IsNullOrEmpty(region)
                && string.IsNullOrEmpty(postalCode) && string.IsNullOrEmpty(country) && string.IsNullOrEmpty(postOfficeBox))
            {
                return;
            }

            builder.Address(a =>
            {
                a.PostOfficeBox(postOfficeBox).Street(street).Locality(city).Region(region).PostalCode(postalCode).Country(country);
                if (type.HasValue)
                {
                    a.Types(type.Value);
                }
            });
        }

        private static string SmtpOnly(string address, string addressType)
        {
            if (string.IsNullOrWhiteSpace(address) || address.IndexOf('@') <= 0)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(addressType) && !string.Equals(addressType, "SMTP", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return address.Trim();
        }

        private static string JoinNonEmpty(string separator, params string[] values)
        {
            var parts = new List<string>();
            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    parts.Add(value.Trim());
                }
            }

            return parts.Count == 0 ? null : string.Join(separator, parts);
        }

        #endregion
    }
}
