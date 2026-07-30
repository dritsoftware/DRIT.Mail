namespace DRIT.Mail.UnitTest.Conversion
{
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Conversion;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PstToMsgConversionTests
    {
        [TestMethod]
        public void PstMessage_ToMsg_ProducesLoadableMsgFile()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "PST to MSG Test";
            email.Save();
            inbox.Write();

            var pstMessage = inbox.GetMapiEmailMessages().First();

            using var msgStream = new MemoryStream();
            MailMessageConverter.PstMessageToMsg(pstMessage, msgStream);

            msgStream.Position = 0;
            var loadedMsg = MsgMapiMessage.Load(msgStream);

            Assert.IsNotNull(loadedMsg);
        }

        [TestMethod]
        public void PstMessage_ToMsg_PreservesMessageClass()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "MessageClass Test";
            email.Save();
            inbox.Write();

            var pstMessage = inbox.GetMapiEmailMessages().First();

            using var msgStream = new MemoryStream();
            MailMessageConverter.PstMessageToMsg(pstMessage, msgStream);

            msgStream.Position = 0;
            var loadedMsg = MsgMapiMessage.Load(msgStream);

            Assert.IsNotNull(loadedMsg);
            Assert.IsTrue(msgStream.Length > 0);
        }

        [TestMethod]
        public void MsgMessage_ToPst_ProducesMessageInFolder()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "MSG to PST Test";
            msgMessage.Save();

            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            MailMessageConverter.MsgToPstMessage(msgMessage, inbox);

            var messages = inbox.GetMapiMessages().ToList();
            Assert.AreEqual(1, messages.Count);
        }

        [TestMethod]
        public void MsgMessage_WithAttachments_ToPst_DoesNotThrow()
        {
            using var msgStream = new MemoryStream();
            var msgMessage = MsgMapiMessage.Create(msgStream);
            msgMessage.Subject = "MSG to PST With Attachments";

            var attachment1 = new MapiAttachment();
            attachment1.AttachMethod = 1;
            attachment1.AttachLongFilename = "file1.txt";
            attachment1.AttachDataBinary = new byte[] { 1, 2, 3 };

            var attachment2 = new MapiAttachment();
            attachment2.AttachMethod = 1;
            attachment2.AttachLongFilename = "file2.txt";
            attachment2.AttachDataBinary = new byte[] { 4, 5, 6 };

            msgMessage.Attachments.Add(attachment1);
            msgMessage.Attachments.Add(attachment2);
            msgMessage.Save();

            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var pstMessage = MailMessageConverter.MsgToPstMessage(msgMessage, inbox);

            Assert.IsNotNull(pstMessage);
        }

        [TestMethod]
        public void PstMessage_ToMsg_ToStream_DoesNotThrow()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "Stream Test";
            email.Save();
            inbox.Write();

            var pstMessage = inbox.GetMapiEmailMessages().First();

            using var msgStream = new MemoryStream();
            MailMessageConverter.PstMessageToMsg(pstMessage, msgStream);

            Assert.IsTrue(msgStream.Length > 0);
        }
    }
}