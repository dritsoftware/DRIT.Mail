namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxWriterTests
    {
        [TestMethod]
        public void WriteMessage_SimpleMessage_WritesFromLineAndBody()
        {
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test")
                .Date(new DateTimeOffset(2026, 7, 20, 14, 30, 0, TimeSpan.FromHours(2)))
                .TextBody("Hello, World!")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(message);
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.StartsWith("From sender@example.com "), "Should start with From line");
            Assert.IsTrue(result.Contains("Subject: Test"), "Should contain Subject header");
            Assert.IsTrue(result.Contains("Hello, World!"), "Should contain body");
        }

        [TestMethod]
        public void WriteMessage_WithExplicitFromLine_UsesProvidedFromLine()
        {
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test")
                .TextBody("Body")
                .Build();

            var fromLine = new MboxFromLine("custom-sender@example.com", new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), "From custom-sender@example.com");

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(message, fromLine);
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.StartsWith("From custom-sender@example.com "), "Should use provided From line");
        }

        [TestMethod]
        public void WriteMessage_WithExplicitEnvelopeSender_UsesProvidedSender()
        {
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test")
                .Date(new DateTimeOffset(2026, 7, 20, 14, 30, 0, TimeSpan.Zero))
                .TextBody("Body")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(message, "custom-sender@example.org");
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.StartsWith("From custom-sender@example.org "), "Should use provided envelope sender");
        }

        [TestMethod]
        public void WriteMessage_BodyWithFromSpaceLine_IsQuoted()
        {
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test")
                .TextBody("From someone in the body\r\nNormal line")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(message);
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.Contains(">From someone in the body"), "From line in body should be quoted");
            Assert.IsTrue(result.Contains("Normal line"), "Normal line should not be modified");
        }

        [TestMethod]
        public void WriteMessage_BodyWithQuotedFromLine_IsDoubleQuoted()
        {
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test")
                .TextBody(">From quoted in the body\r\nNormal line")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(message);
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.Contains(">>From quoted in the body"), "Quoted From line should be double-quoted");
            Assert.IsTrue(result.Contains("Normal line"), "Normal line should not be modified");
        }

        [TestMethod]
        public void WriteMessage_AsctimeTimestamp_EmittedInFromLine()
        {
            var message = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test")
                .Date(new DateTimeOffset(2008, 4, 16, 14, 35, 4, TimeSpan.Zero))
                .TextBody("Body")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(message);
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.Contains("Wed Apr 16 14:35:04 2008"), "Should contain the asctime timestamp");
        }

        [TestMethod]
        public void WriteMessage_MultipleMessages_WritesAllWithSeparators()
        {
            var msg1 = new MimeMessageBuilder()
                .From(new MailboxAddress("sender1@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("First")
                .TextBody("First body")
                .Build();

            var msg2 = new MimeMessageBuilder()
                .From(new MailboxAddress("sender2@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Second")
                .TextBody("Second body")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(msg1);
                writer.WriteMessage(msg2);
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.Contains("From sender1@example.com"), "Should contain first From line");
            Assert.IsTrue(result.Contains("From sender2@example.com"), "Should contain second From line");
            Assert.IsTrue(result.Contains("Subject: First"), "Should contain first subject");
            Assert.IsTrue(result.Contains("Subject: Second"), "Should contain second subject");
        }

        [TestMethod]
        public void WriteMessage_NullMessage_Throws()
        {
            using var ms = new MemoryStream();
            var writer = new MboxWriter(ms);
            Assert.ThrowsException<ArgumentNullException>(() => writer.WriteMessage(null!));
        }

        [TestMethod]
        public void WriteMessage_NullStream_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new MboxWriter(null!));
        }

        [TestMethod]
        public void WriteMessage_NoFromHeader_UsesMailerDaemon()
        {
            var message = new MimeMessageBuilder()
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Test")
                .TextBody("Body")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms))
            {
                writer.WriteMessage(message);
            }

            string result = Encoding.ASCII.GetString(ms.ToArray());
            Assert.IsTrue(result.StartsWith("From MAILER-DAEMON "), "Should use MAILER-DAEMON as fallback sender");
        }
    }
}