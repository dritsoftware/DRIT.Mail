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
    ///     Files with every encoding of the data blocks (none, permutation table, cyclic) can be created, read and changed.
    /// </summary>
    [TestClass]
    public class PstEncryptionTests
    {
        private const string Subject = "Quarterly figures of the northern region";

        private static MapiMessage Message(int index, int attachments, int attachmentSize)
        {
            var message = new MapiMessage { Subject = Subject + " " + index, Body = "body " + index, MessageClass = "IPM.Note" };
            message.Recipients.Add(new MapiRecipient { DisplayName = "R" + index, EmailAddress = "r" + index + "@example.com", AddressType = "SMTP", RecipientType = 1 });
            for (int i = 0; i < attachments; i++)
            {
                var data = new byte[attachmentSize];
                new Random(index * 1000 + i).NextBytes(data);
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "a" + i + ".bin", AttachFilename = "a.bin", AttachDataBinary = data, AttachMethod = 1 });
            }

            return message;
        }

        private static byte[] CreateFile(NdbVersion version, PstEncryption encryption)
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, version) { Encryption = encryption });
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                for (int i = 0; i < 6; i++)
                {
                    inbox.AddMapiMessage(Message(i, 2, 20000));
                }

                // Many attachments of equal size: the first bytes of some data blocks can look like the header of an X block.
                inbox.AddMapiMessage(Message(100, 150, 1000));
                inbox.AddMapiMessage(Message(101, 1, 120000));
                file.Write();
                return stream.ToArray();
            }
        }

        private static string[] Fingerprint(byte[] bytes, out int issues, out byte cryptMethod)
        {
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                cryptMethod = file.Header.CryptMethod;
                var result = file.Folders.GetAllFoldersFlatDepthFirst()
                    .SelectMany(f => f.GetMapiMessages())
                    .Select(m => m.Subject + "|" + m.Body + "|" + string.Join(",", m.Recipients.Select(r => r.EmailAddress)) + "|" +
                        string.Join(",", m.Attachments.Select(a => a.AttachLongFilename + "/" + a.AttachDataBinary.Length + "/" + a.AttachDataBinary.Take(16).Sum(b => b)).OrderBy(x => x, StringComparer.Ordinal)))
                    .OrderBy(x => x, StringComparer.Ordinal)
                    .ToArray();
                issues = file.Validate().Issues.Count;
                return result;
            }
        }

        private static bool Contains(byte[] bytes, byte[] pattern)
        {
            for (int i = 0; i <= bytes.Length - pattern.Length; i++)
            {
                int j = 0;
                while (j < pattern.Length && bytes[i + j] == pattern[j])
                {
                    j++;
                }

                if (j == pattern.Length)
                {
                    return true;
                }
            }

            return false;
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, PstEncryption.None)]
        [DataRow(NdbVersion.Unicode, PstEncryption.Permutative)]
        [DataRow(NdbVersion.Unicode, PstEncryption.Cyclic)]
        [DataRow(NdbVersion.Ansi, PstEncryption.None)]
        [DataRow(NdbVersion.Ansi, PstEncryption.Permutative)]
        [DataRow(NdbVersion.Ansi, PstEncryption.Cyclic)]
        [DataRow(NdbVersion.Unicode4k, PstEncryption.None)]
        [DataRow(NdbVersion.Unicode4k, PstEncryption.Permutative)]
        [DataRow(NdbVersion.Unicode4k, PstEncryption.Cyclic)]
        public void File_WithTheEncryption_IsWrittenAndReadBack(NdbVersion version, PstEncryption encryption)
        {
            var bytes = CreateFile(version, encryption);

            int issues;
            byte cryptMethod;
            var messages = Fingerprint(bytes, out issues, out cryptMethod);

            Assert.AreEqual(8, messages.Length);
            Assert.AreEqual(0, issues);
            Assert.AreEqual((byte)encryption, cryptMethod);
            Assert.IsTrue(messages.Any(m => m.Contains("a149.bin")), "the message with 150 attachments");
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, PstEncryption.None, true)]
        [DataRow(NdbVersion.Unicode, PstEncryption.Permutative, false)]
        [DataRow(NdbVersion.Unicode, PstEncryption.Cyclic, false)]
        [DataRow(NdbVersion.Ansi, PstEncryption.None, true)]
        [DataRow(NdbVersion.Ansi, PstEncryption.Permutative, false)]
        [DataRow(NdbVersion.Ansi, PstEncryption.Cyclic, false)]
        public void File_StoresTheSubjectAsTextOnlyWithoutEncryption(NdbVersion version, PstEncryption encryption, bool readable)
        {
            var bytes = CreateFile(version, encryption);

            Assert.AreEqual(readable, Contains(bytes, Encoding.Unicode.GetBytes(Subject)) || Contains(bytes, Encoding.UTF8.GetBytes(Subject)));
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode, PstEncryption.None)]
        [DataRow(NdbVersion.Unicode, PstEncryption.Cyclic)]
        [DataRow(NdbVersion.Ansi, PstEncryption.Cyclic)]
        [DataRow(NdbVersion.Unicode4k, PstEncryption.Cyclic)]
        public void File_WithTheEncryption_CanGetAnotherMessageInPlace(NdbVersion version, PstEncryption encryption)
        {
            var original = CreateFile(version, encryption);
            byte[] changed;
            using (var stream = new MemoryStream())
            {
                stream.Write(original, 0, original.Length);
                stream.Position = 0;
                var file = new PstFile(stream);
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").AddMapiMessage(Message(200, 3, 30000));
                file.Write();
                changed = stream.ToArray();
            }

            int issues;
            byte cryptMethod;
            var messages = Fingerprint(changed, out issues, out cryptMethod);

            Assert.AreEqual(9, messages.Length);
            Assert.AreEqual(0, issues);
            Assert.AreEqual((byte)encryption, cryptMethod);
        }
    }
}
