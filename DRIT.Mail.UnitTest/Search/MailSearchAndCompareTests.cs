namespace DRIT.Mail.UnitTest.Search
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Comparison;
    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Search;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     What a search criterion matches and what the comparison of two messages sees.
    /// </summary>
    [TestClass]
    public class MailSearchAndCompareTests
    {
        private static MapiMessage FromEml(string text)
        {
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(text)))
            {
                return MailMessageConverter.EmlToMapiMessage(stream, MailMessageFormat.Msg);
            }
        }

        private static string Eml(string from, string to, string subject, string date, string body, string extra = "")
        {
            return "From: " + from + "\r\nTo: " + to + "\r\nSubject: " + subject + "\r\n" + (date == null ? string.Empty : "Date: " + date + "\r\n")
                   + extra + "Message-ID: <id@example.com>\r\nContent-Type: text/plain; charset=utf-8\r\n\r\n" + body + "\r\n";
        }

        private static string Rfc1123(DateTime utc)
        {
            return utc.ToString("ddd, dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture) + " +0000";
        }

        // ------------------------------------------------------------------ search

        [TestMethod]
        public void FromContains_FindsTheAddressOfASenderThatHasAName()
        {
            var message = FromEml(Eml("Alice Example <alice@example.com>", "bob@example.net", "hi", null, "x"));

            Assert.IsTrue(new MailSearchCriteria { FromContains = "alice@example.com" }.Matches(message), "by the address");
            Assert.IsTrue(new MailSearchCriteria { FromContains = "ALICE EXAMPLE" }.Matches(message), "by the name, any case");
            Assert.IsFalse(new MailSearchCriteria { FromContains = "carol" }.Matches(message));
        }

        [TestMethod]
        public void SentAfter_LocalTime_IsComparedAsTheSameInstantAsUtc()
        {
            DateTime localStart = new DateTime(2025, 11, 22, 0, 0, 0, DateTimeKind.Local);
            DateTime sent = localStart.ToUniversalTime().AddMinutes(30);
            var message = FromEml(Eml("a@example.com", "b@example.net", "s", Rfc1123(sent), "x"));

            Assert.IsTrue(new MailSearchCriteria { SentAfter = localStart }.Matches(message), "30 minutes after the local start");
            Assert.IsFalse(new MailSearchCriteria { SentAfter = localStart.AddHours(1) }.Matches(message));
            Assert.IsTrue(new MailSearchCriteria { SentBefore = localStart.AddHours(1) }.Matches(message));
            Assert.IsFalse(new MailSearchCriteria { SentBefore = localStart }.Matches(message));
        }

        [TestMethod]
        public void SentAfter_UtcTime_IsNotShiftedByTheOffsetOfTheComputer()
        {
            var message = FromEml(Eml("a@example.com", "b@example.net", "s", "Fri, 21 Nov 2025 23:30:00 +0000", "x"));

            Assert.IsTrue(new MailSearchCriteria { SentAfter = new DateTime(2025, 11, 21, 23, 0, 0, DateTimeKind.Utc) }.Matches(message));
            Assert.IsFalse(new MailSearchCriteria { SentAfter = new DateTime(2025, 11, 22, 0, 0, 0, DateTimeKind.Utc) }.Matches(message));
        }

        [TestMethod]
        public void SentAfter_MessageWithoutAnyTime_DoesNotMatch()
        {
            var message = new MapiEmailMessage();
            message.Subject = "draft";

            Assert.IsFalse(new MailSearchCriteria { SentAfter = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc) }.Matches(message));
        }

        // ------------------------------------------------------------------ comparison

        [TestMethod]
        public void Compare_SameMessage_IsEqual()
        {
            string text = Eml("a@example.com", "b@example.net", "s", "Fri, 21 Nov 2025 10:00:00 +0000", "x");

            Assert.IsTrue(new MailMessageComparer().Compare(FromEml(text), FromEml(text)).AreEqual);
        }

        [TestMethod]
        public void Compare_OtherRecipientAddress_IsADifference()
        {
            var first = FromEml(Eml("a@example.com", "bob@example.net", "s", null, "x"));
            var second = FromEml(Eml("a@example.com", "mallory@example.org", "s", null, "x"));

            var result = new MailMessageComparer().Compare(first, second);

            Assert.IsFalse(result.AreEqual);
            Assert.IsTrue(result.Differences.Any(d => d.Contains("bob@example.net")));
            Assert.IsTrue(result.Differences.Any(d => d.Contains("mallory@example.org")));
        }

        [TestMethod]
        public void Compare_RecipientsInAnotherOrder_AreEqual()
        {
            var first = FromEml(Eml("a@example.com", "bob@example.net, carol@example.net", "s", null, "x"));
            var second = FromEml(Eml("a@example.com", "carol@example.net, bob@example.net", "s", null, "x"));

            Assert.IsTrue(new MailMessageComparer().Compare(first, second).AreEqual);
        }

        [TestMethod]
        public void Compare_OtherAttachmentBytes_IsADifference()
        {
            string withAttachment(string base64) =>
                "From: a@example.com\r\nTo: b@example.net\r\nSubject: s\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"b\"\r\n\r\n" +
                "--b\r\nContent-Type: text/plain\r\n\r\nbody\r\n--b\r\nContent-Type: application/octet-stream; name=\"f.bin\"\r\nContent-Disposition: attachment; filename=\"f.bin\"\r\n" +
                "Content-Transfer-Encoding: base64\r\n\r\n" + base64 + "\r\n--b--\r\n";

            var first = FromEml(withAttachment("AQID"));
            var second = FromEml(withAttachment("AQIE"));

            var result = new MailMessageComparer().Compare(first, second);

            Assert.IsFalse(result.AreEqual);
            Assert.IsTrue(result.Differences.Any(d => d.Contains("Attachment")));
        }

        [TestMethod]
        public void Compare_OtherDateAndImportance_AreDifferences()
        {
            var first = FromEml(Eml("a@example.com", "b@example.net", "s", "Fri, 21 Nov 2025 10:00:00 +0000", "x"));
            var second = FromEml(Eml("a@example.com", "b@example.net", "s", "Fri, 21 Nov 2025 11:00:00 +0000", "x", "Importance: high\r\n"));

            var result = new MailMessageComparer().Compare(first, second);

            Assert.IsTrue(result.Differences.Any(d => d.StartsWith("ClientSubmitTime", StringComparison.Ordinal)));
            Assert.IsTrue(result.Differences.Any(d => d.StartsWith("Importance", StringComparison.Ordinal)));
        }

        [TestMethod]
        public void Compare_TextWithOtherLineBreaks_IsEqual()
        {
            var first = FromEml(Eml("a@example.com", "b@example.net", "s", null, "line 1\r\nline 2"));
            var second = FromEml(Eml("a@example.com", "b@example.net", "s", null, "line 1\nline 2"));
            first.Body = "line 1\r\nline 2";
            second.Body = "line 1\nline 2";

            Assert.IsTrue(new MailMessageComparer().Compare(first, second).AreEqual);
        }

        [TestMethod]
        public void Compare_WhiteSpaceAtTheEndsAndALineBreakAtTheEndOfTheBody_AreNotDifferences()
        {
            var first = FromEml(Eml("Alice <a@example.com>", "Bob <bob@example.net>", "subject", null, "text"));
            var second = FromEml(Eml("Alice <a@example.com>", "Bob <bob@example.net>", "subject", null, "text"));
            first.Subject = "subject ";
            first.SenderName = "Alice ";
            first.Body = "text";
            second.Body = "text\r\n\r\n";
            first.Recipients[0].DisplayName = "Bob ";

            Assert.IsTrue(new MailMessageComparer().Compare(first, second).AreEqual);
        }

        [TestMethod]
        public void Compare_AppointmentsOfOtherYears_AreDifferent()
        {
            var first = new MapiAppointment { Subject = "Review", Location = "Room" };
            first.AppointmentStartWhole = new DateTime(2025, 11, 22, 9, 0, 0, DateTimeKind.Utc);
            first.AppointmentEndWhole = new DateTime(2025, 11, 22, 10, 0, 0, DateTimeKind.Utc);
            var second = new MapiAppointment { Subject = "Review", Location = "Room" };
            second.AppointmentStartWhole = new DateTime(2030, 11, 22, 9, 0, 0, DateTimeKind.Utc);
            second.AppointmentEndWhole = new DateTime(2030, 11, 22, 10, 0, 0, DateTimeKind.Utc);

            var result = new MailMessageComparer().Compare(first, second);

            Assert.IsFalse(result.AreEqual);
            Assert.IsTrue(result.Differences.Any(d => d.StartsWith("AppointmentStartWhole", StringComparison.Ordinal)));
        }

        [TestMethod]
        public void Compare_ContactsThatDifferInTheEmailAddressOrPhone_AreDifferent()
        {
            var first = new MapiContact { DisplayName = "Ada", Email1EmailAddress = "ada@example.com", MobileTelephoneNumber = "1" };
            var second = new MapiContact { DisplayName = "Ada", Email1EmailAddress = "ada@example.org", MobileTelephoneNumber = "2" };

            var result = new MailMessageComparer().Compare(first, second);

            Assert.IsTrue(result.Differences.Any(d => d.StartsWith("Email1EmailAddress", StringComparison.Ordinal)));
            Assert.IsTrue(result.Differences.Any(d => d.StartsWith("MobileTelephoneNumber", StringComparison.Ordinal)));
        }
    }
}
