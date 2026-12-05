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
    ///     A message can have more subnodes (attachments, recipients) than fit into one subnode block: the blocks are
    ///     chained under an SI block, on write, on reading and when an existing message is changed.
    /// </summary>
    [TestClass]
    public class PstManySubnodesTests
    {
        private static MapiAttachment Attachment(int index)
        {
            var data = new byte[50 + index % 17];
            new Random(index).NextBytes(data);
            return new MapiAttachment
            {
                AttachLongFilename = "file" + index + ".bin",
                AttachFilename = "f.bin",
                AttachDataBinary = data,
                AttachMethod = 1
            };
        }

        private static byte[] CreateFile(NdbVersion version, int attachments)
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, version));
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                var message = new MapiMessage { Subject = "many attachments", Body = "body", MessageClass = "IPM.Note" };
                message.Recipients.Add(new MapiRecipient { DisplayName = "R", EmailAddress = "r@example.com", AddressType = "SMTP", RecipientType = 1 });
                for (int i = 0; i < attachments; i++)
                {
                    message.Attachments.Add(Attachment(i));
                }

                inbox.AddMapiMessage(message);
                file.Write();
                return stream.ToArray();
            }
        }

        private static string[] AttachmentNames(byte[] bytes, out int issues)
        {
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var folder = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                var message = folder.GetMapiMessages().Single();
                var names = message.Attachments.Select(a => a.AttachLongFilename + "/" + a.AttachDataBinary.Length).ToArray();
                issues = file.Validate().Issues.Count;
                return names;
            }
        }

        private static string[] Expected(int count)
        {
            return Enumerable.Range(0, count).Select(i => "file" + i + ".bin/" + Attachment(i).AttachDataBinary.Length).ToArray();
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, 340)]
        [DataRow(NdbVersion.Unicode, 341)]
        [DataRow(NdbVersion.Unicode, 1000)]
        [DataRow(NdbVersion.Unicode, 3000)]
        [DataRow(NdbVersion.Ansi, 681)]
        [DataRow(NdbVersion.Ansi, 682)]
        [DataRow(NdbVersion.Ansi, 1500)]
        [DataRow(NdbVersion.Unicode4k, 1000)]
        [DataRow(NdbVersion.Unicode4k, 2800)]
        public void Message_WithMoreSubnodesThanOneBlockHolds_IsWrittenAndReadBackComplete(NdbVersion version, int attachments)
        {
            var bytes = CreateFile(version, attachments);

            int issues;
            var names = AttachmentNames(bytes, out issues);

            CollectionAssert.AreEquivalent(Expected(attachments), names);
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Message_WithSubnodesUnderAnSIBlock_CanGetMoreAttachmentsInPlace()
        {
            var original = CreateFile(NdbVersion.Unicode, 800);
            byte[] changed;
            using (var stream = new MemoryStream())
            {
                stream.Write(original, 0, original.Length);
                stream.Position = 0;
                var file = new PstFile(stream);
                var message = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").GetMapiMessages().Single();
                for (int i = 800; i < 1200; i++)
                {
                    message.Attachments.Add(Attachment(i));
                }

                message.Write();
                file.Write();
                changed = stream.ToArray();
            }

            int issues;
            var names = AttachmentNames(changed, out issues);

            CollectionAssert.AreEquivalent(Expected(1200), names);
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Message_WithSubnodesUnderAnSIBlock_CanBeWrittenAgainWithoutChange()
        {
            var original = CreateFile(NdbVersion.Unicode, 800);
            byte[] rewritten;
            using (var stream = new MemoryStream())
            {
                stream.Write(original, 0, original.Length);
                stream.Position = 0;
                var file = new PstFile(stream);
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").GetMapiMessages().Single().Write();
                file.Write();
                rewritten = stream.ToArray();
            }

            int issues;
            var names = AttachmentNames(rewritten, out issues);

            CollectionAssert.AreEquivalent(Expected(800), names);
            Assert.AreEqual(0, issues);
        }
    }
}
