using System.IO;
using System.Linq;
using DRIT.Mail.Mapi;
using DRIT.Mail.Mapi.API;
using DRIT.Mail.Pst.API;
using DRIT.Mail.Pst.MessagingLayer;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.PhysicalLayout;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.API
{
    [TestClass]
    public class PstAttachmentListTests
    {
        private PstMapiEmailMessage CreateEmailMessage(out MemoryStream fileStream)
        {
            fileStream = new MemoryStream();
            var file = new PstFile(fileStream);
            var topFolder = file.Folders.GetFolderByDisplayName("Top of Personal Folders");
            var draftsFolder = topFolder.AddSubFolder(Class.Mail, "Drafts");
            var emailMessage = draftsFolder.AddEmailMessage();
            return emailMessage.PstMapiEmailMessage;
        }

        [TestMethod]
        public void Create_AddsAttachmentToList()
        {
            var pstMapiEmailMessage = CreateEmailMessage(out var fileStream);
            using (fileStream)
            {
                var list = new PstAttachmentList(pstMapiEmailMessage);

                var attachment = list.Create();

                Assert.IsNotNull(attachment);
                Assert.AreEqual(1, pstMapiEmailMessage.Attachments.Count);
            }
        }

        [TestMethod]
        public void AddFromFile_AddsAttachmentWithData()
        {
            var pstMapiEmailMessage = CreateEmailMessage(out var fileStream);
            using (fileStream)
            {
                var tempFile = Path.GetTempFileName();
                try
                {
                    File.WriteAllBytes(tempFile, new byte[] { 1, 2, 3, 4, 5 });
                    var list = new PstAttachmentList(pstMapiEmailMessage);

                    list.AddFromFile(tempFile);
                    pstMapiEmailMessage.Write();

                    Assert.AreEqual(1, pstMapiEmailMessage.Attachments.Count);
                    var added = pstMapiEmailMessage.Attachments[0];
                    Assert.AreEqual(Path.GetFileName(tempFile), added.AttachLongFilename);
                }
                finally
                {
                    if (File.Exists(tempFile)) File.Delete(tempFile);
                }
            }
        }

        [TestMethod]
        public void GetByLongFileName_ReturnsMatchingAttachment()
        {
            var pstMapiEmailMessage = CreateEmailMessage(out var fileStream);
            using (fileStream)
            {
                var list = new PstAttachmentList(pstMapiEmailMessage);

                var mapiAttachment = new MapiAttachment();
                mapiAttachment.AttachLongFilename = "test.txt";
                mapiAttachment.AttachFilename = "test.txt";
                pstMapiEmailMessage.Attachments.Add(mapiAttachment);
                pstMapiEmailMessage.Write();

                var result = list.GetByLongFileName("test.txt");

                Assert.IsNotNull(result);
                Assert.AreEqual("test.txt", result.LongFilename);
            }
        }

        [TestMethod]
        public void GetByLongFileName_NotFound_ReturnsNull()
        {
            var pstMapiEmailMessage = CreateEmailMessage(out var fileStream);
            using (fileStream)
            {
                var list = new PstAttachmentList(pstMapiEmailMessage);

                var result = list.GetByLongFileName("nonexistent.txt");

                Assert.IsNull(result);
            }
        }

        [TestMethod]
        public void GetByNumber_ReturnsMatchingAttachment()
        {
            var pstMapiEmailMessage = CreateEmailMessage(out var fileStream);
            using (fileStream)
            {
                var list = new PstAttachmentList(pstMapiEmailMessage);

                var mapiAttachment = new MapiAttachment();
                mapiAttachment.AttachNumber = 5;
                pstMapiEmailMessage.Attachments.Add(mapiAttachment);
                pstMapiEmailMessage.Write();

                var result = list.GetByNumber(5);

                Assert.IsNotNull(result);
                Assert.AreEqual(5, result.Number);
            }
        }

        [TestMethod]
        public void GetByNumber_NotFound_ReturnsNull()
        {
            var pstMapiEmailMessage = CreateEmailMessage(out var fileStream);
            using (fileStream)
            {
                var list = new PstAttachmentList(pstMapiEmailMessage);

                var result = list.GetByNumber(99);

                Assert.IsNull(result);
            }
        }

        [TestMethod]
        public void Constructor_NullArgument_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<System.ArgumentNullException>(() => new PstAttachmentList(null));
        }
    }
}