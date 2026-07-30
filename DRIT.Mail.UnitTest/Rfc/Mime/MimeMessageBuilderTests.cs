namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MimeMessageBuilderTests
    {
        [TestMethod]
        public void BuildSimpleMessage()
        {
            var message = new MimeMessageBuilder()
                .Subject("Test")
                .From(new MailboxAddress("Sender", "sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .Date(new DateTimeOffset(2026, 7, 18, 14, 30, 0, TimeSpan.FromHours(2)))
                .MessageId("test-id@example.com")
                .TextBody("Hello")
                .Build();

            Assert.AreEqual("Test", message.Subject);
            Assert.AreEqual("sender@example.com", message.From.Mailboxes[0].Address);
            Assert.AreEqual("recipient@example.com", message.To.Mailboxes[0].Address);
            Assert.AreEqual("test-id@example.com", message.MessageId);
            Assert.IsNotNull(message.Date);
            Assert.AreEqual("Hello", message.TextBody);
        }

        [TestMethod]
        public void BuildWithHtmlAndText()
        {
            var message = new MimeMessageBuilder()
                .Subject("Test")
                .From(new MailboxAddress("sender@example.com"))
                .TextBody("Plain")
                .HtmlBody("<p>HTML</p>")
                .Build();

            Assert.AreEqual("Plain", message.TextBody);
            Assert.AreEqual("<p>HTML</p>", message.HtmlBody);
        }

        [TestMethod]
        public void BuildWithAttachment()
        {
            var message = new MimeMessageBuilder()
                .Subject("Test")
                .From(new MailboxAddress("sender@example.com"))
                .TextBody("Body")
                .Attachment("file.txt", new byte[] { 1, 2, 3 }, "text/plain")
                .Build();

            Assert.AreEqual(1, message.Attachments.Count);
            Assert.AreEqual("file.txt", message.Attachments[0].FileName);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, message.Attachments[0].GetContent());
        }

        [TestMethod]
        public void BuildWithInlineAttachment()
        {
            var message = new MimeMessageBuilder()
                .Subject("Test")
                .From(new MailboxAddress("sender@example.com"))
                .HtmlBody("<img src=\"cid:image1\">")
                .InlineAttachment("image1", new byte[] { 0xFF }, "image/png")
                .Build();

            Assert.AreEqual(1, message.Attachments.Count);
            Assert.IsTrue(message.Attachments[0].IsInline);
            Assert.AreEqual("image1", message.Attachments[0].ContentId);
        }

        [TestMethod]
        public void RoundTripSimpleMessage()
        {
            var original = new MimeMessageBuilder()
                .Subject("Round Trip Test")
                .From(new MailboxAddress("Sender", "sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .TextBody("Round trip body")
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var roundTripped = MimeMessage.Load(ms);

            Assert.AreEqual(original.Subject, roundTripped.Subject);
            Assert.AreEqual("sender@example.com", roundTripped.From.Mailboxes[0].Address);
            Assert.AreEqual("recipient@example.com", roundTripped.To.Mailboxes[0].Address);
            Assert.AreEqual("Round trip body", roundTripped.TextBody?.Trim());
        }
    }
}