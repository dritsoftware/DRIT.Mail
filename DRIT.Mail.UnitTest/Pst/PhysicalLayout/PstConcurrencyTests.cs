namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.Collections.Concurrent;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A <see cref="PstFile" /> may only be used by one thread at a time, but different files do not share anything
    ///     that is changed: files that are created, written and read on several threads at once are the same as when they
    ///     are done one after the other.
    /// </summary>
    [TestClass]
    public class PstConcurrencyTests
    {
        private static byte[] CreateAndWrite(int index, NdbVersion version)
        {
            var stream = new MemoryStream();
            using (var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, version)))
            {
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox " + index);
                for (int i = 0; i < 25; i++)
                {
                    var message = new MapiMessage { Subject = "m" + index + "/" + i, Body = new string('b', 100 * (i + 1)), MessageClass = "IPM.Note" };
                    message.Recipients.Add(new MapiRecipient { DisplayName = "R" + i, EmailAddress = "r" + i + "@example.com", AddressType = "SMTP", RecipientType = 1 });
                    message.Attachments.Add(new MapiAttachment { AttachLongFilename = "a" + i + ".bin", AttachDataBinary = Enumerable.Range(0, 3000 + i).Select(b => (byte)(b + index)).ToArray(), AttachMethod = 1 });
                    inbox.AddMapiMessage(message);
                }

                file.Write();
            }

            return stream.ToArray();
        }

        private static string Summary(byte[] bytes, int index)
        {
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var inbox = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox " + index);
                var messages = inbox.GetMapiMessages().OrderBy(m => m.Subject, StringComparer.Ordinal).ToArray();
                return string.Join(
                    ";",
                    messages.Select(m => m.Subject + ":" + m.Body.Length + ":" + m.Recipients.Count + ":" + m.Attachments.Single().AttachDataBinary.Length))
                    + "|" + file.Validate().Issues.Count;
            }
        }

        [DataTestMethod]
        [DataRow(NdbVersion.Unicode)]
        [DataRow(NdbVersion.Ansi)]
        [DataRow(NdbVersion.Unicode4k)]
        public void Files_CreatedAndReadOnSeveralThreads_AreTheSameAsOneAfterTheOther(NdbVersion version)
        {
            const int Count = 8;
            var expected = Enumerable.Range(0, Count).Select(i => Summary(CreateAndWrite(i, version), i)).ToArray();

            var actual = new ConcurrentDictionary<int, string>();
            Parallel.For(0, Count, new ParallelOptions { MaxDegreeOfParallelism = Count }, i =>
            {
                actual[i] = Summary(CreateAndWrite(i, version), i);
            });

            for (int i = 0; i < Count; i++)
            {
                Assert.AreEqual(expected[i], actual[i], "file " + i);
                Assert.IsTrue(expected[i].EndsWith("|0"), "no validation issue: " + expected[i].Substring(expected[i].LastIndexOf('|')));
            }
        }

        [TestMethod]
        public void SeveralThreads_ReadingTheSameBytesWithTheirOwnFiles_GetTheSameItems()
        {
            var bytes = CreateAndWrite(3, NdbVersion.Unicode);
            var expected = Summary(bytes, 3);
            var results = new ConcurrentBag<string>();

            Parallel.For(0, 8, new ParallelOptions { MaxDegreeOfParallelism = 8 }, i => results.Add(Summary(bytes, 3)));

            Assert.AreEqual(8, results.Count);
            Assert.IsTrue(results.All(r => r == expected));
        }
    }
}
