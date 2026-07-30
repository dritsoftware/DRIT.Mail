namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System;
    using System.Linq;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class RecurrenceEvaluatorTests
    {
        private static ICalDateTime Dt(int year, int month, int day, int hour = 0, int minute = 0, int second = 0)
        {
            return new ICalDateTime(new DateTime(year, month, day, hour, minute, second), true, false, null);
        }

        private static ICalDateTime Date(int year, int month, int day)
        {
            return new ICalDateTime(new DateTime(year, month, day), false, true, null);
        }

        [TestMethod]
        public void DailyWithCount()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;COUNT=10");
            var start = Dt(2026, 1, 1, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(10, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 10, 10, 0, 0), occurrences[9].Value);
        }

        [TestMethod]
        public void DailyWithInterval()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;INTERVAL=2;COUNT=5");
            var start = Dt(2026, 1, 1, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(5, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 3, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 1, 7, 10, 0, 0), occurrences[3].Value);
            Assert.AreEqual(new DateTime(2026, 1, 9, 10, 0, 0), occurrences[4].Value);
        }

        [TestMethod]
        public void DailyWithUntil()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;UNTIL=20260105T235959Z");
            var start = Dt(2026, 1, 1, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(5, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[4].Value);
        }

        [TestMethod]
        public void WeeklyWithByDay()
        {
            var rule = RecurrenceRule.Parse("FREQ=WEEKLY;BYDAY=MO,WE,FR;COUNT=6");
            var start = Dt(2026, 1, 5, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(6, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 7, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 9, 10, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 1, 12, 10, 0, 0), occurrences[3].Value);
            Assert.AreEqual(new DateTime(2026, 1, 14, 10, 0, 0), occurrences[4].Value);
            Assert.AreEqual(new DateTime(2026, 1, 16, 10, 0, 0), occurrences[5].Value);
        }

        [TestMethod]
        public void WeeklyWithInterval()
        {
            var rule = RecurrenceRule.Parse("FREQ=WEEKLY;INTERVAL=2;COUNT=3");
            var start = Dt(2026, 1, 5, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 19, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 2, 2, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void MonthlyWithByMonthDay()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYMONTHDAY=15;COUNT=3");
            var start = Dt(2026, 1, 15, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 15, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 2, 15, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 3, 15, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void MonthlyWithByDayFirstMonday()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYDAY=1MO;COUNT=3");
            var start = Dt(2026, 1, 5, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 2, 2, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 3, 2, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void MonthlyWithByDayLastFriday()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYDAY=-1FR;COUNT=3");
            var start = Dt(2026, 1, 30, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 30, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 2, 27, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 3, 27, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void MonthlyWithNegativeByMonthDay()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYMONTHDAY=-1;COUNT=3");
            var start = Dt(2026, 1, 31, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 31, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 2, 28, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 3, 31, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void YearlyWithByMonth()
        {
            var rule = RecurrenceRule.Parse("FREQ=YEARLY;BYMONTH=11;BYMONTHDAY=2;COUNT=3");
            var start = Dt(2026, 11, 2, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 11, 2, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2027, 11, 2, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2028, 11, 2, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void YearlyNoByRules()
        {
            var rule = RecurrenceRule.Parse("FREQ=YEARLY;COUNT=3");
            var start = Dt(2026, 7, 19, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 7, 19, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2027, 7, 19, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2028, 7, 19, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void BySetPosLastWeekday()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYDAY=MO,TU,WE,TH,FR;BYSETPOS=-1;COUNT=3");
            var start = Dt(2026, 1, 30, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 30, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 2, 27, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 3, 31, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void WeekStartMondayAffectsInterval()
        {
            var rule = RecurrenceRule.Parse("FREQ=WEEKLY;INTERVAL=2;BYDAY=SU,MO;WKST=MO;COUNT=4");
            var start = Dt(2026, 1, 5, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(4, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 11, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 19, 10, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 1, 25, 10, 0, 0), occurrences[3].Value);
        }

        [TestMethod]
        public void WeekStartSundayAffectsInterval()
        {
            var rule = RecurrenceRule.Parse("FREQ=WEEKLY;INTERVAL=2;BYDAY=SU,MO;WKST=SU;COUNT=3");
            var start = Dt(2026, 1, 5, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 18, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 19, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void RangeBasedEvaluation()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;COUNT=100");
            var start = Dt(2026, 1, 1, 10, 0, 0);
            var rangeStart = Dt(2026, 1, 5, 0, 0, 0);
            var rangeEnd = Dt(2026, 1, 7, 23, 59, 59);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start, rangeStart, rangeEnd, 1000);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 6, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 7, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void DateOnlyAllDayEvent()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;COUNT=3");
            var start = Date(2026, 1, 1);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.IsTrue(occurrences[0].IsDateOnly);
            Assert.AreEqual(new DateTime(2026, 1, 1), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 3), occurrences[2].Value);
        }

        [TestMethod]
        public void HourlyWithCount()
        {
            var rule = RecurrenceRule.Parse("FREQ=HOURLY;COUNT=4");
            var start = Dt(2026, 1, 1, 9, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(4, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 9, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 1, 11, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 1, 1, 12, 0, 0), occurrences[3].Value);
        }

        [TestMethod]
        public void MinutelyWithCount()
        {
            var rule = RecurrenceRule.Parse("FREQ=MINUTELY;COUNT=3");
            var start = Dt(2026, 1, 1, 9, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 9, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 1, 9, 1, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 1, 9, 2, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void YearlyWithByDayOrdinal()
        {
            var rule = RecurrenceRule.Parse("FREQ=YEARLY;BYDAY=20MO;COUNT=2");
            var start = Dt(2026, 5, 18, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(2, occurrences.Count);
            // 20th Monday of 2026: Jan 5 is 1st Monday, so 20th Monday is May 18.
            Assert.AreEqual(new DateTime(2026, 5, 18, 10, 0, 0), occurrences[0].Value);
            // 20th Monday of 2027: Jan 4 is 1st Monday, so 20th Monday is May 17.
            Assert.AreEqual(new DateTime(2027, 5, 17, 10, 0, 0), occurrences[1].Value);
        }

        [TestMethod]
        public void MonthlyWithMultipleByMonthDays()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYMONTHDAY=1,15;COUNT=4");
            var start = Dt(2026, 1, 1, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(4, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 15, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 2, 1, 10, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 2, 15, 10, 0, 0), occurrences[3].Value);
        }

        [TestMethod]
        public void DailyWithByHour()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;BYHOUR=9,17;COUNT=4");
            var start = Dt(2026, 1, 1, 9, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(4, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 9, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 1, 17, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 2, 9, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 1, 2, 17, 0, 0), occurrences[3].Value);
        }

        [TestMethod]
        public void CalendarEventGetOccurrencesWithRdate()
        {
            var cal = new CalendarBuilder()
                .Event(e => e
                    .Uid("test")
                    .Start(Dt(2026, 1, 1, 10, 0, 0))
                    .RecurrenceRule(RecurrenceRule.Parse("FREQ=DAILY;COUNT=2"))
                    .RecurrenceDate(Dt(2026, 1, 10, 10, 0, 0)))
                .Build();

            var occurrences = cal.Events[0].GetOccurrences();

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 2, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 10, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void CalendarEventGetOccurrencesWithExdate()
        {
            var cal = new CalendarBuilder()
                .Event(e => e
                    .Uid("test")
                    .Start(Dt(2026, 1, 1, 10, 0, 0))
                    .RecurrenceRule(RecurrenceRule.Parse("FREQ=DAILY;COUNT=5"))
                    .ExceptionDate(Dt(2026, 1, 3, 10, 0, 0)))
                .Build();

            var occurrences = cal.Events[0].GetOccurrences();

            Assert.AreEqual(4, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 2, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 4, 10, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[3].Value);
        }

        [TestMethod]
        public void CalendarEventGetOccurrencesNoRecurrence()
        {
            var cal = new CalendarBuilder()
                .Event(e => e
                    .Uid("test")
                    .Start(Dt(2026, 1, 1, 10, 0, 0))
                    .Summary("Single event"))
                .Build();

            var occurrences = cal.Events[0].GetOccurrences();

            Assert.AreEqual(1, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
        }

        [TestMethod]
        public void CalendarEventGetOccurrencesWithRange()
        {
            var cal = new CalendarBuilder()
                .Event(e => e
                    .Uid("test")
                    .Start(Dt(2026, 1, 1, 10, 0, 0))
                    .RecurrenceRule(RecurrenceRule.Parse("FREQ=DAILY;COUNT=100")))
                .Build();

            var occurrences = cal.Events[0].GetOccurrences(
                Dt(2026, 1, 5, 0, 0, 0),
                Dt(2026, 1, 7, 23, 59, 59));

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 5, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 7, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void WeeklyNoByDayUsesStartDayOfWeek()
        {
            var rule = RecurrenceRule.Parse("FREQ=WEEKLY;COUNT=3");
            var start = Dt(2026, 1, 7, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 7, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 14, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 1, 21, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void MonthlyNoByRulesUsesStartDay()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;COUNT=3");
            var start = Dt(2026, 1, 20, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(3, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 20, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 2, 20, 10, 0, 0), occurrences[1].Value);
            Assert.AreEqual(new DateTime(2026, 3, 20, 10, 0, 0), occurrences[2].Value);
        }

        [TestMethod]
        public void MonthlySkipsInvalidDayInShortMonth()
        {
            // Jan 31 → Feb has no 31st, so Feb is skipped, Mar 31 is included.
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;COUNT=2");
            var start = Dt(2026, 1, 31, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(2, occurrences.Count);
            Assert.AreEqual(new DateTime(2026, 1, 31, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 3, 31, 10, 0, 0), occurrences[1].Value);
        }

        [TestMethod]
        public void BySetPosFirstAndLast()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYDAY=MO,TU,WE,TH,FR;BYSETPOS=1,-1;COUNT=4");
            var start = Dt(2026, 1, 1, 10, 0, 0);
            var occurrences = RecurrenceEvaluator.Evaluate(rule, start);

            Assert.AreEqual(4, occurrences.Count);
            // Jan 2026: Jan 1 is Thursday (first weekday), Jan 30 is Friday (last weekday).
            Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0), occurrences[0].Value);
            Assert.AreEqual(new DateTime(2026, 1, 30, 10, 0, 0), occurrences[1].Value);
            // Feb 2026: Feb 2 is Monday (first weekday), Feb 27 is Friday (last weekday).
            Assert.AreEqual(new DateTime(2026, 2, 2, 10, 0, 0), occurrences[2].Value);
            Assert.AreEqual(new DateTime(2026, 2, 27, 10, 0, 0), occurrences[3].Value);
        }
    }
}