namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The metadata Outlook and other readers rely on is written with every message: the root folder is its own
    ///     parent, the message flags, size and times exist, the attachments have their size, flags and position, and the
    ///     folder's contents table row shows the same values as the message.
    /// </summary>
    [TestClass]
    public class PstMessageMetadataTests
    {
        private static byte[] CreateFile(NdbVersion version, bool withAttachment)
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, version));
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                var message = new MapiMessage { Subject = "Quarterly report", Body = "Body text", MessageClass = "IPM.Note" };
                message.Recipients.Add(new MapiRecipient { DisplayName = "R", EmailAddress = "r@example.com", AddressType = "SMTP", RecipientType = 1 });
                if (withAttachment)
                {
                    message.Attachments.Add(new MapiAttachment { AttachLongFilename = "a.bin", AttachFilename = "a.bin", AttachDataBinary = new byte[1234], AttachMethod = 1 });
                }

                inbox.AddMapiMessage(message);
                file.Write();
                return stream.ToArray();
            }
        }

        private static CompositeFolder Inbox(PstFile file)
        {
            return file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        [DataRow(NdbVersion.Unicode4k)]
        public void RootFolder_IsItsOwnParent(NdbVersion version)
        {
            using (var file = new PstFile(new MemoryStream(CreateFile(version, false))))
            {
                var root = file.NodeDatabase.Nodes[0x122];

                Assert.AreEqual(0x122u, (uint)root.ParentNid.Value);
            }
        }

        [TestMethod]
        public void NewMessage_HasFlagsSizeAndTimes()
        {
            using (var file = new PstFile(new MemoryStream(CreateFile(NdbVersion.Unicode, false))))
            {
                var message = Inbox(file).GetMapiMessages().Single();

                Assert.IsNotNull(message.MessageFlags);
                Assert.AreEqual(0, message.MessageFlags.Value & (int)MessageFlagValues.mfHasAttach);
                Assert.IsTrue(message.MessageSize > 0);
                Assert.IsNotNull(message.CreationTime);
                Assert.IsNotNull(message.LastModificationTime);
            }
        }

        [TestMethod]
        public void NewMessageWithAttachment_HasTheAttachmentFlagAndTheAttachmentSizeFlagsAndPosition()
        {
            using (var file = new PstFile(new MemoryStream(CreateFile(NdbVersion.Unicode, true))))
            {
                var message = Inbox(file).GetMapiMessages().Single();
                var attachment = message.Attachments.Single();

                Assert.AreEqual((int)MessageFlagValues.mfHasAttach, message.MessageFlags.Value & (int)MessageFlagValues.mfHasAttach);
                Assert.IsTrue(message.MessageSize >= 1234);
                Assert.AreEqual(1234, attachment.AttachSize);
                Assert.AreEqual(0, attachment.AttachFlags);
                Assert.AreEqual(-1, attachment.RenderingPosition);
            }
        }

        [TestMethod]
        public void NewMessage_ExplicitFlagsAreKeptAndTheAttachmentFlagIsAdded()
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Unicode));
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                var message = new MapiMessage { Subject = "s", MessageClass = "IPM.Note", MessageFlags = (int)MessageFlagValues.mfRead };
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "a.bin", AttachDataBinary = new byte[3], AttachMethod = 1 });
                inbox.AddMapiMessage(message);
                file.Write();

                using (var reread = new PstFile(new MemoryStream(stream.ToArray())))
                {
                    int flags = Inbox(reread).GetMapiMessages().Single().MessageFlags.Value;

                    Assert.AreEqual((int)(MessageFlagValues.mfRead | MessageFlagValues.mfHasAttach), flags);
                }
            }
        }

        [TestMethod]
        public void ContentsTableRow_ShowsTheSubjectFlagsAndSizeOfTheMessage()
        {
            using (var file = new PstFile(new MemoryStream(CreateFile(NdbVersion.Unicode, true))))
            {
                var folder = Inbox(file);
                var message = folder.GetMapiMessages().Single();
                var row = folder.ContentsTable.GetMessages().Single();

                Assert.AreEqual("Quarterly report", row.Subject);
                Assert.AreEqual(message.MessageFlags, row.MessageFlags);
                Assert.AreEqual(message.MessageSize, row.MessageSize);
                Assert.AreEqual("IPM.Note", row.MessageClass);
            }
        }
    }
}
