namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class CalendarWriterTests
    {
        [TestMethod]
        public void WriteSimpleCalendar()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .DateTimeStamp(ICalDateTime.Parse("20260719T120000Z"))
                    .Start(ICalDateTime.Parse("20260719T140000Z"))
                    .End(ICalDateTime.Parse("20260719T150000Z"))
                    .Summary("Test Meeting"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.StartsWith("BEGIN:VCALENDAR\r\n"));
            Assert.IsTrue(ics.Contains("VERSION:2.0"));
            Assert.IsTrue(ics.Contains("PRODID:-//Test//Test//EN"));
            Assert.IsTrue(ics.Contains("BEGIN:VEVENT"));
            Assert.IsTrue(ics.Contains("UID:test-uid@example.com"));
            Assert.IsTrue(ics.Contains("DTSTAMP:20260719T120000Z"));
            Assert.IsTrue(ics.Contains("DTSTART:20260719T140000Z"));
            Assert.IsTrue(ics.Contains("DTEND:20260719T150000Z"));
            Assert.IsTrue(ics.Contains("SUMMARY:Test Meeting"));
            Assert.IsTrue(ics.Contains("END:VEVENT"));
            Assert.IsTrue(ics.TrimEnd().EndsWith("END:VCALENDAR"));
        }

        [TestMethod]
        public void WriteEscapesSpecialCharacters()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary("Meeting, with comma")
                    .Description("Line one\nLine two"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("SUMMARY:Meeting\\, with comma"), ics);
            Assert.IsTrue(ics.Contains("DESCRIPTION:Line one\\nLine two"), ics);
        }

        [TestMethod]
        public void WriteAllDayEvent()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Start(new ICalDateTime(new DateTime(2026, 7, 19), false, true, null))
                    .End(new ICalDateTime(new DateTime(2026, 7, 20), false, true, null))
                    .Summary("All Day Event"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("DTSTART;VALUE=DATE:20260719"), ics);
            Assert.IsTrue(ics.Contains("DTEND;VALUE=DATE:20260720"), ics);
        }

        [TestMethod]
        public void WriteEventWithTzid()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Start(new ICalDateTime(new DateTime(2026, 7, 19, 14, 0, 0), false, false, "America/New_York"))
                    .End(new ICalDateTime(new DateTime(2026, 7, 19, 15, 0, 0), false, false, "America/New_York"))
                    .Summary("Local Meeting"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("DTSTART;TZID=America/New_York:20260719T140000"), ics);
            Assert.IsTrue(ics.Contains("DTEND;TZID=America/New_York:20260719T150000"), ics);
        }

        [TestMethod]
        public void WriteEventWithRecurrenceRule()
        {
            var rule = new RecurrenceRule(RecurrenceFrequency.Weekly)
            {
                Interval = 2,
                Count = 10,
                ByDays = new[] { new WeekDay(DayOfWeek.Monday, null), new WeekDay(DayOfWeek.Wednesday, null), new WeekDay(DayOfWeek.Friday, null) },
            };

            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Start(ICalDateTime.Parse("20260719T140000Z"))
                    .RecurrenceRule(rule)
                    .Summary("Recurring Meeting"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("RRULE:FREQ=WEEKLY;INTERVAL=2;COUNT=10;BYDAY=MO,WE,FR"), ics);
        }

        [TestMethod]
        public void WriteEventWithOrganizerAndAttendee()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Organizer("organizer@example.com", "The Organizer")
                    .Attendee("attendee1@example.com", "Attendee 1", ParticipationRole.RequiredParticipant, ParticipationStatus.Accepted)
                    .Summary("Meeting"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());
            string unfolded = ics.Replace("\r\n ", string.Empty);

            Assert.IsTrue(unfolded.Contains("ORGANIZER;CN=The Organizer:mailto:organizer@example.com"), ics);
            Assert.IsTrue(unfolded.Contains("ATTENDEE;CN=Attendee 1;ROLE=REQ-PARTICIPANT;PARTSTAT=ACCEPTED:mailto:attendee1@example.com"), ics);
        }

        [TestMethod]
        public void WriteEventWithAlarm()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Start(ICalDateTime.Parse("20260719T140000Z"))
                    .Summary("Meeting with Alarm")
                    .Alarm(a => a
                        .Action(AlarmAction.Display)
                        .Trigger(ICalDuration.Parse("-PT15M"))
                        .Description("Reminder")))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("BEGIN:VALARM"), ics);
            Assert.IsTrue(ics.Contains("ACTION:DISPLAY"), ics);
            Assert.IsTrue(ics.Contains("TRIGGER:-PT15M"), ics);
            Assert.IsTrue(ics.Contains("DESCRIPTION:Reminder"), ics);
            Assert.IsTrue(ics.Contains("END:VALARM"), ics);
        }

        [TestMethod]
        public void WriteFoldsLongLinesAt75Octets()
        {
            string longSummary = "This is a very long summary that definitely exceeds the 75 octet folding limit imposed by iCalendar";
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary(longSummary))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            string[] lines = ics.Split(new[] { "\r\n" }, StringSplitOptions.None);
            int summaryIndex = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("SUMMARY:"))
                {
                    summaryIndex = i;
                    break;
                }
            }

            Assert.IsTrue(summaryIndex >= 0, "SUMMARY line not found");
            byte[] firstLineBytes = Encoding.UTF8.GetBytes(lines[summaryIndex]);
            Assert.IsTrue(firstLineBytes.Length <= 75, "First line is " + firstLineBytes.Length + " octets");
            Assert.IsTrue(summaryIndex + 1 < lines.Length, "Expected a continuation line");
            Assert.AreEqual(' ', lines[summaryIndex + 1][0]);
        }

        [TestMethod]
        public void WriteExtendedProperties()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary("Test")
                    .ExtendedProperty("X-MICROSOFT-CDO-BUSYSTATUS", "BUSY")
                    .ExtendedProperty("X-MICROSOFT-CDO-IMPORTANCE", "1"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("X-MICROSOFT-CDO-BUSYSTATUS:BUSY"), ics);
            Assert.IsTrue(ics.Contains("X-MICROSOFT-CDO-IMPORTANCE:1"), ics);
        }

        [TestMethod]
        public void WriteStatusAndPriority()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary("Test")
                    .Status(EventStatus.Confirmed)
                    .Priority(5)
                    .Transparency(Transparency.Opaque)
                    .Classification(Classification.Public)
                    .Sequence(0))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("STATUS:CONFIRMED"), ics);
            Assert.IsTrue(ics.Contains("PRIORITY:5"), ics);
            Assert.IsTrue(ics.Contains("TRANSP:OPAQUE"), ics);
            Assert.IsTrue(ics.Contains("CLASS:PUBLIC"), ics);
            Assert.IsTrue(ics.Contains("SEQUENCE:0"), ics);
        }

        [TestMethod]
        public void WriteCategories()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary("Test")
                    .Categories("work", "important"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("CATEGORIES:work,important"), ics);
        }

        [TestMethod]
        public void WriteMethod()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Method(CalendarMethod.Request)
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary("Test"))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("METHOD:REQUEST"), ics);
        }

        [TestMethod]
        public void WriteVTimeZone()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .TimeZone(tz => tz
                    .TimeZoneId("America/New_York")
                    .Component("STANDARD", c => c
                        .Start(ICalDateTime.Parse("19701101T020000"))
                        .OffsetFrom(UtcOffset.Parse("-0400"))
                        .OffsetTo(UtcOffset.Parse("-0500"))
                        .RecurrenceRule(RecurrenceRule.Parse("FREQ=YEARLY;BYMONTH=11;BYDAY=1SU"))
                        .TimeZoneName("EST"))
                    .Component("DAYLIGHT", c => c
                        .Start(ICalDateTime.Parse("19700308T020000"))
                        .OffsetFrom(UtcOffset.Parse("-0500"))
                        .OffsetTo(UtcOffset.Parse("-0400"))
                        .RecurrenceRule(RecurrenceRule.Parse("FREQ=YEARLY;BYMONTH=3;BYDAY=2SU"))
                        .TimeZoneName("EDT")))
                .Build();

            using var ms = new MemoryStream();
            cal.Write(ms);
            string ics = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(ics.Contains("BEGIN:VTIMEZONE"), ics);
            Assert.IsTrue(ics.Contains("TZID:America/New_York"), ics);
            Assert.IsTrue(ics.Contains("BEGIN:STANDARD"), ics);
            Assert.IsTrue(ics.Contains("TZOFFSETFROM:-0400"), ics);
            Assert.IsTrue(ics.Contains("TZOFFSETTO:-0500"), ics);
            Assert.IsTrue(ics.Contains("TZNAME:EST"), ics);
            Assert.IsTrue(ics.Contains("BEGIN:DAYLIGHT"), ics);
            Assert.IsTrue(ics.Contains("TZNAME:EDT"), ics);
            Assert.IsTrue(ics.Contains("END:VTIMEZONE"), ics);
        }
    }
}