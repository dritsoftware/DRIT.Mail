namespace DRIT.Mail.UnitTest.Conversion
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MsgToEmlConversionTests
    {
        [TestMethod]
        public void MsgMessage_ToEml_PreservesSubjectAndBody()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "Test EML Subject";
            msgMessage.Body = "Test plain text body";
            msgMessage.Save();

            using var emlStream = new MemoryStream();
            MailMessageConverter.MapiMessageToEml(msgMessage, emlStream);

            emlStream.Position = 0;
            var mime = Rfc.Mime.MimeMessage.Load(emlStream);

            Assert.AreEqual("Test EML Subject", mime.Subject);
            Assert.IsNotNull(mime.TextBody);
            Assert.IsTrue(mime.TextBody.Contains("Test plain text body"));
        }

        [TestMethod]
        public void MsgMessage_ToEml_PreservesSenderAndRecipients()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "Sender Test";
            msgMessage.SenderName = "John Doe";
            msgMessage.SenderEmailAddress = "john@example.com";

            var recipient = new MapiRecipient();
            recipient.DisplayName = "Jane Smith";
            recipient.EmailAddress = "jane@example.com";
            recipient.RecipientType = 1;
            msgMessage.Recipients.Add(recipient);

            msgMessage.Save();

            using var emlStream = new MemoryStream();
            MailMessageConverter.MapiMessageToEml(msgMessage, emlStream);

            emlStream.Position = 0;
            var mime = Rfc.Mime.MimeMessage.Load(emlStream);

            Assert.AreEqual(1, mime.From.Count);
            Assert.AreEqual("John Doe", mime.From.Mailboxes[0].Name);
            Assert.AreEqual("john@example.com", mime.From.Mailboxes[0].Address);
            Assert.AreEqual(1, mime.To.Count);
            Assert.AreEqual("jane@example.com", mime.To.Mailboxes[0].Address);
        }

        [TestMethod]
        public void MsgMessage_ToEml_PreservesHtmlBody()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "HTML Test";
            msgMessage.BodyHtml = "<html><body><p>Hello</p></body></html>";
            msgMessage.Save();

            using var emlStream = new MemoryStream();
            MailMessageConverter.MapiMessageToEml(msgMessage, emlStream);

            emlStream.Position = 0;
            var mime = Rfc.Mime.MimeMessage.Load(emlStream);

            Assert.IsNotNull(mime.HtmlBody);
            Assert.IsTrue(mime.HtmlBody.Contains("<p>Hello</p>"));
        }
    }
}