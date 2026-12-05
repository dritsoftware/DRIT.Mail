namespace DRIT.Mail.Rfc.EmlZip.UnitTest
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class EmlZipTests
    {
        [TestMethod]
        public void Reader_ReadMessage_ReadsOnlyEmlEntriesAndTracksNames()
        {
            using var archiveStream = CreateArchive(
                ("2025/first.eml", CreateMessage("First")),
                ("notes.txt", "not an email"),
                ("2026/SECOND.EML", CreateMessage("Second")));
            using var reader = new EmlZipReader(archiveStream, true);

            MimeMessage? first = reader.ReadMessage();
            Assert.IsNotNull(first);
            Assert.AreEqual("First", first.Subject);
            Assert.AreEqual("2025/first.eml", reader.CurrentEntryName);
            Assert.AreEqual(0, reader.CurrentIndex);

            MimeMessage? second = reader.ReadMessage();
            Assert.IsNotNull(second);
            Assert.AreEqual("Second", second.Subject);
            Assert.AreEqual("2026/SECOND.EML", reader.CurrentEntryName);
            Assert.AreEqual(1, reader.CurrentIndex);
            Assert.IsNull(reader.ReadMessage());
        }

        [TestMethod]
        public void Writer_WriteMessage_WritesMessagesWithSpecifiedAndGeneratedNames()
        {
            using var archiveStream = new MemoryStream();
            using (var writer = new EmlZipWriter(archiveStream, true))
            {
                writer.WriteMessage(BuildMessage("First"), "2025/first.eml");
                Assert.AreEqual("000001.eml", writer.WriteMessage(BuildMessage("Second")));
            }

            archiveStream.Position = 0;
            using var archive = new ZipArchive(archiveStream, ZipArchiveMode.Read, true);
            CollectionAssert.AreEqual(
                new[] { "2025/first.eml", "000001.eml" },
                archive.Entries.Select(entry => entry.FullName).ToArray());
        }

        [TestMethod]
        public void Collection_LoadSave_PreservesEntryNamesAndMessages()
        {
            using var source = CreateArchive(
                ("2025/first.eml", CreateMessage("First")),
                ("2026/second.eml", CreateMessage("Second")));
            var collection = EmlZipMessageCollection.Load(source);
            collection.Add(BuildMessage("Added"));

            using var destination = new MemoryStream();
            collection.Save(destination);
            destination.Position = 0;
            using var archive = new ZipArchive(destination, ZipArchiveMode.Read, true);
            CollectionAssert.AreEqual(
                new[] { "2025/first.eml", "2026/second.eml", "000001.eml" },
                archive.Entries.Select(entry => entry.FullName).ToArray());

            destination.Position = 0;
            var reloaded = EmlZipMessageCollection.Load(destination);
            Assert.AreEqual(3, reloaded.Count);
            CollectionAssert.AreEqual(new[] { "First", "Second", "Added" }, reloaded.Select(message => message.Subject).ToArray());
        }

        [TestMethod]
        public void Writer_DuplicateOrNonEmlEntry_Throws()
        {
            using var archiveStream = new MemoryStream();
            using var writer = new EmlZipWriter(archiveStream, true);
            MimeMessage message = BuildMessage("Test");
            writer.WriteMessage(message, "message.eml");

            Assert.ThrowsException<ArgumentException>(() => writer.WriteMessage(message, "message.eml"));
            Assert.ThrowsException<ArgumentException>(() => writer.WriteMessage(message, "message.txt"));
        }

        [TestMethod]
        public void MailFile_OpenEmlZip_LoadsArchive()
        {
            using var stream = CreateArchive(("message.eml", CreateMessage("Facade")));
            EmlZipMessageCollection collection = MailFile.OpenEmlZip(stream);

            Assert.AreEqual(1, collection.Count);
            Assert.AreEqual("Facade", collection[0].Subject);
        }

        private static MemoryStream CreateArchive(params (string Name, string Content)[] entries)
        {
            var result = new MemoryStream();
            using (var archive = new ZipArchive(result, ZipArchiveMode.Create, true))
            {
                foreach ((string name, string content) in entries)
                {
                    ZipArchiveEntry entry = archive.CreateEntry(name);
                    using StreamWriter writer = new StreamWriter(entry.Open());
                    writer.Write(content);
                }
            }

            result.Position = 0;
            return result;
        }

        private static string CreateMessage(string subject)
        {
            using var stream = new MemoryStream();
            BuildMessage(subject).Write(stream);
            return System.Text.Encoding.ASCII.GetString(stream.ToArray());
        }

        private static MimeMessage BuildMessage(string subject)
        {
            return new MimeMessageBuilder()
                .From(new MailboxAddress("sender@example.com"))
                .To(new MailboxAddress("receiver@example.com"))
                .Subject(subject)
                .TextBody("Body for " + subject)
                .Build();
        }
    }
}
