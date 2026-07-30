namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class RecurrenceRuleParserTests
    {
        [TestMethod]
        public void ParseDailyWithCount()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;COUNT=10");
            Assert.AreEqual(RecurrenceFrequency.Daily, rule.Frequency);
            Assert.AreEqual(10, rule.Count);
            Assert.AreEqual(1, rule.Interval);
        }

        [TestMethod]
        public void ParseWeeklyWithIntervalAndByDay()
        {
            var rule = RecurrenceRule.Parse("FREQ=WEEKLY;INTERVAL=2;BYDAY=MO,WE,FR;COUNT=10");
            Assert.AreEqual(RecurrenceFrequency.Weekly, rule.Frequency);
            Assert.AreEqual(2, rule.Interval);
            Assert.AreEqual(10, rule.Count);
            Assert.AreEqual(3, rule.ByDays.Count);
            Assert.AreEqual(DayOfWeek.Monday, rule.ByDays[0].Day);
            Assert.AreEqual(DayOfWeek.Wednesday, rule.ByDays[1].Day);
            Assert.AreEqual(DayOfWeek.Friday, rule.ByDays[2].Day);
        }

        [TestMethod]
        public void ParseDailyWithUntil()
        {
            var rule = RecurrenceRule.Parse("FREQ=DAILY;UNTIL=20251231T235959Z");
            Assert.AreEqual(RecurrenceFrequency.Daily, rule.Frequency);
            Assert.IsNotNull(rule.Until);
            Assert.IsTrue(rule.Until!.IsUtc);
            Assert.AreEqual(2025, rule.Until.Value.Year);
        }

        [TestMethod]
        public void ParseMonthlyWithByMonthDay()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYMONTHDAY=15");
            Assert.AreEqual(RecurrenceFrequency.Monthly, rule.Frequency);
            Assert.AreEqual(1, rule.ByMonthDays.Count);
            Assert.AreEqual(15, rule.ByMonthDays[0]);
        }

        [TestMethod]
        public void ParseYearlyWithByMonth()
        {
            var rule = RecurrenceRule.Parse("FREQ=YEARLY;BYMONTH=11;BYMONTHDAY=2");
            Assert.AreEqual(RecurrenceFrequency.Yearly, rule.Frequency);
            Assert.AreEqual(1, rule.ByMonths.Count);
            Assert.AreEqual(11, rule.ByMonths[0]);
            Assert.AreEqual(1, rule.ByMonthDays.Count);
            Assert.AreEqual(2, rule.ByMonthDays[0]);
        }

        [TestMethod]
        public void ParseByDayWithOrdinal()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYDAY=1MO");
            Assert.AreEqual(1, rule.ByDays.Count);
            Assert.AreEqual(DayOfWeek.Monday, rule.ByDays[0].Day);
            Assert.AreEqual(1, rule.ByDays[0].Ordinal);
        }

        [TestMethod]
        public void ParseByDayWithNegativeOrdinal()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYDAY=-1FR");
            Assert.AreEqual(1, rule.ByDays.Count);
            Assert.AreEqual(DayOfWeek.Friday, rule.ByDays[0].Day);
            Assert.AreEqual(-1, rule.ByDays[0].Ordinal);
        }

        [TestMethod]
        public void ParseWithWeekStart()
        {
            var rule = RecurrenceRule.Parse("FREQ=WEEKLY;WKST=SU");
            Assert.AreEqual(DayOfWeek.Sunday, rule.WeekStart);
        }

        [TestMethod]
        public void ParseWithBySetPos()
        {
            var rule = RecurrenceRule.Parse("FREQ=MONTHLY;BYDAY=MO,TU,WE,TH,FR;BYSETPOS=-1");
            Assert.AreEqual(1, rule.BySetPositions.Count);
            Assert.AreEqual(-1, rule.BySetPositions[0]);
        }

        [TestMethod]
        public void FormatDailyWithCount()
        {
            var rule = new RecurrenceRule(RecurrenceFrequency.Daily) { Count = 10 };
            Assert.AreEqual("FREQ=DAILY;COUNT=10", rule.ToString());
        }

        [TestMethod]
        public void FormatWeeklyWithIntervalAndByDay()
        {
            var rule = new RecurrenceRule(RecurrenceFrequency.Weekly)
            {
                Interval = 2,
                Count = 10,
                ByDays = new[] { new WeekDay(DayOfWeek.Monday, null), new WeekDay(DayOfWeek.Wednesday, null), new WeekDay(DayOfWeek.Friday, null) },
            };
            Assert.AreEqual("FREQ=WEEKLY;INTERVAL=2;COUNT=10;BYDAY=MO,WE,FR", rule.ToString());
        }

        [TestMethod]
        public void RoundTripComplexRule()
        {
            string original = "FREQ=WEEKLY;INTERVAL=2;COUNT=10;BYDAY=MO,WE,FR";
            var rule = RecurrenceRule.Parse(original);
            Assert.AreEqual(original, rule.ToString());
        }

        [TestMethod]
        public void WeekDayParseSimple()
        {
            var wd = WeekDay.Parse("MO");
            Assert.AreEqual(DayOfWeek.Monday, wd.Day);
            Assert.IsFalse(wd.Ordinal.HasValue);
        }

        [TestMethod]
        public void WeekDayParseWithOrdinal()
        {
            var wd = WeekDay.Parse("3FR");
            Assert.AreEqual(DayOfWeek.Friday, wd.Day);
            Assert.AreEqual(3, wd.Ordinal);
        }

        [TestMethod]
        public void WeekDayFormatSimple()
        {
            var wd = new WeekDay(DayOfWeek.Tuesday, null);
            Assert.AreEqual("TU", wd.ToString());
        }

        [TestMethod]
        public void WeekDayFormatWithOrdinal()
        {
            var wd = new WeekDay(DayOfWeek.Friday, -1);
            Assert.AreEqual("-1FR", wd.ToString());
        }
    }
}