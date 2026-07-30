namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ICalDurationTests
    {
        [TestMethod]
        public void ParseOneDay()
        {
            var d = ICalDuration.Parse("P1D");
            Assert.AreEqual(TimeSpan.FromDays(1), d.Value);
            Assert.IsFalse(d.IsNegative);
        }

        [TestMethod]
        public void ParseOneWeek()
        {
            var d = ICalDuration.Parse("P1W");
            Assert.AreEqual(TimeSpan.FromDays(7), d.Value);
        }

        [TestMethod]
        public void ParseHoursAndMinutes()
        {
            var d = ICalDuration.Parse("PT1H30M");
            Assert.AreEqual(new TimeSpan(1, 30, 0), d.Value);
        }

        [TestMethod]
        public void ParseComplexDuration()
        {
            var d = ICalDuration.Parse("P1DT2H30M");
            Assert.AreEqual(new TimeSpan(1, 2, 30, 0), d.Value);
        }

        [TestMethod]
        public void ParseNegativeDuration()
        {
            var d = ICalDuration.Parse("-P1D");
            Assert.AreEqual(TimeSpan.FromDays(-1), d.Value);
            Assert.IsTrue(d.IsNegative);
        }

        [TestMethod]
        public void ParseSeconds()
        {
            var d = ICalDuration.Parse("PT45S");
            Assert.AreEqual(TimeSpan.FromSeconds(45), d.Value);
        }

        [TestMethod]
        public void FormatOneDay()
        {
            var d = new ICalDuration(TimeSpan.FromDays(1));
            Assert.AreEqual("P1D", d.ToString());
        }

        [TestMethod]
        public void FormatComplexDuration()
        {
            var d = new ICalDuration(new TimeSpan(1, 2, 30, 0));
            Assert.AreEqual("P1DT2H30M", d.ToString());
        }

        [TestMethod]
        public void FormatNegativeDuration()
        {
            var d = new ICalDuration(TimeSpan.FromDays(-1));
            Assert.AreEqual("-P1D", d.ToString());
        }

        [TestMethod]
        public void FormatHoursAndMinutes()
        {
            var d = new ICalDuration(new TimeSpan(1, 30, 0));
            Assert.AreEqual("PT1H30M", d.ToString());
        }

        [TestMethod]
        public void RoundTripComplexDuration()
        {
            var original = ICalDuration.Parse("P1DT2H30M");
            Assert.AreEqual("P1DT2H30M", original.ToString());
        }

        [TestMethod]
        public void RoundTripNegativeDuration()
        {
            var original = ICalDuration.Parse("-PT15M");
            Assert.AreEqual("-PT15M", original.ToString());
        }
    }
}