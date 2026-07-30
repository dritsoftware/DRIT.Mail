namespace DRIT.Mail.UnitTest.Conversion
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class EmlToMsgConversionTests
    {
        [TestMethod]
        public void Eml_ToMapiMessage_PreservesSubjectAndBody()
        {
            var builder = new Rfc.Mime.MimeMessageBuilder()
                .Subject("EML to MSG Test")
                .TextBody("Plain text from EML")
                .From(new Rfc.Mime.MailboxAddress("sender@test.com"))
                .To(new Rfc.Mime.MailboxAddress("recipient@test.com"));

            var mime = builder.Build();

            using var emlStream = new MemoryStream();
            mime.Write(emlStream);
            emlStream.Position = 0;

            var mapiMessage = MailMessageConverter.EmlToMapiMessage(emlStream, MailMessageFormat.Msg);

            Assert.AreEqual("IPM.Note", mapiMessage.MessageClass);
            Assert.AreEqual("EML to MSG Test", mapiMessage.Subject);
            Assert.IsNotNull(mapiMessage.Body);
            Assert.IsTrue(mapiMessage.Body.Contains("Plain text from EML"));
        }

        [TestMethod]
        public void Eml_ToMapiMessage_PreservesSender()
        {
            var builder = new Rfc.Mime.MimeMessageBuilder()
                .Subject("Sender Test")
                .TextBody("Body")
                .From(new Rfc.Mime.MailboxAddress("John Doe", "john@example.com"));

            var mime = builder.Build();

            using var emlStream = new MemoryStream();
            mime.Write(emlStream);
            emlStream.Position = 0;

            var mapiMessage = MailMessageConverter.EmlToMapiMessage(emlStream, MailMessageFormat.Msg);

            Assert.AreEqual("John Doe", mapiMessage.SenderName);
            Assert.AreEqual("john@example.com", mapiMessage.SenderEmailAddress);
        }

        [TestMethod]
        public void Eml_ToMapiMessage_PreservesHtmlBody()
        {
            var builder = new Rfc.Mime.MimeMessageBuilder()
                .Subject("HTML EML Test")
                .HtmlBody("<html><body><p>HTML content</p></body></html>");

            var mime = builder.Build();

            using var emlStream = new MemoryStream();
            mime.Write(emlStream);
            emlStream.Position = 0;

            var mapiMessage = MailMessageConverter.EmlToMapiMessage(emlStream, MailMessageFormat.Msg);

            Assert.IsNotNull(mapiMessage.BodyHtml);
            Assert.IsTrue(mapiMessage.BodyHtml.Contains("HTML content"));
        }

        [TestMethod]
        public void Eml_ToMapiMessage_PreservesAttachments()
        {
            var builder = new Rfc.Mime.MimeMessageBuilder()
                .Subject("Attachment Test")
                .TextBody("Body with attachment")
                .Attachment("test.txt", new byte[] { 1, 2, 3, 4, 5 });

            var mime = builder.Build();

            using var emlStream = new MemoryStream();
            mime.Write(emlStream);
            emlStream.Position = 0;

            var mapiMessage = MailMessageConverter.EmlToMapiMessage(emlStream, MailMessageFormat.Msg);

            Assert.AreEqual(1, mapiMessage.Attachments.Count);
            Assert.AreEqual("test.txt", mapiMessage.Attachments[0].AttachLongFilename);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4, 5 }, mapiMessage.Attachments[0].AttachDataBinary);
        }
    }
}