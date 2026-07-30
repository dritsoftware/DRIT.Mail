namespace DRIT.Mail.Rfc.Mime.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MimeWriterTests
    {
        [TestMethod]
        public void WriteSimpleMessage()
        {
            var message = new MimeMessageBuilder()
                .Subject("Test Subject")
                .From(new MailboxAddress("Sender", "sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .TextBody("Hello, World!")
                .Build();

            using var ms = new MemoryStream();
            message.Write(ms);
            string eml = Encoding.ASCII.GetString(ms.ToArray());

            Assert.IsTrue(eml.Contains("Subject: Test Subject"));
            Assert.IsTrue(eml.Contains("From: Sender <sender@example.com>"));
            Assert.IsTrue(eml.Contains("To: recipient@example.com"));
            Assert.IsTrue(eml.Contains("Hello, World!"));
        }

        [TestMethod]
        public void WriteMultipartAlternative()
        {
            var message = new MimeMessageBuilder()
                .Subject("Multipart Test")
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .TextBody("Plain text")
                .HtmlBody("<p>HTML</p>")
                .Build();

            using var ms = new MemoryStream();
            message.Write(ms);
            string eml = Encoding.ASCII.GetString(ms.ToArray());

            Assert.IsTrue(eml.Contains("multipart/mixed"), "Expected multipart/mixed: " + eml);
            Assert.IsTrue(eml.Contains("multipart/alternative"));
            Assert.IsTrue(eml.Contains("Plain text"));
            Assert.IsTrue(eml.Contains("<p>HTML</p>"));
        }

        [TestMethod]
        public void WriteWithAttachment()
        {
            var message = new MimeMessageBuilder()
                .Subject("Attachment Test")
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("recipient@example.com"))
                .TextBody("Body")
                .Attachment("test.bin", new byte[] { 1, 2, 3 })
                .Build();

            using var ms = new MemoryStream();
            message.Write(ms);
            string eml = Encoding.ASCII.GetString(ms.ToArray());

            Assert.IsTrue(eml.Contains("Content-Disposition: attachment"));
            Assert.IsTrue(eml.Contains("filename="));
            Assert.IsTrue(eml.Contains("test.bin"));
            Assert.IsTrue(eml.Contains("Content-Transfer-Encoding: base64"));
        }
    }
}