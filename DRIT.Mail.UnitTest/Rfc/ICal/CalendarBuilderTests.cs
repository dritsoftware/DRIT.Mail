namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class CalendarBuilderTests
    {
        [TestMethod]
        public void BuildSimpleCalendar()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary("Test Meeting")
                    .Start(ICalDateTime.Parse("20260719T140000Z"))
                    .End(ICalDateTime.Parse("20260719T150000Z")))
                .Build();

            Assert.AreEqual("-//Test//Test//EN", cal.ProductId);
            Assert.AreEqual("2.0", cal.Version);
            Assert.AreEqual(1, cal.Events.Count);
            Assert.AreEqual("test-uid@example.com", cal.Events[0].Uid);
            Assert.AreEqual("Test Meeting", cal.Events[0].Summary);
        }

        [TestMethod]
        public void BuildWithMultipleEvents()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e.Uid("event1").Summary("First"))
                .Event(e => e.Uid("event2").Summary("Second"))
                .Event(e => e.Uid("event3").Summary("Third"))
                .Build();

            Assert.AreEqual(3, cal.Events.Count);
            Assert.AreEqual("First", cal.Events[0].Summary);
            Assert.AreEqual("Third", cal.Events[2].Summary);
        }

        [TestMethod]
        public void BuildWithTodo()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Todo(t => t
                    .Uid("todo1")
                    .Summary("Test Todo")
                    .Due(ICalDateTime.Parse("20260720T140000Z"))
                    .Priority(1)
                    .Status(TodoStatus.NeedsAction))
                .Build();

            Assert.AreEqual(1, cal.Todos.Count);
            Assert.AreEqual("Test Todo", cal.Todos[0].Summary);
            Assert.AreEqual(1, cal.Todos[0].Priority);
            Assert.AreEqual(TodoStatus.NeedsAction, cal.Todos[0].Status);
        }

        [TestMethod]
        public void BuildWithExtendedProperties()
        {
            var cal = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .ExtendedProperty("X-WR-CALNAME", "My Calendar")
                .Event(e => e
                    .Uid("test")
                    .Summary("Test")
                    .ExtendedProperty("X-MICROSOFT-CDO-BUSYSTATUS", "BUSY"))
                .Build();

            Assert.AreEqual(1, cal.ExtendedProperties.Count);
            Assert.AreEqual("X-WR-CALNAME", cal.ExtendedProperties[0].Name);
            Assert.AreEqual("My Calendar", cal.ExtendedProperties[0].Value);
            Assert.AreEqual(1, cal.Events[0].ExtendedProperties.Count);
            Assert.AreEqual("BUSY", cal.Events[0].ExtendedProperties[0].Value);
        }

        [TestMethod]
        public void BuildRoundTripsThroughWriterAndReader()
        {
            var original = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Method(CalendarMethod.Request)
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .DateTimeStamp(ICalDateTime.Parse("20260719T120000Z"))
                    .Start(ICalDateTime.Parse("20260719T140000Z"))
                    .End(ICalDateTime.Parse("20260719T150000Z"))
                    .Summary("Test Meeting")
                    .Description("A description")
                    .Location("Room 1")
                    .Status(EventStatus.Confirmed)
                    .Priority(5)
                    .Categories("work", "important")
                    .Organizer("organizer@example.com", "Organizer")
                    .Attendee("attendee@example.com", "Attendee", ParticipationRole.RequiredParticipant, ParticipationStatus.Accepted)
                    .ExtendedProperty("X-MICROSOFT-CDO-BUSYSTATUS", "BUSY"))
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = Calendar.Load(ms);

            Assert.IsNotNull(reparsed);
            Assert.AreEqual(original.ProductId, reparsed!.ProductId);
            Assert.AreEqual(original.Method, reparsed.Method);
            Assert.AreEqual(1, reparsed.Events.Count);

            var origEv = original.Events[0];
            var repEv = reparsed.Events[0];
            Assert.AreEqual(origEv.Uid, repEv.Uid);
            Assert.AreEqual(origEv.Summary, repEv.Summary);
            Assert.AreEqual(origEv.Description, repEv.Description);
            Assert.AreEqual(origEv.Location, repEv.Location);
            Assert.AreEqual(origEv.Status, repEv.Status);
            Assert.AreEqual(origEv.Priority, repEv.Priority);
            Assert.AreEqual(origEv.Start!.ToString(), repEv.Start!.ToString());
            Assert.AreEqual(origEv.End!.ToString(), repEv.End!.ToString());
            Assert.AreEqual(origEv.DateTimeStamp!.ToString(), repEv.DateTimeStamp!.ToString());
            Assert.AreEqual(2, repEv.Categories.Count);
            Assert.AreEqual("work", repEv.Categories[0]);
            Assert.IsNotNull(repEv.Organizer);
            Assert.AreEqual("organizer@example.com", repEv.Organizer!.Email);
            Assert.AreEqual("Organizer", repEv.Organizer.CommonName);
            Assert.AreEqual(1, repEv.Attendees.Count);
            Assert.AreEqual("attendee@example.com", repEv.Attendees[0].Email);
            Assert.AreEqual(ParticipationRole.RequiredParticipant, repEv.Attendees[0].Role);
            Assert.AreEqual(ParticipationStatus.Accepted, repEv.Attendees[0].ParticipationStatus);
            Assert.AreEqual(1, repEv.ExtendedProperties.Count);
            Assert.AreEqual("BUSY", repEv.ExtendedProperties[0].Value);
        }

        [TestMethod]
        public void BuildRoundTripsAllDayEvent()
        {
            var original = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Start(new ICalDateTime(new DateTime(2026, 7, 19), false, true, null))
                    .End(new ICalDateTime(new DateTime(2026, 7, 20), false, true, null))
                    .Summary("All Day Event"))
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = Calendar.Load(ms);

            var ev = reparsed!.Events[0];
            Assert.IsTrue(ev.AllDay);
            Assert.IsTrue(ev.Start!.IsDateOnly);
            Assert.AreEqual("20260719", ev.Start.ToString());
        }

        [TestMethod]
        public void BuildRoundTripsRecurrenceRule()
        {
            var rule = new RecurrenceRule(RecurrenceFrequency.Weekly)
            {
                Interval = 2,
                Count = 10,
                ByDays = new[] { new WeekDay(DayOfWeek.Monday, null), new WeekDay(DayOfWeek.Wednesday, null), new WeekDay(DayOfWeek.Friday, null) },
            };

            var original = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Start(ICalDateTime.Parse("20260719T140000Z"))
                    .RecurrenceRule(rule)
                    .Summary("Recurring"))
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = Calendar.Load(ms);

            var ev = reparsed!.Events[0];
            Assert.IsNotNull(ev.RecurrenceRule);
            Assert.AreEqual(RecurrenceFrequency.Weekly, ev.RecurrenceRule!.Frequency);
            Assert.AreEqual(2, ev.RecurrenceRule.Interval);
            Assert.AreEqual(10, ev.RecurrenceRule.Count);
            Assert.AreEqual(3, ev.RecurrenceRule.ByDays.Count);
        }

        [TestMethod]
        public void BuildRoundTripsAlarm()
        {
            var original = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Start(ICalDateTime.Parse("20260719T140000Z"))
                    .Summary("Meeting")
                    .Alarm(a => a
                        .Action(AlarmAction.Display)
                        .Trigger(ICalDuration.Parse("-PT15M"))
                        .Description("Reminder")))
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = Calendar.Load(ms);

            var ev = reparsed!.Events[0];
            Assert.AreEqual(1, ev.Alarms.Count);
            Assert.AreEqual(AlarmAction.Display, ev.Alarms[0].Action);
            Assert.AreEqual("Reminder", ev.Alarms[0].Description);
            Assert.AreEqual(AlarmTriggerType.Duration, ev.Alarms[0].Trigger.Type);
            Assert.AreEqual("-PT15M", ev.Alarms[0].Trigger.Duration!.ToString());
        }

        [TestMethod]
        public void BuildRoundTripsVTimeZone()
        {
            var original = new CalendarBuilder()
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
            original.Write(ms);
            ms.Position = 0;
            var reparsed = Calendar.Load(ms);

            Assert.AreEqual(1, reparsed!.TimeZones.Count);
            var tz = reparsed.TimeZones[0];
            Assert.AreEqual("America/New_York", tz.TimeZoneId);
            Assert.AreEqual(2, tz.Components.Count);
            Assert.AreEqual("STANDARD", tz.Components[0].Type);
            Assert.AreEqual("EST", tz.Components[0].TimeZoneName);
            Assert.AreEqual("-0500", tz.Components[0].OffsetTo.ToString());
            Assert.IsNotNull(tz.Components[0].RecurrenceRule);
        }

        [TestMethod]
        public void BuildRoundTripsMultipleCalendars()
        {
            var cal1 = new CalendarBuilder()
                .ProductId("-//A//EN")
                .Event(e => e.Uid("event1").Summary("First"))
                .Build();

            var cal2 = new CalendarBuilder()
                .ProductId("-//B//EN")
                .Event(e => e.Uid("event2").Summary("Second"))
                .Build();

            using var ms = new MemoryStream();
            cal1.Write(ms);
            cal2.Write(ms);
            ms.Position = 0;
            var cals = Calendar.LoadAll(ms);

            Assert.AreEqual(2, cals.Count);
            Assert.AreEqual("-//A//EN", cals[0].ProductId);
            Assert.AreEqual("-//B//EN", cals[1].ProductId);
            Assert.AreEqual("First", cals[0].Events[0].Summary);
            Assert.AreEqual("Second", cals[1].Events[0].Summary);
        }

        [TestMethod]
        public void BuildRoundTripsEscapedText()
        {
            var original = new CalendarBuilder()
                .ProductId("-//Test//Test//EN")
                .Event(e => e
                    .Uid("test-uid@example.com")
                    .Summary("Meeting, with comma; and semicolon")
                    .Description("Line one\nLine two"))
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = Calendar.Load(ms);

            var ev = reparsed!.Events[0];
            Assert.AreEqual("Meeting, with comma; and semicolon", ev.Summary);
            Assert.AreEqual("Line one\nLine two", ev.Description);
        }
    }
}