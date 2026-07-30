namespace DRIT.Mail.UnitTest.Conversion
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AttachmentDeepCopyTests
    {
        [TestMethod]
        public void MsgMessage_From_DeepCopiesAttachments()
        {
            using var sourceStream = new MemoryStream();
            var source = MsgMapiMessage.Create(sourceStream);
            source.Subject = "Source";

            var attachment = new MapiAttachment();
            attachment.AttachLongFilename = "test.txt";
            attachment.AttachDataBinary = new byte[] { 10, 20, 30 };
            source.Attachments.Add(attachment);
            source.Save();
            sourceStream.Position = 0;
            source = MsgMapiMessage.Load(sourceStream);

            using var targetStream = new MemoryStream();
            var target = MsgMapiMessage.Create(targetStream);
            target.From(source);
            target.Save();
            targetStream.Position = 0;
            target = MsgMapiMessage.Load(targetStream);

            Assert.AreEqual(1, target.Attachments.Count);
            Assert.AreEqual("test.txt", target.Attachments[0].AttachLongFilename);
            CollectionAssert.AreEqual(new byte[] { 10, 20, 30 }, target.Attachments[0].AttachDataBinary);
        }

        [TestMethod]
        public void MsgMessage_From_DeepCopiesMultipleAttachments()
        {
            using var sourceStream = new MemoryStream();
            var source = MsgMapiMessage.Create(sourceStream);
            source.Subject = "Source";

            var att1 = new MapiAttachment();
            att1.AttachLongFilename = "file1.txt";
            att1.AttachDataBinary = new byte[] { 1 };
            source.Attachments.Add(att1);

            var att2 = new MapiAttachment();
            att2.AttachLongFilename = "file2.txt";
            att2.AttachDataBinary = new byte[] { 2 };
            source.Attachments.Add(att2);

            source.Save();
            sourceStream.Position = 0;
            source = MsgMapiMessage.Load(sourceStream);

            using var targetStream = new MemoryStream();
            var target = MsgMapiMessage.Create(targetStream);
            target.From(source);
            target.Save();
            targetStream.Position = 0;
            target = MsgMapiMessage.Load(targetStream);

            Assert.AreEqual(2, target.Attachments.Count);
        }

        [TestMethod]
        public void MsgMessage_From_DeepCopiesRecipients()
        {
            using var sourceStream = new MemoryStream();
            var source = MsgMapiMessage.Create(sourceStream);
            source.Subject = "Source";

            var recipient = new MapiRecipient();
            recipient.DisplayName = "Test Recipient";
            recipient.EmailAddress = "test@example.com";
            source.Recipients.Add(recipient);
            source.Save();
            sourceStream.Position = 0;
            source = MsgMapiMessage.Load(sourceStream);

            using var targetStream = new MemoryStream();
            var target = MsgMapiMessage.Create(targetStream);
            target.From(source);
            target.Save();
            targetStream.Position = 0;
            target = MsgMapiMessage.Load(targetStream);

            Assert.AreEqual(1, target.Recipients.Count);
            Assert.AreEqual("Test Recipient", target.Recipients[0].DisplayName);
            Assert.AreEqual("test@example.com", target.Recipients[0].EmailAddress);
        }

        [TestMethod]
        public void MsgMessage_SaveReload_PreservesAttachments()
        {
            using var msgStream = new MemoryStream();
            var message = MsgMapiMessage.Create(msgStream);
            message.Subject = "Attachment Round Trip";

            var attachment = new MapiAttachment();
            attachment.AttachLongFilename = "roundtrip.txt";
            attachment.AttachDataBinary = new byte[] { 100, 110, 120 };
            message.Attachments.Add(attachment);

            message.Save();
            msgStream.Position = 0;

            var loaded = MsgMapiMessage.Load(msgStream);
            Assert.AreEqual(1, loaded.Attachments.Count);
            Assert.AreEqual("roundtrip.txt", loaded.Attachments[0].AttachLongFilename);
            CollectionAssert.AreEqual(new byte[] { 100, 110, 120 }, loaded.Attachments[0].AttachDataBinary);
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
        public void MapiAttachment_EmbeddedMessage_CanBeSetAndRetrieved()
        {
            var attachment = new MapiAttachment();
            var embedded = new MapiEmailMessage();
            embedded.Subject = "Embedded Subject";

            attachment.AttachMethod = 5;
            attachment.EmbeddedMessage = embedded;

            Assert.IsNotNull(attachment.EmbeddedMessage);
            Assert.AreEqual("Embedded Subject", attachment.EmbeddedMessage.Subject);
        }
    }
}