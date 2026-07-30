namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class CalendarReaderTests
    {
        [TestMethod]
        public void ParseSimpleEvent()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "DTSTAMP:20260719T120000Z\r\n" +
                          "DTSTART:20260719T140000Z\r\n" +
                          "DTEND:20260719T150000Z\r\n" +
                          "SUMMARY:Test Meeting\r\n" +
                          "DESCRIPTION:A test meeting\r\n" +
                          "LOCATION:Conference Room\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            Assert.IsNotNull(cal);
            Assert.AreEqual("2.0", cal!.Version);
            Assert.AreEqual("-//Test//Test//EN", cal.ProductId);
            Assert.AreEqual(1, cal.Events.Count);

            var ev = cal.Events[0];
            Assert.AreEqual("test-uid@example.com", ev.Uid);
            Assert.IsNotNull(ev.DateTimeStamp);
            Assert.IsNotNull(ev.Start);
            Assert.AreEqual(2026, ev.Start!.Value.Year);
            Assert.AreEqual(14, ev.Start.Value.Hour);
            Assert.IsTrue(ev.Start.IsUtc);
            Assert.IsNotNull(ev.End);
            Assert.AreEqual(15, ev.End!.Value.Hour);
            Assert.AreEqual("Test Meeting", ev.Summary);
            Assert.AreEqual("A test meeting", ev.Description);
            Assert.AreEqual("Conference Room", ev.Location);
        }

        [TestMethod]
        public void ParseAllDayEvent()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "DTSTART;VALUE=DATE:20260719\r\n" +
                          "DTEND;VALUE=DATE:20260720\r\n" +
                          "SUMMARY:All Day Event\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.IsTrue(ev.AllDay);
            Assert.IsTrue(ev.Start!.IsDateOnly);
            Assert.AreEqual(2026, ev.Start.Value.Year);
            Assert.AreEqual(0, ev.Start.Value.Hour);
        }

        [TestMethod]
        public void ParseEventWithTzid()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "DTSTART;TZID=America/New_York:20260719T140000\r\n" +
                          "DTEND;TZID=America/New_York:20260719T150000\r\n" +
                          "SUMMARY:Local Meeting\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.IsFalse(ev.Start!.IsUtc);
            Assert.AreEqual("America/New_York", ev.Start.TimeZoneId);
            Assert.AreEqual(14, ev.Start.Value.Hour);
        }

        [TestMethod]
        public void ParseEventWithRecurrenceRule()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "DTSTART:20260719T140000Z\r\n" +
                          "RRULE:FREQ=WEEKLY;BYDAY=MO,WE,FR;COUNT=10\r\n" +
                          "SUMMARY:Recurring Meeting\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.IsNotNull(ev.RecurrenceRule);
            Assert.AreEqual(RecurrenceFrequency.Weekly, ev.RecurrenceRule!.Frequency);
            Assert.AreEqual(10, ev.RecurrenceRule.Count);
            Assert.AreEqual(3, ev.RecurrenceRule.ByDays.Count);
        }

        [TestMethod]
        public void ParseEventWithOrganizerAndAttendees()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "ORGANIZER;CN=Organizer:mailto:organizer@example.com\r\n" +
                          "ATTENDEE;CN=Attendee 1;ROLE=REQ-PARTICIPANT;PARTSTAT=ACCEPTED:mailto:attendee1@example.com\r\n" +
                          "ATTENDEE;CN=Attendee 2;ROLE=OPT-PARTICIPANT;PARTSTAT=NEEDS-ACTION:mailto:attendee2@example.com\r\n" +
                          "SUMMARY:Meeting\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.IsNotNull(ev.Organizer);
            Assert.AreEqual("organizer@example.com", ev.Organizer!.Email);
            Assert.AreEqual("Organizer", ev.Organizer.CommonName);
            Assert.AreEqual(2, ev.Attendees.Count);
            Assert.AreEqual("attendee1@example.com", ev.Attendees[0].Email);
            Assert.AreEqual("Attendee 1", ev.Attendees[0].CommonName);
            Assert.AreEqual(ParticipationRole.RequiredParticipant, ev.Attendees[0].Role);
            Assert.AreEqual(ParticipationStatus.Accepted, ev.Attendees[0].ParticipationStatus);
            Assert.AreEqual(ParticipationRole.OptionalParticipant, ev.Attendees[1].Role);
            Assert.AreEqual(ParticipationStatus.NeedsAction, ev.Attendees[1].ParticipationStatus);
        }

        [TestMethod]
        public void ParseEventWithAlarm()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "DTSTART:20260719T140000Z\r\n" +
                          "SUMMARY:Meeting with Alarm\r\n" +
                          "BEGIN:VALARM\r\n" +
                          "ACTION:DISPLAY\r\n" +
                          "TRIGGER:-PT15M\r\n" +
                          "DESCRIPTION:Reminder\r\n" +
                          "END:VALARM\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.AreEqual(1, ev.Alarms.Count);
            var alarm = ev.Alarms[0];
            Assert.AreEqual(AlarmAction.Display, alarm.Action);
            Assert.AreEqual(AlarmTriggerType.Duration, alarm.Trigger.Type);
            Assert.AreEqual("Reminder", alarm.Description);
        }

        [TestMethod]
        public void ParseVTimeZone()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VTIMEZONE\r\n" +
                          "TZID:America/New_York\r\n" +
                          "BEGIN:STANDARD\r\n" +
                          "DTSTART:19701101T020000\r\n" +
                          "TZOFFSETFROM:-0400\r\n" +
                          "TZOFFSETTO:-0500\r\n" +
                          "RRULE:FREQ=YEARLY;BYMONTH=11;BYDAY=1SU\r\n" +
                          "TZNAME:EST\r\n" +
                          "END:STANDARD\r\n" +
                          "BEGIN:DAYLIGHT\r\n" +
                          "DTSTART:19700308T020000\r\n" +
                          "TZOFFSETFROM:-0500\r\n" +
                          "TZOFFSETTO:-0400\r\n" +
                          "RRULE:FREQ=YEARLY;BYMONTH=3;BYDAY=2SU\r\n" +
                          "TZNAME:EDT\r\n" +
                          "END:DAYLIGHT\r\n" +
                          "END:VTIMEZONE\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            Assert.AreEqual(1, cal!.TimeZones.Count);
            var tz = cal.TimeZones[0];
            Assert.AreEqual("America/New_York", tz.TimeZoneId);
            Assert.AreEqual(2, tz.Components.Count);
            Assert.AreEqual("STANDARD", tz.Components[0].Type);
            Assert.AreEqual("DAYLIGHT", tz.Components[1].Type);
            Assert.AreEqual("EST", tz.Components[0].TimeZoneName);
            Assert.AreEqual("EDT", tz.Components[1].TimeZoneName);
            Assert.IsNotNull(tz.Components[0].RecurrenceRule);
            Assert.AreEqual(RecurrenceFrequency.Yearly, tz.Components[0].RecurrenceRule!.Frequency);
        }

        [TestMethod]
        public void ParseEventWithEscapedText()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "SUMMARY:Meeting\\, with comma\r\n" +
                          "DESCRIPTION:Line one\\nLine two\\nSemi\\;colon\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.AreEqual("Meeting, with comma", ev.Summary);
            Assert.AreEqual("Line one\nLine two\nSemi;colon", ev.Description);
        }

        [TestMethod]
        public void ParseFoldedLongLine()
        {
            string longSummary = "This is a very long summary that exceeds the 75 octet folding limit and must be unfolded";
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "SUMMARY:" + longSummary.Substring(0, 50) + "\r\n " + longSummary.Substring(50) + "\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            Assert.AreEqual(longSummary, cal!.Events[0].Summary);
        }

        [TestMethod]
        public void ParseMultipleCalendars()
        {
            string ics = "BEGIN:VCALENDAR\r\nVERSION:2.0\r\nPRODID:-//A//EN\r\nEND:VCALENDAR\r\n" +
                          "BEGIN:VCALENDAR\r\nVERSION:2.0\r\nPRODID:-//B//EN\r\nEND:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cals = Calendar.LoadAll(ms);

            Assert.AreEqual(2, cals.Count);
            Assert.AreEqual("-//A//EN", cals[0].ProductId);
            Assert.AreEqual("-//B//EN", cals[1].ProductId);
        }

        [TestMethod]
        public void ParseEventWithExtendedProperties()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "X-MICROSOFT-CDO-BUSYSTATUS:BUSY\r\n" +
                          "X-MICROSOFT-CDO-IMPORTANCE:1\r\n" +
                          "SUMMARY:Test\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.AreEqual(2, ev.ExtendedProperties.Count);
            Assert.AreEqual("X-MICROSOFT-CDO-BUSYSTATUS", ev.ExtendedProperties[0].Name);
            Assert.AreEqual("BUSY", ev.ExtendedProperties[0].Value);
        }

        [TestMethod]
        public void ParseEventWithStatusAndPriority()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "STATUS:CONFIRMED\r\n" +
                          "PRIORITY:5\r\n" +
                          "TRANSP:OPAQUE\r\n" +
                          "CLASS:PUBLIC\r\n" +
                          "SEQUENCE:0\r\n" +
                          "SUMMARY:Test\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.AreEqual(EventStatus.Confirmed, ev.Status);
            Assert.AreEqual(5, ev.Priority);
            Assert.AreEqual(Transparency.Opaque, ev.Transparency);
            Assert.AreEqual(Classification.Public, ev.Classification);
            Assert.AreEqual(0, ev.Sequence);
        }

        [TestMethod]
        public void ParseEventWithCategories()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "CATEGORIES:work,important\r\n" +
                          "SUMMARY:Test\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            var ev = cal!.Events[0];
            Assert.AreEqual(2, ev.Categories.Count);
            Assert.AreEqual("work", ev.Categories[0]);
            Assert.AreEqual("important", ev.Categories[1]);
        }

        [TestMethod]
        public void ParseMethod()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "METHOD:REQUEST\r\n" +
                          "BEGIN:VEVENT\r\n" +
                          "UID:test-uid@example.com\r\n" +
                          "SUMMARY:Test\r\n" +
                          "END:VEVENT\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            Assert.AreEqual(CalendarMethod.Request, cal!.Method);
        }

        [TestMethod]
        public void ParseEmptyStreamReturnsEmptyList()
        {
            using var ms = new MemoryStream();
            var cals = Calendar.LoadAll(ms);
            Assert.AreEqual(0, cals.Count);
        }

        [TestMethod]
        public void ParseTodo()
        {
            string ics = "BEGIN:VCALENDAR\r\n" +
                          "VERSION:2.0\r\n" +
                          "PRODID:-//Test//Test//EN\r\n" +
                          "BEGIN:VTODO\r\n" +
                          "UID:todo-uid@example.com\r\n" +
                          "DTSTART:20260719T140000Z\r\n" +
                          "DUE:20260720T140000Z\r\n" +
                          "SUMMARY:Test Todo\r\n" +
                          "STATUS:NEEDS-ACTION\r\n" +
                          "PRIORITY:3\r\n" +
                          "PERCENT-COMPLETE:0\r\n" +
                          "END:VTODO\r\n" +
                          "END:VCALENDAR\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(ics));
            var cal = Calendar.Load(ms);

            Assert.AreEqual(1, cal!.Todos.Count);
            var todo = cal.Todos[0];
            Assert.AreEqual("todo-uid@example.com", todo.Uid);
            Assert.AreEqual("Test Todo", todo.Summary);
            Assert.AreEqual(TodoStatus.NeedsAction, todo.Status);
            Assert.AreEqual(3, todo.Priority);
            Assert.AreEqual(0, todo.PercentComplete);
        }
    }
}