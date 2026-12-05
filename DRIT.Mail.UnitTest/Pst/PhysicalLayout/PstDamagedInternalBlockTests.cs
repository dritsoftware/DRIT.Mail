namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A file with a damaged internal block (here the subnode block of one message) still opens: the other messages
    ///     are read, the damage is recorded, and the file is not changed because blocks that only the damaged block refers to
    ///     would look unused.
    /// </summary>
    [TestClass]
    public class PstDamagedInternalBlockTests
    {
        private static byte[] CreateWithOneMessageHavingAttachments(out long subNodeBlockId)
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream))
            {
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                var withAttachments = new MapiMessage { Subject = "with attachments", Body = "b", MessageClass = "IPM.Note" };
                for (int i = 0; i < 3; i++)
                {
                    withAttachments.Attachments.Add(new MapiAttachment { AttachLongFilename = "a" + i, AttachDataBinary = new byte[500 + i], AttachMethod = 1 });
                }

                inbox.AddMapiMessage(withAttachments);
                inbox.AddMapiMessage(new MapiMessage { Subject = "plain", Body = "plain body", MessageClass = "IPM.Note" });
                file.Write();
            }

            var bytes = stream.ToArray();
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var nodes = file.NodeDatabase.Nodes.Values
                    .Where(n => n.Nid.NidType == NidType.NID_TYPE_NORMAL_MESSAGE && n.SubNodeBlockIdValue != 0)
                    .ToArray();
                Assert.AreEqual(1, nodes.Length, "only the message with attachments has subnodes");
                subNodeBlockId = nodes[0].SubNodeBlockIdValue;
            }

            return bytes;
        }

        /// <summary>Makes the subnode block claim 65535 entries, which it cannot hold.</summary>
        private static void DamageSubNodeBlock(byte[] bytes, long blockId)
        {
            long position;
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                position = file.NodeDatabase.Blocks[blockId].GetBlockStartPosition();
            }

            Assert.AreEqual(2, bytes[position], "a subnode block");
            bytes[position + 2] = 0xFF;
            bytes[position + 3] = 0xFF;
        }

        [TestMethod]
        public void Open_WithADamagedSubNodeBlock_ReadsTheOtherMessages()
        {
            long blockId;
            var bytes = CreateWithOneMessageHavingAttachments(out blockId);
            DamageSubNodeBlock(bytes, blockId);

            using (var file = PstFile.OpenRead(WriteTemp(bytes)))
            {
                var inbox = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                Assert.IsTrue(inbox.GetMapiMessages().Any(m => m.Subject == "plain" && m.Body == "plain body"));
            }
        }

        [TestMethod]
        public void Validate_WithADamagedSubNodeBlock_NamesTheBlock()
        {
            long blockId;
            var bytes = CreateWithOneMessageHavingAttachments(out blockId);
            DamageSubNodeBlock(bytes, blockId);

            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var errors = file.Validate().Issues.Where(i => i.Severity == ValidationSeverity.Error).Select(i => i.Message).ToArray();
                Assert.IsTrue(
                    errors.Any(e => e.Contains(string.Format("0x{0:X}", blockId))),
                    "the damaged block is named: " + string.Join(" | ", errors.Take(5)));
            }
        }

        [TestMethod]
        public void Write_WithADamagedSubNodeBlock_IsRefused()
        {
            long blockId;
            var bytes = CreateWithOneMessageHavingAttachments(out blockId);
            DamageSubNodeBlock(bytes, blockId);

            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox")
                    .AddMapiMessage(new MapiMessage { Subject = "new", MessageClass = "IPM.Note" });
                try
                {
                    file.Write();
                }
                catch (InvalidOperationException exception)
                {
                    StringAssert.Contains(exception.Message, "damaged");
                    return;
                }

                Assert.Fail("a file with a damaged internal block must not be changed");
            }
        }

        [TestMethod]
        public void Open_WithoutDamage_RecordsNoUnreadableBlock()
        {
            long blockId;
            var bytes = CreateWithOneMessageHavingAttachments(out blockId);

            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                Assert.AreEqual(0, file.NodeDatabase.UnreadableInternalBlocks.Count());
                Assert.IsTrue(file.NodeDatabase.SubNodeBlocks.SlBlocks.ContainsKey(blockId), "the subnode block is parsed when asked for");
            }
        }

        private static string WriteTemp(byte[] bytes)
        {
            string path = Path.Combine(Path.GetTempPath(), "damaged-" + Guid.NewGuid().ToString("N") + ".pst");
            File.WriteAllBytes(path, bytes);
            return path;
        }
    }
}
