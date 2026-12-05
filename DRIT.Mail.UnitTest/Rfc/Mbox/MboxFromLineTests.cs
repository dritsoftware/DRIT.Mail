namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.Globalization;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxFromLineTests
    {
        [TestMethod]
        public void Parse_CtimeTimestamp_ParsesCorrectly()
        {
            string rawLine = "From sender@example.com Thu Feb 22 17:39:32 +0000 2018";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);
            Assert.IsNotNull(fromLine.Timestamp);
            Assert.AreEqual(2018, fromLine.Timestamp.Value.Year);
            Assert.AreEqual(2, fromLine.Timestamp.Value.Month);
            Assert.AreEqual(22, fromLine.Timestamp.Value.Day);
            Assert.AreEqual(17, fromLine.Timestamp.Value.Hour);
            Assert.AreEqual(39, fromLine.Timestamp.Value.Minute);
            Assert.AreEqual(32, fromLine.Timestamp.Value.Second);
        }

        [TestMethod]
        public void Parse_Iso8601Timestamp_ParsesCorrectly()
        {
            string rawLine = "From sender@example.com Wed Apr 16 14:35:04 2008";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);
            Assert.IsNotNull(fromLine.Timestamp);
            Assert.AreEqual(2008, fromLine.Timestamp.Value.Year);
            Assert.AreEqual(4, fromLine.Timestamp.Value.Month);
            Assert.AreEqual(16, fromLine.Timestamp.Value.Day);
            Assert.AreEqual(14, fromLine.Timestamp.Value.Hour);
            Assert.AreEqual(35, fromLine.Timestamp.Value.Minute);
            Assert.AreEqual(4, fromLine.Timestamp.Value.Second);
            Assert.AreEqual(TimeSpan.Zero, fromLine.Timestamp.Value.Offset);
        }

        [TestMethod]
        public void Parse_Iso8601WithOffset_ParsesCorrectly()
        {
            string rawLine = "From sender@example.com 2008-04-16T14:35:04+02:00";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);
            Assert.IsNotNull(fromLine.Timestamp);
            Assert.AreEqual(TimeSpan.FromHours(2), fromLine.Timestamp.Value.Offset);
        }

        [TestMethod]
        public void Parse_MissingTimestamp_TimestampIsNull()
        {
            string rawLine = "From sender@example.com";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);
            Assert.IsNull(fromLine.Timestamp);
        }

        [TestMethod]
        public void Parse_UnparseableTimestamp_TimestampIsNull()
        {
            string rawLine = "From sender@example.com this is not a date";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);
            Assert.IsNull(fromLine.Timestamp);
        }

        [TestMethod]
        public void Parse_SenderInAngleBrackets_BracketsStripped()
        {
            string rawLine = "From <sender@example.com> Thu Feb 22 17:39:32 2018";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);
        }

        [TestMethod]
        public void Parse_MailerDaemon_ParsesCorrectly()
        {
            string rawLine = "From MAILER-DAEMON Thu Feb 22 17:39:32 2018";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("MAILER-DAEMON", fromLine!.EnvelopeSender);
        }

        [TestMethod]
        public void Parse_NullLine_ReturnsNull()
        {
            MboxFromLine? fromLine = MboxFromLine.Parse(null);

            Assert.IsNull(fromLine);
        }

        [TestMethod]
        public void Parse_EmptyLine_ReturnsNull()
        {
            MboxFromLine? fromLine = MboxFromLine.Parse(string.Empty);

            Assert.IsNull(fromLine);
        }

        [TestMethod]
        public void Parse_LineWithoutFromPrefix_ParsesSender()
        {
            string rawLine = "sender@example.com Thu Feb 22 17:39:32 2018";

            MboxFromLine? fromLine = MboxFromLine.Parse(rawLine);

            Assert.IsNotNull(fromLine);
            Assert.AreEqual("sender@example.com", fromLine!.EnvelopeSender);
        }

        [TestMethod]
        public void ToCanonicalString_UtcTimestamp_IsAsctime()
        {
            var timestamp = new DateTimeOffset(2008, 4, 16, 14, 35, 4, TimeSpan.Zero);
            var fromLine = new MboxFromLine("sender@example.com", timestamp, "From sender@example.com");

            string result = fromLine.ToCanonicalString();

            Assert.AreEqual("From sender@example.com Wed Apr 16 14:35:04 2008", result);
        }

        [TestMethod]
        public void ToCanonicalString_OffsetTimestamp_IsAsctimeInUtc()
        {
            var timestamp = new DateTimeOffset(2008, 4, 16, 14, 35, 4, TimeSpan.FromHours(2));
            var fromLine = new MboxFromLine("sender@example.com", timestamp, "From sender@example.com");

            string result = fromLine.ToCanonicalString();

            Assert.AreEqual("From sender@example.com Wed Apr 16 12:35:04 2008", result);
        }

        [TestMethod]
        public void ToCanonicalString_NullTimestamp_OmitsTimestamp()
        {
            var fromLine = new MboxFromLine("sender@example.com", null, "From sender@example.com");

            string result = fromLine.ToCanonicalString();

            Assert.AreEqual("From sender@example.com", result);
        }

        [TestMethod]
        public void Constructor_NullSender_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                new MboxFromLine(null!, DateTimeOffset.UtcNow, "From "));
        }

        [TestMethod]
        public void Constructor_NullRawLine_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                new MboxFromLine("sender", DateTimeOffset.UtcNow, null!));
        }

        [TestMethod]
        public void RawLine_PreservedFromConstructor()
        {
            string rawLine = "From sender@example.com Thu Feb 22 17:39:32 +0000 2018";
            var fromLine = new MboxFromLine("sender@example.com", null, rawLine);

            Assert.AreEqual(rawLine, fromLine.RawLine);
        }
    }
}