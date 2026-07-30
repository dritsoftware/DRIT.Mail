namespace DRIT.Mail.UnitTest.Conversion
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.API.Messages;
    using DRIT.Mail.Msg;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MsgToHtmlConversionTests
    {
        [TestMethod]
        public void MapiMessageToHtml_Stream_ProducesValidHtml()
        {
            var message = new MapiMessage();
            var api = Message.Create(message);
            api.SetSender("sender@example.com");
            api.Subject = "HTML Export Test";
            api.HtmlBody = "<p>Hello <b>world</b></p>";

            var recipient = new MapiRecipient();
            recipient.DisplayName = "recipient@example.com";
            recipient.AddressType = "SMTP";
            recipient.EmailAddress = "recipient@example.com";
            recipient.RecipientType = 1;
            message.Recipients.Add(recipient);

            using var stream = new MemoryStream();
            MailMessageConverter.MapiMessageToHtml(message, stream);

            stream.Position = 0;
            var html = Encoding.UTF8.GetString(stream.ToArray());

            Assert.IsTrue(html.Contains("<!DOCTYPE html>"));
            Assert.IsTrue(html.Contains("<html>"));
            Assert.IsTrue(html.Contains("HTML Export Test"));
            Assert.IsTrue(html.Contains("sender@example.com"));
            Assert.IsTrue(html.Contains("recipient@example.com"));
            Assert.IsTrue(html.Contains("<p>Hello <b>world</b></p>"));
        }

        [TestMethod]
        public void MapiMessageToHtml_FallsBackToPlainTextBody()
        {
            var message = new MapiMessage();
            var api = Message.Create(message);
            api.SetSender("sender@example.com");
            api.Subject = "Plain Text HTML";
            api.Body = "This is plain text content";

            using var stream = new MemoryStream();
            MailMessageConverter.MapiMessageToHtml(message, stream);

            stream.Position = 0;
            var html = Encoding.UTF8.GetString(stream.ToArray());

            Assert.IsTrue(html.Contains("<pre>"));
            Assert.IsTrue(html.Contains("This is plain text content"));
        }

        [TestMethod]
        public void MapiMessageToHtml_File_CreatesFile()
        {
            var message = new MapiMessage();
            var api = Message.Create(message);
            api.SetSender("sender@example.com");
            api.Subject = "File HTML Test";
            api.HtmlBody = "<p>Body</p>";

            var tempFile = Path.Combine(Path.GetTempPath(), "drit_html_test_" + System.Guid.NewGuid().ToString("N") + ".html");
            try
            {
                MailMessageConverter.MapiMessageToHtml(message, tempFile);

                Assert.IsTrue(File.Exists(tempFile));
                var html = File.ReadAllText(tempFile, Encoding.UTF8);
                Assert.IsTrue(html.Contains("File HTML Test"));
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [TestMethod]
        public void MapiMessageToHtml_NullMessage_Throws()
        {
            using var stream = new MemoryStream();
            Assert.ThrowsException<ArgumentNullException>(() => MailMessageConverter.MapiMessageToHtml((MapiMessage)null!, stream));
        }

        [TestMethod]
        public void MapiMessageToHtml_NullStream_Throws()
        {
            var message = new MapiMessage();
            Assert.ThrowsException<ArgumentNullException>(() => MailMessageConverter.MapiMessageToHtml(message, (Stream)null!));
        }

        [TestMethod]
        public void MailFile_Save_HtmlFormat_ProducesHtmlFile()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "Facade HTML";
            msgMessage.BodyHtml = "<p>Facade body</p>";
            msgMessage.Save();

            msgStream.Position = 0;
            var loaded = MailFile.Load(msgStream, MailMessageFormat.Msg);

            using var htmlStream = new MemoryStream();
            loaded.Save(htmlStream, MailMessageFormat.Html);

            htmlStream.Position = 0;
            var html = Encoding.UTF8.GetString(htmlStream.ToArray());
            Assert.IsTrue(html.Contains("Facade HTML"));
            Assert.IsTrue(html.Contains("Facade body"));
        }

        [TestMethod]
        public void DetectFormatFromExtension_HtmlExtension()
        {
            Assert.AreEqual(MailMessageFormat.Html, MailFile.DetectFormatFromExtension("test.html"));
            Assert.AreEqual(MailMessageFormat.Html, MailFile.DetectFormatFromExtension("test.htm"));
        }
    }
}