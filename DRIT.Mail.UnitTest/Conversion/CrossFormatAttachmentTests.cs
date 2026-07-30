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
    public class CrossFormatAttachmentTests
    {
        [TestMethod]
        public void PstMessage_ToMsg_PreservesAttachments()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "PST With Attachment";
            email.Save();

            var pstMessage = inbox.GetMapiEmailMessages().First();
            var attachment = new MapiAttachment();
            attachment.AttachMethod = 1;
            attachment.AttachLongFilename = "pst_attach.txt";
            attachment.AttachDataBinary = new byte[] { 50, 60, 70 };
            pstMessage.Attachments.Add(attachment);
            pstMessage.Write();

            using var msgStream = new MemoryStream();
            MailMessageConverter.PstMessageToMsg(pstMessage, msgStream);

            msgStream.Position = 0;
            var loadedMsg = MsgMapiMessage.Load(msgStream);

            Assert.IsTrue(loadedMsg.Attachments.Count >= 1);
            var found = loadedMsg.Attachments.FirstOrDefault(a => a.AttachLongFilename == "pst_attach.txt");
            Assert.IsNotNull(found, "Attachment 'pst_attach.txt' not found in converted MSG");
            CollectionAssert.AreEqual(new byte[] { 50, 60, 70 }, found.AttachDataBinary);
        }

        [TestMethod]
        public void PstMessage_ToMsg_PreservesMultipleAttachments()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "PST Multi Attach";
            email.Save();

            var pstMessage = inbox.GetMapiEmailMessages().First();

            var att1 = new MapiAttachment();
            att1.AttachMethod = 1;
            att1.AttachLongFilename = "first.txt";
            att1.AttachDataBinary = new byte[] { 1 };
            pstMessage.Attachments.Add(att1);

            var att2 = new MapiAttachment();
            att2.AttachMethod = 1;
            att2.AttachLongFilename = "second.txt";
            att2.AttachDataBinary = new byte[] { 2 };
            pstMessage.Attachments.Add(att2);

            pstMessage.Write();

            using var msgStream = new MemoryStream();
            MailMessageConverter.PstMessageToMsg(pstMessage, msgStream);

            msgStream.Position = 0;
            var loadedMsg = MsgMapiMessage.Load(msgStream);

            Assert.IsTrue(loadedMsg.Attachments.Count >= 2);
        }

        [TestMethod]
        public void PstMessage_ToMsg_AttachmentDataIsPreserved()
        {
            using var pstStream = new MemoryStream();
            var pstFile = new PstFile(pstStream);

            var topFolder = pstFile.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var inbox = topFolder.AddSubFolder(Class.Mail, "Inbox");

            var email = inbox.AddEmailMessage();
            email.Subject = "Data Test";
            email.Save();

            var pstMessage = inbox.GetMapiEmailMessages().First();
            var data = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF, 0x01, 0x02, 0x03 };
            var attachment = new MapiAttachment();
            attachment.AttachMethod = 1;
            attachment.AttachLongFilename = "binary.dat";
            attachment.AttachDataBinary = data;
            pstMessage.Attachments.Add(attachment);
            pstMessage.Write();

            using var msgStream = new MemoryStream();
            MailMessageConverter.PstMessageToMsg(pstMessage, msgStream);

            msgStream.Position = 0;
            var loadedMsg = MsgMapiMessage.Load(msgStream);

            var found = loadedMsg.Attachments.FirstOrDefault(a => a.AttachLongFilename == "binary.dat");
            Assert.IsNotNull(found);
            CollectionAssert.AreEqual(data, found.AttachDataBinary);
        }
    }
}