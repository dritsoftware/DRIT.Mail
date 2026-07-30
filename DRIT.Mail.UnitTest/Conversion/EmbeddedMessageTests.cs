namespace DRIT.Mail.UnitTest.Conversion
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class EmbeddedMessageTests
    {
        [TestMethod]
        public void MapiAttachment_EmbeddedMessage_PropertyWorks()
        {
            var attachment = new MapiAttachment();
            var embedded = new MapiEmailMessage();
            embedded.Subject = "Embedded Subject";

            attachment.AttachMethod = 5;
            attachment.EmbeddedMessage = embedded;

            Assert.IsNotNull(attachment.EmbeddedMessage);
            Assert.AreEqual("Embedded Subject", attachment.EmbeddedMessage.Subject);
        }

        [TestMethod]
        public void MapiAttachment_IsEmbeddedMessage_WhenAttachMethodIsFive()
        {
            var attachment = new MapiAttachment();
            attachment.AttachMethod = 5;
            Assert.IsTrue(attachment.IsEmbeddedMessage);
        }

        [TestMethod]
        public void MapiAttachment_IsNotEmbeddedMessage_WhenAttachMethodIsOne()
        {
            var attachment = new MapiAttachment();
            attachment.AttachMethod = 1;
            Assert.IsFalse(attachment.IsEmbeddedMessage);
        }

        [TestMethod]
        public void MsgMessage_From_CreatesEmbeddedMessageAttachment_InMemory()
        {
            var embeddedContent = new MapiEmailMessage();
            embeddedContent.Subject = "Embedded Content";

            var attachment = new MapiAttachment();
            attachment.AttachMethod = 5;
            attachment.EmbeddedMessage = embeddedContent;

            using var targetStream = new MemoryStream();
            var target = MsgMapiMessage.Create(targetStream);
            target.Attachments.Add(attachment);

            Assert.AreEqual(1, target.Attachments.Count);
            Assert.IsTrue(target.Attachments[0].IsEmbeddedMessage);
            Assert.IsNotNull(target.Attachments[0].EmbeddedMessage);
        }

        [TestMethod]
        public void MsgMessage_From_CopiesBothRegularAndEmbeddedAttachments_InMemory()
        {
            var fileAttachment = new MapiAttachment();
            fileAttachment.AttachMethod = 1;
            fileAttachment.AttachLongFilename = "file.txt";
            fileAttachment.AttachDataBinary = new byte[] { 1, 2, 3 };

            var embeddedAttachment = new MapiAttachment();
            embeddedAttachment.AttachMethod = 5;
            var embedded = new MapiEmailMessage();
            embedded.Subject = "Embedded";
            embeddedAttachment.EmbeddedMessage = embedded;

            using var targetStream = new MemoryStream();
            var target = MsgMapiMessage.Create(targetStream);
            target.Attachments.Add(fileAttachment);
            target.Attachments.Add(embeddedAttachment);

            Assert.AreEqual(2, target.Attachments.Count);

            var embeddedAttachments = target.Attachments.Where(a => a.IsEmbeddedMessage).ToList();
            Assert.AreEqual(1, embeddedAttachments.Count);
            Assert.IsNotNull(embeddedAttachments[0].EmbeddedMessage);
        }
    }
}