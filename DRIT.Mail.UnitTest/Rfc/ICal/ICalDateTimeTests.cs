namespace DRIT.Mail.Rfc.ICal.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.ICal;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ICalDateTimeTests
    {
        [TestMethod]
        public void ParseUtcDateTime()
        {
            var dt = ICalDateTime.Parse("20260719T143000Z");
            Assert.IsTrue(dt.IsUtc);
            Assert.IsFalse(dt.IsDateOnly);
            Assert.AreEqual(2026, dt.Value.Year);
            Assert.AreEqual(7, dt.Value.Month);
            Assert.AreEqual(19, dt.Value.Day);
            Assert.AreEqual(14, dt.Value.Hour);
            Assert.AreEqual(30, dt.Value.Minute);
            Assert.AreEqual(0, dt.Value.Second);
        }

        [TestMethod]
        public void ParseLocalDateTime()
        {
            var dt = ICalDateTime.Parse("20260719T143000");
            Assert.IsFalse(dt.IsUtc);
            Assert.IsFalse(dt.IsDateOnly);
            Assert.AreEqual(2026, dt.Value.Year);
            Assert.AreEqual(14, dt.Value.Hour);
        }

        [TestMethod]
        public void ParseDateOnly()
        {
            var dt = ICalDateTime.Parse("20260719");
            Assert.IsFalse(dt.IsUtc);
            Assert.IsTrue(dt.IsDateOnly);
            Assert.AreEqual(2026, dt.Value.Year);
            Assert.AreEqual(7, dt.Value.Month);
            Assert.AreEqual(19, dt.Value.Day);
            Assert.AreEqual(0, dt.Value.Hour);
        }

        [TestMethod]
        public void FormatUtcDateTime()
        {
            var dt = new ICalDateTime(new DateTime(2026, 7, 19, 14, 30, 0), true, false, null);
            Assert.AreEqual("20260719T143000Z", dt.ToString());
        }

        [TestMethod]
        public void FormatLocalDateTime()
        {
            var dt = new ICalDateTime(new DateTime(2026, 7, 19, 14, 30, 0), false, false, "America/New_York");
            Assert.AreEqual("20260719T143000", dt.ToString());
            Assert.AreEqual("America/New_York", dt.TimeZoneId);
        }

        [TestMethod]
        public void FormatDateOnly()
        {
            var dt = new ICalDateTime(new DateTime(2026, 7, 19), false, true, null);
            Assert.AreEqual("20260719", dt.ToString());
        }

        [TestMethod]
        public void RoundTripUtc()
        {
            var dt = ICalDateTime.Parse("20260719T143000Z");
            Assert.AreEqual("20260719T143000Z", dt.ToString());
        }

        [TestMethod]
        public void RoundTripDateOnly()
        {
            var dt = ICalDateTime.Parse("20260719");
            Assert.AreEqual("20260719", dt.ToString());
        }

        [TestMethod]
        public void AsDateTimeOffsetUtc()
        {
            var dt = ICalDateTime.Parse("20260719T143000Z");
            var dto = dt.AsDateTimeOffset();
            Assert.AreEqual(TimeSpan.Zero, dto.Offset);
            Assert.AreEqual(2026, dto.Year);
            Assert.AreEqual(14, dto.Hour);
        }
    }
}