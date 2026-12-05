namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Cloning with the exact options copies every node and subnode with its data, so recipients, attachments and
    ///     large items are not lost, and with the block ids, positions and pages gives the same blocks and B-trees.
    /// </summary>
    [TestClass]
    public class PstExactCloneTests
    {
        private string _directory;

        [TestInitialize]
        public void CreateDirectory()
        {
            this._directory = Path.Combine(Path.GetTempPath(), "pst-exact-clone-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this._directory);
        }

        [TestCleanup]
        public void DeleteDirectory()
        {
            try
            {
                Directory.Delete(this._directory, true);
            }
            catch (IOException)
            {
            }
        }

        private static MapiAttachment Attachment(int index, int size)
        {
            var data = new byte[size];
            new Random(index).NextBytes(data);
            return new MapiAttachment { AttachLongFilename = "a" + index + ".bin", AttachFilename = "a.bin", AttachDataBinary = data, AttachMethod = 1 };
        }

        private string CreateSource(NdbVersion version, int messages, int attachmentsPerMessage, int attachmentSize)
        {
            string path = Path.Combine(this._directory, "source-" + version + "-" + messages + "-" + attachmentsPerMessage + "-" + attachmentSize + ".pst");
            using (var file = new PstFile(path, new PstCreateArguments(ClientSignatureType.Pst, version)))
            {
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                for (int i = 0; i < messages; i++)
                {
                    var message = new MapiMessage { Subject = "message " + i, Body = "body of message " + i, MessageClass = "IPM.Note" };
                    message.Recipients.Add(new MapiRecipient { DisplayName = "R" + i, EmailAddress = "r" + i + "@example.com", AddressType = "SMTP", RecipientType = 1 });
                    for (int a = 0; a < attachmentsPerMessage; a++)
                    {
                        message.Attachments.Add(Attachment(i * 10000 + a, attachmentSize));
                    }

                    inbox.AddMapiMessage(message);
                }

                file.Write();
            }

            return path;
        }

        private static List<string> Fingerprint(string path, out int issues)
        {
            var result = new List<string>();
            using (var file = PstFile.OpenRead(path))
            {
                foreach (var folder in file.Folders.GetAllFoldersFlatDepthFirst())
                {
                    foreach (var message in folder.GetMapiMessages())
                    {
                        var attachments = message.Attachments.Select(a =>
                        {
                            using (var sha = SHA1.Create())
                            {
                                var data = a.AttachDataBinary;
                                return a.AttachLongFilename + "/" + data.Length + "/" + BitConverter.ToString(sha.ComputeHash(data), 0, 4);
                            }
                        }).OrderBy(x => x, StringComparer.Ordinal).ToArray();
                        result.Add(
                            folder.DisplayName + "|" + message.Subject + "|" + message.Body + "|" +
                            string.Join(",", message.Recipients.Select(r => r.EmailAddress)) + "|" + string.Join(",", attachments));
                    }
                }

                issues = file.Validate().Issues.Count;
            }

            result.Sort(StringComparer.Ordinal);
            return result;
        }

        /// <summary>
        ///     Lists every block (id, position, data size, reference count) and every node entry of a file.
        /// </summary>
        private static List<string> Layout(string path, bool nodesOnly = false)
        {
            var result = new List<string>();
            using (var file = PstFile.OpenRead(path))
            {
                foreach (var node in file.NodeDatabase.Nodes.Values.OrderBy(n => n.NidValue))
                {
                    result.Add("node " + node.NidValue + " data " + node.BlockIdValue + " sub " + node.SubNodeBlockIdValue + " parent " + node.ParentNid.Value);
                }

                if (!nodesOnly)
                {
                    foreach (var block in file.NodeDatabase.Blocks.Values.OrderBy(b => b.BlockReference.BlockIdValue))
                    {
                        result.Add(
                            "block " + block.BlockReference.BlockIdValue + " at " + block.GetBlockStartPosition() + " size " +
                            block.UnalignedBlockSize + " refs " + block.ReferenceCount);
                    }
                }
            }

            return result;
        }

        private string Clone(string source, PstCloneOptions options)
        {
            string destination = Path.Combine(this._directory, "clone-" + Guid.NewGuid().ToString("N") + ".pst");
            using (var clone = PstFile.CloneFrom(destination, source, options))
            {
                clone.Write();
            }

            return destination;
        }

        private static PstCloneOptions Options(bool ids, bool pages)
        {
            return new PstCloneOptions { CloneNodesWithExactBlockData = true, CloneBlockIdsAndPositions = ids, CloneBTPages = pages };
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, false, false)]
        [DataRow(NdbVersion.Unicode, true, false)]
        [DataRow(NdbVersion.Unicode, true, true)]
        [DataRow(NdbVersion.Ansi, false, false)]
        [DataRow(NdbVersion.Ansi, true, false)]
        [DataRow(NdbVersion.Ansi, true, true)]
        [DataRow(NdbVersion.Unicode4k, false, false)]
        [DataRow(NdbVersion.Unicode4k, true, false)]
        [DataRow(NdbVersion.Unicode4k, true, true)]
        public void Clone_KeepsRecipientsAttachmentsAndLargeItems(NdbVersion version, bool ids, bool pages)
        {
            // Attachments of 20,000 bytes need X blocks, two messages with 3 recipients and attachments need subnodes.
            string source = this.CreateSource(version, 12, 3, 20000);
            int sourceIssues;
            var expected = Fingerprint(source, out sourceIssues);

            string clone = this.Clone(source, Options(ids, pages));

            int issues;
            var actual = Fingerprint(clone, out issues);
            CollectionAssert.AreEqual(expected, actual);
            Assert.AreEqual(0, issues);
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, false)]
        [DataRow(NdbVersion.Unicode, true)]
        [DataRow(NdbVersion.Ansi, true)]
        public void Clone_OfAMessageWithManyAttachments_KeepsAllOfThem(NdbVersion version, bool ids)
        {
            // 1,000 attachments: the subnodes sit under an SI block.
            string source = this.CreateSource(version, 1, 1000, 60);
            int sourceIssues;
            var expected = Fingerprint(source, out sourceIssues);

            string clone = this.Clone(source, Options(ids, ids));

            int issues;
            var actual = Fingerprint(clone, out issues);
            CollectionAssert.AreEqual(expected, actual);
            Assert.AreEqual(0, issues);
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, false)]
        [DataRow(NdbVersion.Unicode, true)]
        [DataRow(NdbVersion.Ansi, true)]
        public void Clone_OfAnItemBiggerThanOneXBlockChain_KeepsIt(NdbVersion version, bool ids)
        {
            // About 9 MB: a Unicode item of that size needs an XX block.
            string source = this.CreateSource(version, 1, 1, 9 * 1024 * 1024);
            int sourceIssues;
            var expected = Fingerprint(source, out sourceIssues);

            string clone = this.Clone(source, Options(ids, ids));

            int issues;
            var actual = Fingerprint(clone, out issues);
            CollectionAssert.AreEqual(expected, actual);
            Assert.AreEqual(0, issues);
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        public void Clone_WithBlockIdsAndPositions_GivesTheSameNodesAndBlocks(NdbVersion version)
        {
            string source = this.CreateSource(version, 12, 3, 20000);

            string clone = this.Clone(source, Options(true, false));

            CollectionAssert.AreEqual(Layout(source), Layout(clone));
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        public void Clone_WithBlockIdsPositionsAndPages_GivesTheSameBTreePages(NdbVersion version)
        {
            string source = this.CreateSource(version, 12, 3, 20000);

            string clone = this.Clone(source, Options(true, true));

            CollectionAssert.AreEqual(Layout(source), Layout(clone));
            using (var sourceFile = PstFile.OpenRead(source))
            using (var cloneFile = PstFile.OpenRead(clone))
            {
                var sourcePages = sourceFile.NodeDatabase.BtPagesManager;
                var clonePages = cloneFile.NodeDatabase.BtPagesManager;
                Assert.AreEqual(sourcePages.RootNbtBlockReference.Position, clonePages.RootNbtBlockReference.Position);
                Assert.AreEqual(sourcePages.RootBbtBlockReference.Position, clonePages.RootBbtBlockReference.Position);
                CollectionAssert.AreEquivalent(sourcePages.PositionBtPageMap.Keys.ToList(), clonePages.PositionBtPageMap.Keys.ToList());
            }
        }


        [TestMethod]
        public void Clone_WithBlockIdsAndPositions_ToAnotherFormat_IsRefused()
        {
            var sourceStream = new MemoryStream();
            var destinationStream = new MemoryStream();
            using (var source = PstFile.CreateBlank(sourceStream, new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Ansi)))
            using (var destination = PstFile.CreateBlank(destinationStream, new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Unicode)))
            {
                Assert.ThrowsException<InvalidOperationException>(() => destination.From(source, Options(true, false)));
            }
        }

        [TestMethod]
        public void Clone_WithPagesOfASourceWithUnwrittenChanges_IsRefused()
        {
            string source = this.CreateSource(NdbVersion.Unicode, 3, 1, 100);
            string destination = Path.Combine(this._directory, "refused.pst");
            using (var file = new PstFile(source))
            {
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox")
                    .AddMapiMessage(new MapiMessage { Subject = "new", MessageClass = "IPM.Note" });

                Assert.ThrowsException<InvalidOperationException>(
                    () => PstFile.CloneFrom(destination, file, Options(true, true)));
            }
        }
    }
}
