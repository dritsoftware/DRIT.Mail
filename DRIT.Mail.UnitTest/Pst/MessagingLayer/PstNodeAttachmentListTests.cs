using System.IO;
using System.Linq;
using DRIT.Mail.Mapi;
using DRIT.Mail.Mapi.API;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.MessagingLayer
{
    [TestClass]
    public class PstNodeAttachmentListTests
    {
        [TestMethod]
        public void Add_8_Bytes()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);

                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");
                var draftsFolder = topFolder.AddSubFolder(Class.Mail, "Drafts");
                var emailMessage = draftsFolder.AddEmailMessage();

                var pstMapiEmailMessage = emailMessage.PstMapiEmailMessage;
                var attachmentList = pstMapiEmailMessage.Attachments as PstNodeAttachmentListTests;

                var attachment = new MapiAttachment();
                attachment.AttachDataBinary = new byte[]{1,2,3,4,5,6,7,8};
                attachment.AttachFilename = "Attachment1";

                pstMapiEmailMessage.Attachments.Add(attachment);

                pstMapiEmailMessage.Write();
                var attachmentTableSubNode =
                    pstMapiEmailMessage.PropertyContextMapiPropertyReaderWriter.Node.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_ATTACHMENT_TABLE);
                var attachmentPropertyContextSubNode =
                    pstMapiEmailMessage.PropertyContextMapiPropertyReaderWriter.Node.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_ATTACHMENT);
                Assert.AreNotEqual(0, pstMapiEmailMessage.PropertyContextMapiPropertyReaderWriter.Node.NbtEntry.SubNodeBlockIdValue);
                //NID_TYPE_ATTACHMENT_TABLE Subnode created
                Assert.IsNotNull(attachmentTableSubNode);
                Assert.AreNotEqual(0, attachmentTableSubNode.BlockIdValue);
                //NID_TYPE_ATTACHMENT Property Context Subnode created
                Assert.IsNotNull(attachmentPropertyContextSubNode);
                Assert.AreNotEqual(0, attachmentPropertyContextSubNode.BlockIdValue);
            }
        }

        /// <summary>
        ///     Adds an attachment that is 4000 bytes, so the binary contents are written to a LTP subnode.
        /// </summary>
        [TestMethod]
        public void Add_4000_Bytes_LTP_Subnode()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);

                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");
                var draftsFolder = topFolder.AddSubFolder(Class.Mail, "Drafts");
                var emailMessage = draftsFolder.AddEmailMessage();

                var pstMapiEmailMessage = emailMessage.PstMapiEmailMessage;
                var attachmentList = pstMapiEmailMessage.Attachments as PstNodeAttachmentListTests;

                var attachment = new MapiAttachment();
                attachment.AttachDataBinary = this.GetBytesOfInt32s(1000);
                attachment.AttachFilename = "Attachment1";

                pstMapiEmailMessage.Attachments.Add(attachment);

                pstMapiEmailMessage.Write();
                var attachmentTableSubNode =
                    pstMapiEmailMessage.PropertyContextMapiPropertyReaderWriter.Node.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_ATTACHMENT_TABLE);
                var attachmentPropertyContextSubNode =
                    pstMapiEmailMessage.PropertyContextMapiPropertyReaderWriter.Node.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_ATTACHMENT);

                Assert.AreNotEqual(0, pstMapiEmailMessage.PropertyContextMapiPropertyReaderWriter.Node.NbtEntry.SubNodeBlockIdValue);
                //NID_TYPE_ATTACHMENT_TABLE Subnode created
                Assert.IsNotNull(attachmentTableSubNode);
                Assert.AreNotEqual(0, attachmentTableSubNode.BlockIdValue);
                //NID_TYPE_ATTACHMENT Property Context Subnode created
                Assert.IsNotNull(attachmentPropertyContextSubNode);
                Assert.AreEqual(0x8025U, attachmentPropertyContextSubNode.SlEntry.Nid.Value);
                Assert.AreEqual(0x46, attachmentPropertyContextSubNode.SlEntry.SubNodeBlockIdValue);
                Assert.AreEqual(0x48, attachmentPropertyContextSubNode.BlockIdValue);

                var attachmentBinaryLtpSubNode =
                    attachmentPropertyContextSubNode.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_LTP);
                Assert.IsNotNull(attachmentBinaryLtpSubNode);
                Assert.AreEqual(0x803FU, attachmentBinaryLtpSubNode.SlEntry.Nid.Value);
                Assert.AreEqual(0, attachmentBinaryLtpSubNode.SlEntry.SubNodeBlockIdValue);
                Assert.AreEqual(0x40, attachmentBinaryLtpSubNode.BlockIdValue);
            }
        }

        [TestMethod]
        public void Write_Read_4000_Bytes_LTP_Subnode()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);

                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");
                var draftsFolder = topFolder.AddSubFolder(Class.Mail, "Drafts");
                var emailMessage = draftsFolder.AddEmailMessage();

                var pstMapiEmailMessage = emailMessage.PstMapiEmailMessage;
                pstMapiEmailMessage.ConversationTopic = "Attachment4000";
                var attachmentList = pstMapiEmailMessage.Attachments as PstNodeAttachmentListTests;

                var attachment = new MapiAttachment();
                attachment.AttachDataBinary = this.GetBytesOfInt32s(1000);
                attachment.AttachFilename = "Attachment1";

                pstMapiEmailMessage.Attachments.Add(attachment);

                pstMapiEmailMessage.Write();

                file.Write();

                var fileB = new PstFile(fileStream);
                var pstMapiEmailMessageB = fileB.Folders.GetFolderByDisplayName("Drafts").GetMapiEmailMessages().First();
                Assert.IsNotNull(pstMapiEmailMessageB);

                
                var attachmentTableSubNode =
                    pstMapiEmailMessageB.PropertyContextMapiPropertyReaderWriter.Node.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_ATTACHMENT_TABLE);
                var attachmentPropertyContextSubNode =
                    pstMapiEmailMessageB.PropertyContextMapiPropertyReaderWriter.Node.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_ATTACHMENT);
                //NID_TYPE_ATTACHMENT_TABLE Subnode created
                Assert.IsNotNull(attachmentTableSubNode);
                Assert.AreNotEqual(0, attachmentTableSubNode.BlockIdValue);
                //NID_TYPE_ATTACHMENT Property Context Subnode created
                Assert.IsNotNull(attachmentPropertyContextSubNode);
                Assert.AreEqual(0x8025U, attachmentPropertyContextSubNode.SlEntry.Nid.Value);
                Assert.AreEqual(0x46, attachmentPropertyContextSubNode.SlEntry.SubNodeBlockIdValue);
                Assert.AreEqual(0x48, attachmentPropertyContextSubNode.BlockIdValue);

                var attachmentBinaryLtpSubNode =
                    attachmentPropertyContextSubNode.SubNodes.Values.FirstOrDefault(
                        x => x.SlEntry.Nid.NidType == NidType.NID_TYPE_LTP);
                Assert.IsNotNull(attachmentBinaryLtpSubNode);
                Assert.AreEqual(0x803FU, attachmentBinaryLtpSubNode.SlEntry.Nid.Value);
                Assert.AreEqual(0, attachmentBinaryLtpSubNode.SlEntry.SubNodeBlockIdValue);
                Assert.AreEqual(0x40, attachmentBinaryLtpSubNode.BlockIdValue);
            }


        }

        private byte[] GetBytesOfInt32s(int numberOfInt32s)
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                for (int i = 0; i < numberOfInt32s; i++)
                {

                    writer.Write(i);
                }

                return stream.ToArray();
            }
        }

        [TestMethod]
        public void Add_MultipleAttachments_CountIsCorrect()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);

                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");
                var draftsFolder = topFolder.AddSubFolder(Class.Mail, "Drafts");
                var emailMessage = draftsFolder.AddEmailMessage();

                var pstMapiEmailMessage = emailMessage.PstMapiEmailMessage;

                var attachment1 = new MapiAttachment();
                attachment1.AttachDataBinary = new byte[] { 1, 2, 3, 4 };
                attachment1.AttachFilename = "File1.txt";

                var attachment2 = new MapiAttachment();
                attachment2.AttachDataBinary = new byte[] { 5, 6, 7, 8 };
                attachment2.AttachFilename = "File2.txt";

                pstMapiEmailMessage.Attachments.Add(attachment1);
                pstMapiEmailMessage.Attachments.Add(attachment2);

                Assert.AreEqual(2, pstMapiEmailMessage.Attachments.Count);
            }
        }

        [TestMethod]
        public void RemoveAt_RemovesAttachmentFromList()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);

                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");
                var draftsFolder = topFolder.AddSubFolder(Class.Mail, "Drafts");
                var emailMessage = draftsFolder.AddEmailMessage();

                var pstMapiEmailMessage = emailMessage.PstMapiEmailMessage;

                var attachment = new MapiAttachment();
                attachment.AttachDataBinary = new byte[] { 1, 2, 3, 4 };
                attachment.AttachFilename = "FileToRemove.txt";

                pstMapiEmailMessage.Attachments.Add(attachment);

                Assert.AreEqual(1, pstMapiEmailMessage.Attachments.Count);

                pstMapiEmailMessage.Attachments.RemoveAt(0);

                Assert.AreEqual(0, pstMapiEmailMessage.Attachments.Count);
            }
        }

        [TestMethod]
        public void Add_Attachment_FilenameIsPreserved()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);

                var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");
                var draftsFolder = topFolder.AddSubFolder(Class.Mail, "Drafts");
                var emailMessage = draftsFolder.AddEmailMessage();

                var pstMapiEmailMessage = emailMessage.PstMapiEmailMessage;

                var attachment = new MapiAttachment();
                attachment.AttachDataBinary = new byte[] { 1, 2, 3, 4 };
                attachment.AttachFilename = "TestFilename.txt";

                pstMapiEmailMessage.Attachments.Add(attachment);

                Assert.AreEqual("TestFilename.txt", pstMapiEmailMessage.Attachments[0].AttachFilename);
            }
        }
    }
}
