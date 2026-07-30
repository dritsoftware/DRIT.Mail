namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Mime.Parsing;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DateParserTests
    {
        [TestMethod]
        public void ParseStandardDate()
        {
            var result = DateParser.Parse("Fri, 18 Jul 2026 14:30:00 +0200");
            Assert.IsNotNull(result);
            Assert.AreEqual(2026, result!.Value.Year);
            Assert.AreEqual(7, result.Value.Month);
            Assert.AreEqual(18, result.Value.Day);
            Assert.AreEqual(14, result.Value.Hour);
            Assert.AreEqual(30, result.Value.Minute);
            Assert.AreEqual(0, result.Value.Second);
            Assert.AreEqual(2, result.Value.Offset.Hours);
        }

        [TestMethod]
        public void ParseDateWithoutDayOfWeek()
        {
            var result = DateParser.Parse("18 Jul 2026 14:30:00 +0200");
            Assert.IsNotNull(result);
            Assert.AreEqual(2026, result!.Value.Year);
        }

        [TestMethod]
        public void ParseUtcDate()
        {
            var result = DateParser.Parse("Fri, 18 Jul 2026 14:30:00 +0000");
            Assert.IsNotNull(result);
            Assert.AreEqual(TimeSpan.Zero, result!.Value.Offset);
        }

        [TestMethod]
        public void ParseObsoleteTimeZone()
        {
            var result = DateParser.Parse("Fri, 18 Jul 2026 14:30:00 UT");
            Assert.IsNotNull(result);
            Assert.AreEqual(TimeSpan.Zero, result!.Value.Offset);
        }

        [TestMethod]
        public void ParseNullReturnsNull()
        {
            var result = DateParser.Parse(null!);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void ParseEmptyReturnsNull()
        {
            var result = DateParser.Parse(string.Empty);
            Assert.IsNull(result);
        }
    }
}