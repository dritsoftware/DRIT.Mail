namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MimeReaderTests
    {
        [TestMethod]
        public void ParseSimpleTextMessage()
        {
            string eml = "From: sender@example.com\r\n" +
                         "To: recipient@example.com\r\n" +
                         "Subject: Test Subject\r\n" +
                         "Date: Fri, 18 Jul 2026 14:30:00 +0200\r\n" +
                         "Message-ID: <test@example.com>\r\n" +
                         "Content-Type: text/plain; charset=utf-8\r\n" +
                         "\r\n" +
                         "Hello, World!";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(eml));
            var message = MimeMessage.Load(ms);

            Assert.AreEqual("Test Subject", message.Subject);
            Assert.AreEqual("sender@example.com", message.From.Mailboxes[0].Address);
            Assert.AreEqual("recipient@example.com", message.To.Mailboxes[0].Address);
            Assert.AreEqual("test@example.com", message.MessageId);
            Assert.IsNotNull(message.Date);
            Assert.AreEqual("Hello, World!", message.TextBody);
            Assert.IsNull(message.HtmlBody);
        }

        [TestMethod]
        public void ParseMultipartAlternative()
        {
            string boundary = "altboundary";
            string eml = "From: sender@example.com\r\n" +
                         "To: recipient@example.com\r\n" +
                         "Subject: Multipart Test\r\n" +
                         "MIME-Version: 1.0\r\n" +
                         "Content-Type: multipart/alternative; boundary=\"" + boundary + "\"\r\n" +
                         "\r\n" +
                         "--" + boundary + "\r\n" +
                         "Content-Type: text/plain; charset=utf-8\r\n" +
                         "\r\n" +
                         "Plain text body\r\n" +
                         "--" + boundary + "\r\n" +
                         "Content-Type: text/html; charset=utf-8\r\n" +
                         "\r\n" +
                         "<p>HTML body</p>\r\n" +
                         "--" + boundary + "--\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(eml));
            var message = MimeMessage.Load(ms);

            Assert.AreEqual("Plain text body", message.TextBody?.Trim());
            Assert.AreEqual("<p>HTML body</p>", message.HtmlBody?.Trim());
        }

        [TestMethod]
        public void ParseMultipartMixedWithAttachment()
        {
            string boundary = "mixboundary";
            string eml = "From: sender@example.com\r\n" +
                         "To: recipient@example.com\r\n" +
                         "Subject: Attachment Test\r\n" +
                         "MIME-Version: 1.0\r\n" +
                         "Content-Type: multipart/mixed; boundary=\"" + boundary + "\"\r\n" +
                         "\r\n" +
                         "--" + boundary + "\r\n" +
                         "Content-Type: text/plain; charset=utf-8\r\n" +
                         "\r\n" +
                         "Body text\r\n" +
                         "--" + boundary + "\r\n" +
                         "Content-Type: application/octet-stream\r\n" +
                         "Content-Disposition: attachment; filename=\"test.bin\"\r\n" +
                         "Content-Transfer-Encoding: base64\r\n" +
                         "\r\n" +
                         "SGVsbG8=\r\n" +
                         "--" + boundary + "--\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(eml));
            var message = MimeMessage.Load(ms);

            Assert.AreEqual("Body text", message.TextBody?.Trim());
            Assert.AreEqual(1, message.Attachments.Count);
            Assert.AreEqual("test.bin", message.Attachments[0].FileName);
            CollectionAssert.AreEqual(new byte[] { 0x48, 0x65, 0x6C, 0x6C, 0x6F }, message.Attachments[0].GetContent());
        }

        [TestMethod]
        public void ParseEncodedSubject()
        {
            string eml = "From: sender@example.com\r\n" +
                         "Subject: =?utf-8?B?SGVsbG8gV29ybGQ=?=\r\n" +
                         "Content-Type: text/plain; charset=utf-8\r\n" +
                         "\r\n" +
                         "Body";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(eml));
            var message = MimeMessage.Load(ms);
            Assert.AreEqual("Hello World", message.Subject);
        }
    }
}