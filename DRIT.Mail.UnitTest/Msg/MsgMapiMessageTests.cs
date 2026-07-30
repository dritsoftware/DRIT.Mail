using System.Linq;

namespace DRIT.Mail.Msg.UnitTest
{
    using System.IO;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Msg.Office.Compound;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MsgMapiMessageTests
    {
        [TestMethod]
        public void CreateMsgMapiMessage_WithAttachments()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);

                var attachment1 = new MapiAttachment();
                attachment1.AttachLongFilename = "TestAttachLongFilename1.jpg";
                attachment1.AttachDataBinary = new byte[] { 1, 2, 3 };

                var attachment2 = new MapiAttachment();
                attachment2.AttachLongFilename = "TestAttachLongFilename2.jpg";
                attachment2.AttachDataBinary = new byte[] { 4, 5, 6 };

                message.Attachments.Add(attachment1);
                message.Attachments.Add(attachment2);
                
                
                message.Save();
                this.InternalAsserts(message.MsgFile);
                stream.Position = 0;

                var loadedMessage = MsgMapiMessage.Load(stream);
                Assert.AreEqual(2,loadedMessage.Attachments.Count);

                Assert.AreEqual("TestAttachLongFilename1.jpg", loadedMessage.Attachments[0].AttachLongFilename);
                CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, loadedMessage.Attachments[0].AttachDataBinary);
                Assert.AreEqual("TestAttachLongFilename2.jpg", loadedMessage.Attachments[1].AttachLongFilename);
                CollectionAssert.AreEqual(new byte[] { 4, 5, 6 }, loadedMessage.Attachments[1].AttachDataBinary);
            }
        }

        [TestMethod]
        public void CreateMsgMapiMessage_WithRecipients()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);

                var recipient1 = new MapiRecipient();
                recipient1.AddressType = "TestAddressType1";
                recipient1.DisplayName = "TestDisplayName1";

                var recipient2 = new MapiRecipient();
                recipient2.AddressType = "TestAddressType2";
                recipient2.DisplayName = "TestDisplayName2";

                message.Recipients.Add(recipient1);
                message.Recipients.Add(recipient2);


                message.Save();
                stream.Position = 0;

                var loadedMessage = MsgMapiMessage.Load(stream);
                Assert.AreEqual(2, loadedMessage.Recipients.Count);

                Assert.AreEqual("TestAddressType1", loadedMessage.Recipients[0].AddressType);
                Assert.AreEqual("TestDisplayName1", loadedMessage.Recipients[0].DisplayName);
                Assert.AreEqual("TestAddressType2", loadedMessage.Recipients[1].AddressType);
                Assert.AreEqual("TestDisplayName2", loadedMessage.Recipients[1].DisplayName);            
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="msgFileoundDocument"></param>
        /// <remarks>
        ///     Check if the Attachment entry has a property stream. Check if that property stream's Parent is set to the attachment storage entry.
        ///     
        /// </remarks>
        internal void InternalAsserts(MsgFile msgFile)
        {    
            //TODO Should
            //var attachmentEntry1 = msgFile.MsgAttachmentList.AttachmentDocumentEntries[0];
            //Assert.AreEqual(msgFile.Entry,attachmentEntry1.Storage.Parent);
            //var attachmentPropertyStreamDirectoryEntry1 = msgFile.MsgAttachmentList.AttachmentDocumentEntries[0].GetPropertyStreamDirectoryEntry();
            //Assert.AreEqual(attachmentEntry1.Storage.Name, attachmentPropertyStreamDirectoryEntry1.Parent.Name);

            //var childEntry = attachmentEntry1.Storage.Members.Values.First(x => x.Id == attachmentEntry1.Storage.ChildId);
            //Assert.AreEqual(0xFFFFFFFF, attachmentPropertyStreamDirectoryEntry1.LeftSiblingId);
            //Assert.AreEqual(0xFFFFFFFF, attachmentPropertyStreamDirectoryEntry1.RightSiblingId);
            //Assert.AreEqual(0xFFFFFFFF, attachmentPropertyStreamDirectoryEntry1.ChildId);
        }
    }
}
