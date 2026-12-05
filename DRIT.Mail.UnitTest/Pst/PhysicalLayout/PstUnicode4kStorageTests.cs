namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     What a Unicode 4K file has like the files of Outlook: no encoding unless asked for, and data blocks stored
    ///     compressed when that saves space.
    /// </summary>
    [TestClass]
    public class PstUnicode4kStorageTests
    {
        private const string Sentence = "The quarterly figures of the northern region are attached. ";

        private static byte[] TextAttachmentFile(NdbVersion version, PstEncryption? encryption, out int compressedBlocks)
        {
            using (var stream = new MemoryStream())
            {
                var arguments = new PstCreateArguments(ClientSignatureType.Pst, version) { Encryption = encryption };
                var file = new PstFile(stream, arguments);
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                var text = string.Concat(Enumerable.Repeat(Sentence, 4000));
                var message = new MapiMessage { Subject = "text", Body = "b", MessageClass = "IPM.Note" };
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "t.txt", AttachDataBinary = Encoding.ASCII.GetBytes(text), AttachMethod = 1 });
                inbox.AddMapiMessage(message);
                file.Write();
                compressedBlocks = file.NodeDatabase.Blocks.Values.Count(b => b.IsCompressed);
                return stream.ToArray();
            }
        }

        [TestMethod]
        public void NewFile_Unicode4k_IsNotEncodedUnlessAsked()
        {
            using (var file = new PstFile(new MemoryStream(), new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Unicode4k)))
            {
                Assert.AreEqual((byte)PstEncryption.None, file.Header.CryptMethod);
            }
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        public void NewFile_OfTheOtherFormats_UsesThePermutationAsOutlookDoes(NdbVersion version)
        {
            using (var file = new PstFile(new MemoryStream(), new PstCreateArguments(ClientSignatureType.Pst, version)))
            {
                Assert.AreEqual((byte)PstEncryption.Permutative, file.Header.CryptMethod);
            }
        }

        [TestMethod]
        public void Unicode4kFile_WithoutEncoding_StoresCompressibleDataCompressedAndReadsItBack()
        {
            int compressed;
            var bytes = TextAttachmentFile(NdbVersion.Unicode4k, null, out compressed);

            Assert.IsTrue(compressed > 0, "The text attachment is stored compressed.");
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var attachment = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox")
                    .GetMapiMessages().Single().Attachments.Single();
                Assert.AreEqual(4000 * Sentence.Length, attachment.AttachDataBinary.Length);
                Assert.AreEqual(Sentence + Sentence, Encoding.ASCII.GetString(attachment.AttachDataBinary, 0, 2 * Sentence.Length));
                Assert.AreEqual(0, file.Validate().Issues.Count);
            }
        }

        [DataTestMethod]
        [DataRow(PstEncryption.Permutative)]
        [DataRow(PstEncryption.Cyclic)]
        public void Unicode4kFile_WithEncoding_StoresItsBlocksAsTheyAre(PstEncryption encryption)
        {
            int compressed;
            TextAttachmentFile(NdbVersion.Unicode4k, encryption, out compressed);

            Assert.AreEqual(0, compressed);
        }

        [TestMethod]
        public void OtherFormats_NeverStoreBlocksCompressed()
        {
            int compressed;
            TextAttachmentFile(NdbVersion.Unicode, null, out compressed);

            Assert.AreEqual(0, compressed);
        }

        [TestMethod]
        public void Unicode4kFile_WithCompressedBlocks_CanBeChangedInPlace()
        {
            int compressed;
            var original = TextAttachmentFile(NdbVersion.Unicode4k, null, out compressed);
            byte[] changed;
            using (var stream = new MemoryStream())
            {
                stream.Write(original, 0, original.Length);
                stream.Position = 0;
                var file = new PstFile(stream);
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox")
                    .AddMapiMessage(new MapiMessage { Subject = "second", MessageClass = "IPM.Note" });
                file.Write();
                changed = stream.ToArray();
            }

            using (var file = new PstFile(new MemoryStream(changed)))
            {
                var messages = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").GetMapiMessages().ToArray();
                Assert.AreEqual(2, messages.Length);
                Assert.IsTrue(messages.Any(m => m.Attachments.Count == 1 && m.Attachments.Single().AttachDataBinary.Length == 4000 * Sentence.Length));
                Assert.AreEqual(0, file.Validate().Issues.Count);
            }
        }
    }
}
