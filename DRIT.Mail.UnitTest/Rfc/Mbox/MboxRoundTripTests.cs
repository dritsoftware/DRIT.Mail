namespace DRIT.Mail.Rfc.Mbox.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MboxRoundTripTests
    {
        [TestMethod]
        public void RoundTrip_SingleMessage_PreservesFields()
        {
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Round-trip test")
                .Date(new DateTimeOffset(2026, 7, 20, 14, 30, 0, TimeSpan.FromHours(2)))
                .TextBody("Hello, World!")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(original);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            MimeMessage? read = reader.ReadMessage();

            Assert.IsNotNull(read);
            Assert.AreEqual("Round-trip test", read!.Subject);
            Assert.AreEqual("sender@example.com", read.From.Mailboxes[0].Address);
            Assert.AreEqual("receiver@example.com", read.To.Mailboxes[0].Address);
            Assert.AreEqual("Hello, World!", read.TextBody?.Trim());
        }

        [TestMethod]
        public void RoundTrip_TwoMessages_PreservesBoth()
        {
            var msg1 = new MimeMessageBuilder()
                .From(new MailboxAddress("sender1@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("First message")
                .TextBody("First body")
                .Build();

            var msg2 = new MimeMessageBuilder()
                .From(new MailboxAddress("sender2@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Second message")
                .TextBody("Second body")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(msg1);
                writer.WriteMessage(msg2);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            var messages = new List<MimeMessage>(reader.ReadAllMessages());

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("First message", messages[0].Subject);
            Assert.AreEqual("First body", messages[0].TextBody?.Trim());
            Assert.AreEqual("Second message", messages[1].Subject);
            Assert.AreEqual("Second body", messages[1].TextBody?.Trim());
        }

        [TestMethod]
        public void RoundTrip_BodyWithFromSpaceLine_Lossless()
        {
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("From line test")
                .TextBody("From someone in the body\r\nNormal line")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(original);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            MimeMessage? read = reader.ReadMessage();

            Assert.IsNotNull(read);
            Assert.IsTrue(read!.TextBody!.Contains("From someone in the body"), "From line should survive round-trip");
            Assert.IsTrue(read.TextBody.Contains("Normal line"), "Normal line should survive round-trip");
        }

        [TestMethod]
        public void RoundTrip_BodyWithQuotedFromLine_Lossless()
        {
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Quoted From test")
                .TextBody(">From quoted in the body\r\n>>From double-quoted\r\nNormal line")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(original);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            MimeMessage? read = reader.ReadMessage();

            Assert.IsNotNull(read);
            Assert.IsTrue(read!.TextBody!.Contains(">From quoted in the body"), "Quoted From should survive round-trip");
            Assert.IsTrue(read.TextBody.Contains(">>From double-quoted"), "Double-quoted From should survive round-trip");
            Assert.IsTrue(read.TextBody.Contains("Normal line"), "Normal line should survive round-trip");
        }

        [TestMethod]
        public void RoundTrip_MultipartMessage_PreservesBothParts()
        {
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Multipart round-trip")
                .TextBody("Plain text body")
                .HtmlBody("<p>HTML body</p>")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(original);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            MimeMessage? read = reader.ReadMessage();

            Assert.IsNotNull(read);
            Assert.AreEqual("Multipart round-trip", read!.Subject);
            Assert.AreEqual("Plain text body", read.TextBody?.Trim());
            Assert.AreEqual("<p>HTML body</p>", read.HtmlBody?.Trim());
        }

        [TestMethod]
        public void RoundTrip_MessageWithAttachment_PreservesAttachment()
        {
            var content = new byte[] { 0x48, 0x65, 0x6C, 0x6C, 0x6F };
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Attachment round-trip")
                .TextBody("Body with attachment")
                .Attachment("test.bin", content, "application/octet-stream")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(original);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            MimeMessage? read = reader.ReadMessage();

            Assert.IsNotNull(read);
            Assert.AreEqual(1, read!.Attachments.Count);
            Assert.AreEqual("test.bin", read.Attachments[0].FileName);
            CollectionAssert.AreEqual(content, read.Attachments[0].GetContent());
        }

        [TestMethod]
        public void RoundTrip_MultipleMessagesWithFromLines_Lossless()
        {
            var messages = new List<MimeMessage>
            {
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender1@example.com"))
                    .To(new MailboxAddress("receiver@example.com"))
                    .Subject("First")
                    .TextBody("From in body\r\nLine 2")
                    .Build(),
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender2@example.com"))
                    .To(new MailboxAddress("receiver@example.com"))
                    .Subject("Second")
                    .TextBody(">From quoted\r\nLine 2")
                    .Build(),
                new MimeMessageBuilder()
                    .From(new MailboxAddress("sender3@example.com"))
                    .To(new MailboxAddress("receiver@example.com"))
                    .Subject("Third")
                    .TextBody("Normal body\r\nNo From lines")
                    .Build(),
            };

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                foreach (var msg in messages)
                {
                    writer.WriteMessage(msg);
                }
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            var read = new List<MimeMessage>(reader.ReadAllMessages());

            Assert.AreEqual(3, read.Count);
            Assert.AreEqual("First", read[0].Subject);
            Assert.IsTrue(read[0].TextBody!.Contains("From in body"));
            Assert.AreEqual("Second", read[1].Subject);
            Assert.IsTrue(read[1].TextBody!.Contains(">From quoted"));
            Assert.AreEqual("Third", read[2].Subject);
            Assert.IsTrue(read[2].TextBody!.Contains("Normal body"));
        }

        [TestMethod]
        public void RoundTrip_EmptyBody_PreservesMessage()
        {
            var original = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Empty body")
                .TextBody(string.Empty)
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(original);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            MimeMessage? read = reader.ReadMessage();

            Assert.IsNotNull(read);
            Assert.AreEqual("Empty body", read!.Subject);
        }

        [TestMethod]
        public void RoundTrip_WriteToReadFromSameStream_WorksCorrectly()
        {
            var msg1 = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("First")
                .TextBody("First body")
                .Build();

            var msg2 = new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject("Second")
                .TextBody("Second body")
                .Build();

            using var ms = new MemoryStream();
            using (var writer = new MboxWriter(ms, true))
            {
                writer.WriteMessage(msg1);
                writer.WriteMessage(msg2);
            }

            ms.Position = 0;
            using var reader = new MboxReader(ms);
            var messages = new List<MimeMessage>(reader.ReadAllMessages());

            Assert.AreEqual(2, messages.Count);
            Assert.AreEqual("First", messages[0].Subject);
            Assert.AreEqual("Second", messages[1].Subject);
        }
    }
}