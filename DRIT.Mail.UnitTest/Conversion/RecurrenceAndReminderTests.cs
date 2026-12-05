namespace DRIT.Mail.UnitTest.Conversion
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using Calendar = DRIT.Mail.Rfc.ICal.Calendar;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Algorithms;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    using DRIT.Mail.Rfc.ICal;
    using DRIT.Mail.Rfc.Mime;
    using DRIT.Mail.Rfc.VCard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The recurrence of appointments between iCalendar and the binary recurrence of MAPI, the reminders of an
    ///     appointment, the photo and departments of a contact and the RTF-only bodies.
    /// </summary>
    [TestClass]
    public class RecurrenceAndReminderTests
    {
        // The rules, the start of the series and the first instances of the series as python-dateutil (an independent
        // implementation of RFC 5545) gives them.
        private static readonly object[][] DateutilCases =
        {
            new object[] { "FREQ=DAILY;INTERVAL=3;COUNT=6", "20250101T100000", "20250101T100000,20250104T100000,20250107T100000,20250110T100000,20250113T100000,20250116T100000" },
            new object[] { "FREQ=DAILY;BYDAY=MO,TU,WE,TH,FR;COUNT=10", "20250101T100000", "20250101T100000,20250102T100000,20250103T100000,20250106T100000,20250107T100000,20250108T100000,20250109T100000,20250110T100000,20250113T100000,20250114T100000" },
            new object[] { "FREQ=WEEKLY;BYDAY=TU;COUNT=5", "20250107T100000", "20250107T100000,20250114T100000,20250121T100000,20250128T100000,20250204T100000" },
            new object[] { "FREQ=WEEKLY;INTERVAL=2;BYDAY=MO,WE,FR;COUNT=8", "20250106T100000", "20250106T100000,20250108T100000,20250110T100000,20250120T100000,20250122T100000,20250124T100000,20250203T100000,20250205T100000" },
            new object[] { "FREQ=WEEKLY;INTERVAL=2;BYDAY=SU,TU;WKST=SU;COUNT=6", "20250105T100000", "20250105T100000,20250107T100000,20250119T100000,20250121T100000,20250202T100000,20250204T100000" },
            new object[] { "FREQ=MONTHLY;BYMONTHDAY=15;COUNT=6", "20250115T100000", "20250115T100000,20250215T100000,20250315T100000,20250415T100000,20250515T100000,20250615T100000" },
            new object[] { "FREQ=MONTHLY;INTERVAL=2;BYMONTHDAY=10;COUNT=5", "20250110T100000", "20250110T100000,20250310T100000,20250510T100000,20250710T100000,20250910T100000" },
            new object[] { "FREQ=MONTHLY;BYMONTHDAY=-1;COUNT=6", "20250131T100000", "20250131T100000,20250228T100000,20250331T100000,20250430T100000,20250531T100000,20250630T100000" },
            new object[] { "FREQ=MONTHLY;BYDAY=2TU;COUNT=6", "20250114T100000", "20250114T100000,20250211T100000,20250311T100000,20250408T100000,20250513T100000,20250610T100000" },
            new object[] { "FREQ=MONTHLY;BYDAY=-1FR;COUNT=6", "20250131T100000", "20250131T100000,20250228T100000,20250328T100000,20250425T100000,20250530T100000,20250627T100000" },
            new object[] { "FREQ=MONTHLY;BYDAY=MO,TU,WE,TH,FR;BYSETPOS=1;COUNT=6", "20250101T100000", "20250101T100000,20250203T100000,20250303T100000,20250401T100000,20250501T100000,20250602T100000" },
            new object[] { "FREQ=YEARLY;BYMONTH=3;BYMONTHDAY=15;COUNT=4", "20250315T100000", "20250315T100000,20260315T100000,20270315T100000,20280315T100000" },
            new object[] { "FREQ=YEARLY;INTERVAL=2;BYMONTH=6;BYDAY=1MO;COUNT=4", "20250602T100000", "20250602T100000,20270607T100000,20290604T100000,20310602T100000" },
            new object[] { "FREQ=YEARLY;BYMONTH=11;BYDAY=-1TH;COUNT=4", "20251127T100000", "20251127T100000,20261126T100000,20271125T100000,20281130T100000" },
            new object[] { "FREQ=WEEKLY;BYDAY=FR;UNTIL=20250228T100000", "20250103T100000", "20250103T100000,20250110T100000,20250117T100000,20250124T100000,20250131T100000,20250207T100000,20250214T100000,20250221T100000,20250228T100000" },
            new object[] { "FREQ=DAILY", "20250101T100000", "20250101T100000,20250102T100000,20250103T100000,20250104T100000,20250105T100000,20250106T100000,20250107T100000,20250108T100000,20250109T100000,20250110T100000,20250111T100000,20250112T100000" },
            new object[] { "FREQ=MONTHLY;BYDAY=SA,SU;BYSETPOS=-1;COUNT=5", "20250126T100000", "20250126T100000,20250223T100000,20250330T100000,20250427T100000,20250531T100000" },
        };

        private static Calendar CalendarOf(string text)
        {
            return Calendar.Load(new MemoryStream(Encoding.UTF8.GetBytes(text)));
        }

        private static string Ics(string rule, string start, string end, string extra = "", string zoneDefinition = "", string startParameter = "")
        {
            return "BEGIN:VCALENDAR\r\nVERSION:2.0\r\nPRODID:-//test//EN\r\n" + zoneDefinition +
                   "BEGIN:VEVENT\r\nUID:series-1@example.com\r\nDTSTAMP:20250101T000000Z\r\nDTSTART" + startParameter + ":" + start + "\r\nDTEND" + startParameter + ":" + end +
                   "\r\nSUMMARY:Series\r\n" + (rule == null ? string.Empty : "RRULE:" + rule + "\r\n") + extra + "END:VEVENT\r\nEND:VCALENDAR\r\n";
        }

        private static string Format(DateTime value)
        {
            return value.ToString("yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture);
        }

        private const string Budapest =
            "BEGIN:VTIMEZONE\r\nTZID:Central Europe Standard Time\r\n" +
            "BEGIN:STANDARD\r\nDTSTART:16011028T030000\r\nRRULE:FREQ=YEARLY;BYDAY=-1SU;BYMONTH=10\r\nTZOFFSETFROM:+0200\r\nTZOFFSETTO:+0100\r\nEND:STANDARD\r\n" +
            "BEGIN:DAYLIGHT\r\nDTSTART:16010325T020000\r\nRRULE:FREQ=YEARLY;BYDAY=-1SU;BYMONTH=3\r\nTZOFFSETFROM:+0100\r\nTZOFFSETTO:+0200\r\nEND:DAYLIGHT\r\nEND:VTIMEZONE\r\n";

        private static string CalendarText(MapiAppointment appointment)
        {
            using (var stream = new MemoryStream())
            {
                CalendarContactConverter.AppointmentsToCalendar(new[] { appointment }).Write(stream);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        // ------------------------------------------------------------------ the rules of iCalendar

        [TestMethod]
        public void Rule_BecomesARecurrenceWhoseInstancesAreThoseOfTheRule()
        {
            var failures = new List<string>();
            foreach (object[] row in DateutilCases)
            {
                string rule = (string)row[0];
                string start = (string)row[1];
                string[] expected = ((string)row[2]).Split(',');
                DateTime startTime = DateTime.ParseExact(start, "yyyyMMdd'T'HHmmss", CultureInfo.InvariantCulture);
                string icsRule = Regex.Replace(rule, "UNTIL=(\\d{8}T\\d{6})$", "UNTIL=$1Z");
                bool finite = rule.Contains("COUNT") || rule.Contains("UNTIL");

                var appointments = CalendarContactConverter.EventsToAppointments(CalendarOf(Ics(icsRule, start + "Z", Format(startTime.AddHours(1)) + "Z")), new List<string>());
                var appointment = appointments.Single();
                if (appointment.Recurring != true || appointment.AppointmentRecur == null)
                {
                    failures.Add(rule + ": no recurrence");
                    continue;
                }

                // the dates of the binary recurrence (the semantics of MS-OXOCAL)
                var blob = new AppointmentRecurrencePattern(appointment.AppointmentRecur);
                string[] fromBlob = RecurrenceConverter.Occurrences(blob.RecurrencePattern, expected.Length)
                    .Select(d => Format(d.AddMinutes(blob.StartTimeOffset))).ToArray();
                if (!fromBlob.SequenceEqual(expected.Take(fromBlob.Length)) || (fromBlob.Length < expected.Length && !finite))
                {
                    failures.Add(rule + ": blob " + string.Join(",", fromBlob) + " expected " + string.Join(",", expected));
                }

                // and back to iCalendar
                var back = CalendarContactConverter.AppointmentToEvent(appointment);
                string[] fromRule = back.GetOccurrences(null, null, expected.Length).Select(d => Format(d.Value)).ToArray();
                if (!fromRule.SequenceEqual(expected.Take(fromRule.Length)) || (fromRule.Length < expected.Length && !finite))
                {
                    failures.Add(rule + ": exported " + back.RecurrenceRule + " gives " + string.Join(",", fromRule) + " expected " + string.Join(",", expected));
                }
            }

            Assert.AreEqual(0, failures.Count, string.Join("\n", failures));
        }

        [TestMethod]
        public void RuleThatTheRecurrenceCannotHold_IsOneAppointmentWithAWarning()
        {
            var warnings = new List<string>();

            var appointments = CalendarContactConverter.EventsToAppointments(
                CalendarOf(Ics("FREQ=DAILY;BYHOUR=9,17;COUNT=4", "20250101T100000Z", "20250101T110000Z")), warnings);

            var appointment = appointments.Single();
            Assert.IsNull(appointment.AppointmentRecur);
            Assert.AreEqual(1, warnings.Count);
            StringAssert.Contains(warnings[0], "BYHOUR");
            StringAssert.Contains(warnings[0], "Series");
        }

        [TestMethod]
        public void RuleWithAdditionalDates_IsImportedWithAWarning()
        {
            var warnings = new List<string>();

            CalendarContactConverter.EventsToAppointments(
                CalendarOf(Ics("FREQ=WEEKLY;BYDAY=MO;COUNT=3", "20250106T100000Z", "20250106T110000Z", "RDATE:20250115T100000Z\r\n")), warnings);

            Assert.IsTrue(warnings.Any(w => w.Contains("RDATE")));
        }

        // ------------------------------------------------------------------ the time zone of the series

        [TestMethod]
        public void SeriesInAZone_KeepsTheLocalTimeThroughDaylightSavingTime()
        {
            // 14:00 in Central Europe on Tuesdays from the first of March 2016 (winter time) into April (summer time)
            string text = Ics("FREQ=WEEKLY;COUNT=10;BYDAY=TU", "20160301T140000", "20160301T143000", string.Empty, Budapest, ";TZID=Central Europe Standard Time");

            var appointment = CalendarContactConverter.EventsToAppointments(CalendarOf(text)).Single();

            Assert.AreEqual(new DateTime(2016, 3, 1, 13, 0, 0), appointment.AppointmentStartWhole.Value, "the first instance is 13:00 UTC in winter");
            Assert.AreEqual(new DateTime(2016, 3, 1, 13, 30, 0), appointment.AppointmentEndWhole.Value);
            Assert.AreEqual(30, appointment.AppointmentDuration);
            var zone = RecurrenceConverter.ReadZone(appointment.TimeZoneStruct);
            Assert.AreEqual(-60, zone.Bias);
            Assert.AreEqual(-60, zone.DaylightBias);
            Assert.AreEqual(10, zone.StandardDate.Month);
            Assert.AreEqual(3, zone.DaylightDate.Month);

            var back = CalendarContactConverter.AppointmentToEventExport(appointment);
            Assert.AreEqual("Central Europe Standard Time", back.Event.Start.TimeZoneId);
            Assert.AreEqual(new DateTime(2016, 3, 1, 14, 0, 0), back.Event.Start.Value, "the local time");
            Assert.IsNotNull(back.Zone, "the zone is defined in the calendar");
            var occurrences = back.Event.GetOccurrences(null, null, 20);
            Assert.AreEqual(10, occurrences.Count);
            Assert.IsTrue(occurrences.All(o => o.Value.Hour == 14), "every instance is at 14:00 local time");

            string output = CalendarText(appointment);
            StringAssert.Contains(output, "TZID:Central Europe Standard Time");
            StringAssert.Contains(output, "DTSTART;TZID=Central Europe Standard Time:20160301T140000");
            StringAssert.Contains(output, "RRULE:FREQ=WEEKLY;COUNT=10;BYDAY=TU");
        }

        // ------------------------------------------------------------------ exceptions of a series

        [TestMethod]
        public void SeriesWithExcludedAndReplacedInstances_HasThemDeletedAndTheReplacementAsAnAppointment()
        {
            string events =
                "BEGIN:VEVENT\r\nUID:series-1@example.com\r\nDTSTAMP:20250101T000000Z\r\nRECURRENCE-ID:20250113T100000Z\r\nDTSTART:20250114T150000Z\r\nDTEND:20250114T160000Z\r\nSUMMARY:Moved\r\nEND:VEVENT\r\n";
            string text = Ics("FREQ=WEEKLY;BYDAY=MO;COUNT=5", "20250106T100000Z", "20250106T110000Z", "EXDATE:20250120T100000Z,20250127T100000Z\r\n")
                .Replace("END:VCALENDAR", events + "END:VCALENDAR");

            var appointments = CalendarContactConverter.EventsToAppointments(CalendarOf(text));

            Assert.AreEqual(2, appointments.Count);
            var series = appointments.Single(a => a.Recurring == true);
            var blob = new AppointmentRecurrencePattern(series.AppointmentRecur);
            Assert.AreEqual(3, blob.RecurrencePattern.DeletedInstanceDates.Count, "two EXDATE values and the replaced instance");
            var moved = appointments.Single(a => a.Subject == "Moved");
            Assert.AreNotEqual(true, moved.Recurring);
            Assert.AreEqual(new DateTime(2025, 1, 14, 15, 0, 0), moved.AppointmentStartWhole.Value);

            // the exported series has the three instances as EXDATE
            var exported = CalendarOf(CalendarText(series)).Events.Single();
            Assert.AreEqual(3, exported.ExceptionDates.Count);
        }

        [TestMethod]
        public void ExceptionsOfARecurrenceBlob_AreChangedInstancesOfTheExportedSeries()
        {
            var series = CalendarContactConverter.EventsToAppointments(
                CalendarOf(Ics("FREQ=WEEKLY;BYDAY=MO;COUNT=4", "20250106T100000Z", "20250106T110000Z"))).Single();
            var blob = new AppointmentRecurrencePattern(series.AppointmentRecur);
            var pattern = blob.RecurrencePattern;
            var epoch = new DateTime(1601, 1, 1);
            uint original = (uint)(new DateTime(2025, 1, 13, 10, 0, 0) - epoch).TotalMinutes;
            uint moved = (uint)(new DateTime(2025, 1, 14, 15, 0, 0) - epoch).TotalMinutes;
            pattern.DeletedInstanceDates.Add((uint)(new DateTime(2025, 1, 13) - epoch).TotalMinutes);
            pattern.DeletedInstanceCount = 1;
            pattern.ModifiedInstanceDates.Add((uint)(new DateTime(2025, 1, 14) - epoch).TotalMinutes);
            pattern.ModifiedInstanceCount = 1;
            var info = new ExceptionInfo();
            info.StartDateTime = moved;
            info.EndDateTime = moved + 60;
            info.OriginalStartDate = original;
            info.OverrideFlags = OverrideFlags.ARO_SUBJECT;
            info.Subject = "Moved";
            info.SubjectLength2 = 5;
            info.SubjectLength = 6;
            blob.ExceptionInfo.Add(info);
            blob.ExceptionCount = 1;
            blob.ExtendedException.Add(new ExtendedException { WideCharSubject = "Moved", WideCharSubjectLength = 5, StartDateTime = moved, EndDateTime = moved + 60, OriginalStartDate = original });
            series.AppointmentRecur = blob.ToByteArray();

            var calendar = CalendarOf(CalendarText(series));

            Assert.AreEqual(2, calendar.Events.Count);
            var master = calendar.Events.Single(e => e.RecurrenceId == null);
            var changed = calendar.Events.Single(e => e.RecurrenceId != null);
            Assert.AreEqual(0, master.ExceptionDates.Count, "the replaced instance is not an excluded one");
            Assert.AreEqual(new DateTime(2025, 1, 13, 10, 0, 0), changed.RecurrenceId.Value);
            Assert.AreEqual(new DateTime(2025, 1, 14, 15, 0, 0), changed.Start.Value);
            Assert.AreEqual("Moved", changed.Summary);
            Assert.AreEqual(master.Uid, changed.Uid);
        }

        // ------------------------------------------------------------------ reminders

        [TestMethod]
        public void Alarm_IsTheReminderOfTheAppointmentAndBack()
        {
            string alarm = "BEGIN:VALARM\r\nTRIGGER:-PT15M\r\nACTION:DISPLAY\r\nDESCRIPTION:Reminder\r\nEND:VALARM\r\n";

            var appointment = CalendarContactConverter.EventsToAppointments(
                CalendarOf(Ics(null, "20250106T100000Z", "20250106T110000Z", alarm))).Single();

            Assert.AreEqual(true, appointment.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderSet));
            Assert.AreEqual(15, appointment.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta));
            Assert.AreEqual(new DateTime(2025, 1, 6, 9, 45, 0), appointment.GetNullableTime(PropertySetIdentifier.Common, Constants.PidLidReminderSignalTime));

            var back = CalendarOf(CalendarText(appointment)).Events.Single();
            Assert.AreEqual(1, back.Alarms.Count);
            Assert.AreEqual(TimeSpan.FromMinutes(-15), back.Alarms[0].Trigger.Duration.Value);
        }

        [TestMethod]
        public void AbsoluteAlarm_IsTheNumberOfMinutesBeforeTheStart()
        {
            string alarm = "BEGIN:VALARM\r\nTRIGGER;VALUE=DATE-TIME:20250106T083000Z\r\nACTION:DISPLAY\r\nEND:VALARM\r\n";

            var appointment = CalendarContactConverter.EventsToAppointments(
                CalendarOf(Ics(null, "20250106T100000Z", "20250106T110000Z", alarm))).Single();

            Assert.AreEqual(90, appointment.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta));
        }

        // ------------------------------------------------------------------ contacts

        [TestMethod]
        public void Contact_DepartmentAndPhoto_SurviveTheConversionToVcfAndBack()
        {
            byte[] photo = { 0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3, 4, 5 };
            string card = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Ada Lovelace\r\nN:Lovelace;Ada;;;\r\nORG:Analytical Engines;Research\r\nPHOTO;ENCODING=b;TYPE=JPEG:" + Convert.ToBase64String(photo) + "\r\nEND:VCARD\r\n";

            var contact = CalendarContactConverter.VCardToContact(VCard.Load(new MemoryStream(Encoding.UTF8.GetBytes(card))));

            Assert.AreEqual("Analytical Engines", contact.CompanyName);
            Assert.AreEqual("Research", contact.DepartmentName);
            var attachment = contact.Attachments.Single();
            Assert.AreEqual(true, attachment.AttachmentContactPhoto);
            Assert.AreEqual("image/jpeg", attachment.AttachMimeTag);
            CollectionAssert.AreEqual(photo, attachment.AttachDataBinary);

            using (var stream = new MemoryStream())
            {
                CalendarContactConverter.ContactToVCard(contact).Write(stream);
                string text = Encoding.UTF8.GetString(stream.ToArray());
                StringAssert.Contains(text, "ORG:Analytical Engines;Research");
                stream.Position = 0;
                var back = VCard.Load(stream);
                Assert.AreEqual("Analytical Engines", back.Organization);
                CollectionAssert.AreEqual(new[] { "Research" }, back.OrganizationalUnits.ToArray());
                CollectionAssert.AreEqual(photo, back.Photo);
            }
        }

        // ------------------------------------------------------------------ lists of dates

        [TestMethod]
        public void ExdateWithSeveralValues_IsReadAndWrittenWithItsZone()
        {
            string text = Ics("FREQ=DAILY;COUNT=5", "20250101T100000", "20250101T110000", "EXDATE;TZID=Central Europe Standard Time:20250102T100000,20250103T100000\r\n", Budapest, ";TZID=Central Europe Standard Time");

            var calendarEvent = CalendarOf(text).Events.Single();

            Assert.AreEqual(2, calendarEvent.ExceptionDates.Count);
            Assert.AreEqual("Central Europe Standard Time", calendarEvent.ExceptionDates[1].TimeZoneId);

            var calendar = new CalendarBuilder().Event(b => b.Uid("x").Start(calendarEvent.Start).RecurrenceRule(calendarEvent.RecurrenceRule)
                .ExceptionDate(calendarEvent.ExceptionDates[0]).ExceptionDate(calendarEvent.ExceptionDates[1])).Build();
            using (var stream = new MemoryStream())
            {
                calendar.Write(stream);
                string written = Encoding.UTF8.GetString(stream.ToArray());
                StringAssert.Contains(written, "EXDATE;TZID=Central Europe Standard Time:20250102T100000,20250103T100000");
            }
        }

        // ------------------------------------------------------------------ RTF-only messages

        private static MapiMessage RtfOnly(string rtf)
        {
            var message = new MapiEmailMessage();
            message.Subject = "rtf";
            message.RtfCompressed = CLZF.CompressRTF(Encoding.ASCII.GetBytes(rtf));
            return message;
        }

        private static MimeMessage ToMime(MapiMessage message)
        {
            using (var stream = new MemoryStream())
            {
                MailMessageConverter.MapiMessageToEml(message, stream);
                stream.Position = 0;
                return MimeMessage.Load(stream);
            }
        }

        [TestMethod]
        public void MessageWithOnlyRtf_GivesItsTextAsTheBodyOfTheEml()
        {
            var mime = ToMime(RtfOnly("{\\rtf1\\ansi{\\fonttbl{\\f0 Arial;}}\\f0 Hello \\b world\\b0\\par second line}"));

            StringAssert.Contains(mime.TextBody, "Hello world");
            StringAssert.Contains(mime.TextBody, "second line");
            Assert.IsNull(mime.HtmlBody);
            Assert.IsFalse(mime.TextBody.Contains("Arial"));
        }

        [TestMethod]
        public void MessageWithOnlyRtfThatEncapsulatesHtml_GivesTheHtmlAsTheHtmlBodyOfTheEml()
        {
            string rtf = "{\\rtf1\\ansi\\fromhtml1 {\\*\\htmltag64 <p>}\\htmlrtf {\\par }\\htmlrtf0 Hello {\\*\\htmltag84 <b>}\\htmlrtf {\\b }\\htmlrtf0 world{\\*\\htmltag92 </b>}\\htmlrtf {\\b0 }\\htmlrtf0 {\\*\\htmltag72 &amp;}\\htmlrtf {&}\\htmlrtf0 {\\*\\htmltag72 </p>}}";

            var mime = ToMime(RtfOnly(rtf));

            Assert.IsNotNull(mime.HtmlBody);
            StringAssert.Contains(mime.HtmlBody.Replace("\r", string.Empty).Replace("\n", string.Empty), "<p>Hello <b>world</b>&amp;</p>");
        }
    }
}
