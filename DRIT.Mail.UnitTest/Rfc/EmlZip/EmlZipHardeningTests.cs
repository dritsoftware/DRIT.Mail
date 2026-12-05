namespace DRIT.Mail.Rfc.EmlZip.UnitTest
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The archive is not trusted: sizes that lie, a damaged archive, the files that macOS adds, and names that write
    ///     outside the folder that an archive is extracted into. (The archives were checked against Python's zipfile.)
    /// </summary>
    [TestClass]
    public class EmlZipHardeningTests
    {
        private static byte[] Eml(string subject, string body)
        {
            return Encoding.UTF8.GetBytes("From: a@example.com\r\nTo: b@example.com\r\nSubject: " + subject + "\r\n\r\n" + body + "\r\n");
        }

        private static byte[] Archive(params (string name, byte[] content)[] entries)
        {
            using (var memory = new MemoryStream())
            {
                using (var zip = new ZipArchive(memory, ZipArchiveMode.Create, true))
                {
                    foreach (var entry in entries)
                    {
                        using (Stream stream = zip.CreateEntry(entry.name, CompressionLevel.NoCompression).Open())
                        {
                            stream.Write(entry.content, 0, entry.content.Length);
                        }
                    }
                }

                return memory.ToArray();
            }
        }

        private static MimeMessage[] Read(byte[] archive, Action<EmlZipReader> configure = null)
        {
            using (var reader = new EmlZipReader(new MemoryStream(archive)))
            {
                configure?.Invoke(reader);
                return reader.ReadAllMessages().ToArray();
            }
        }

        [TestMethod]
        public void Reader_IgnoresDirectoriesOtherFilesAndTheResourceForksOfMacOs()
        {
            byte[] archive = Archive(
                ("a.eml", Eml("one", "x")),
                ("folder/", new byte[0]),
                ("notes.txt", Encoding.ASCII.GetBytes("not a message")),
                ("__MACOSX/._a.eml", new byte[] { 0, 5, 22, 7, 1, 2, 3 }),
                ("folder/._b.eml", new byte[] { 0, 5, 22, 7, 1, 2, 3 }),
                ("folder/b.EML", Eml("two", "x")));

            var messages = Read(archive);

            CollectionAssert.AreEqual(new[] { "one", "two" }, messages.Select(m => m.Subject).ToArray());
        }

        [TestMethod]
        public void Reader_EntryLargerThanTheLimit_IsRefusedBeforeItIsRead()
        {
            byte[] archive = Archive(("big.eml", Eml("big", new string('x', 5000))));

            var exception = Assert.ThrowsException<InvalidDataException>(() => Read(archive, r => r.MaxEntrySize = 1000));

            StringAssert.Contains(exception.Message, "too large");
        }

        [TestMethod]
        public void Reader_EntriesThatTogetherAreLargerThanTheLimit_AreRefused()
        {
            byte[] archive = Archive(("a.eml", Eml("a", new string('x', 800))), ("b.eml", Eml("b", new string('x', 800))));

            Assert.ThrowsException<InvalidDataException>(() => Read(archive, r => r.MaxTotalSize = 1200));
        }

        [TestMethod]
        public void Reader_SizeThatTheArchiveDeclaresTooSmall_IsAnError_NotATruncatedMessage()
        {
            byte[] archive = Archive(("short.eml", Eml("short", new string('x', 200))));
            PatchDeclaredSize(archive, 60);

            Assert.ThrowsException<InvalidDataException>(() => Read(archive));
        }

        [TestMethod]
        public void Reader_SizeThatTheArchiveDeclaresTooLarge_IsAnErrorAndNothingIsAllocatedForIt()
        {
            byte[] archive = Archive(("lie.eml", Eml("lie", "x")));
            PatchDeclaredSize(archive, int.MaxValue);

            Assert.ThrowsException<InvalidDataException>(() => Read(archive));
        }

        /// <summary>Changes the size of the (only) entry in the central directory of an archive.</summary>
        private static void PatchDeclaredSize(byte[] archive, int size)
        {
            // the signature of a central directory header is PK 01 02; the uncompressed size is at offset 24
            for (int i = archive.Length - 4; i >= 0; i--)
            {
                if (archive[i] == 0x50 && archive[i + 1] == 0x4B && archive[i + 2] == 0x01 && archive[i + 3] == 0x02)
                {
                    BitConverter.GetBytes(size).CopyTo(archive, i + 24);
                    return;
                }
            }

            Assert.Fail("no central directory entry");
        }

        [TestMethod]
        public void Reader_DamagedArchive_IsAnInvalidDataException()
        {
            byte[] archive = Archive(("a.eml", Eml("one", "x")), ("b.eml", Eml("two", "x")));
            var random = new Random(7);
            int errors = 0;
            for (int run = 0; run < 300; run++)
            {
                byte[] copy = (byte[])archive.Clone();
                for (int i = 0; i < 4; i++)
                {
                    copy[random.Next(copy.Length)] ^= (byte)(1 << random.Next(8));
                }

                if (run % 5 == 0)
                {
                    Array.Resize(ref copy, random.Next(copy.Length));
                }

                try
                {
                    Read(copy);
                }
                catch (InvalidDataException)
                {
                    errors++;
                }

                // any other exception fails the test
            }

            Assert.IsTrue(errors > 0, "damage was found");
        }

        [TestMethod]
        public void Reader_StreamThatIsNotAnArchive_IsAnInvalidDataException()
        {
            Assert.ThrowsException<InvalidDataException>(() => new EmlZipReader(new MemoryStream(Encoding.ASCII.GetBytes("this is not a zip file at all"))));
        }

        [TestMethod]
        public void Writer_NamesThatWriteOutsideTheTargetFolder_AreRefused()
        {
            var message = new MimeMessageBuilder().From(new MailboxAddress("A", "a@example.com")).Subject("x").TextBody("x").Build();
            foreach (string bad in new[] { "../evil.eml", "/abs.eml", "C:\\x\\y.eml", "a\\b.eml", "x/../../y.eml", "x/./y.eml", "a//b.eml", "ctl\u0001.eml" })
            {
                using (var writer = new EmlZipWriter(new MemoryStream()))
                {
                    Assert.ThrowsException<ArgumentException>(() => writer.WriteMessage(message, bad), bad);
                }
            }

            using (var writer = new EmlZipWriter(new MemoryStream()))
            {
                writer.WriteMessage(message, "folder/\u00e1rv\u00edzt\u0171r\u0151.eml");
            }
        }

        [TestMethod]
        public void Collection_SavesNamesThatAreNotValidOrAreUsedAgain_UnderNumbers()
        {
            byte[] archive = Archive(
                ("../evil.eml", Eml("traversal", "x")),
                ("dup.eml", Eml("dup1", "x")),
                ("dup.eml", Eml("dup2", "x")),
                ("fine/name.eml", Eml("fine", "x")));
            EmlZipMessageCollection collection = EmlZipMessageCollection.Load(new MemoryStream(archive));
            Assert.AreEqual(4, collection.Count);

            using (var output = new MemoryStream())
            {
                collection.Save(output);

                using (var zip = new ZipArchive(new MemoryStream(output.ToArray()), ZipArchiveMode.Read))
                {
                    var names = zip.Entries.Select(e => e.FullName).ToList();
                    Assert.AreEqual(4, names.Count);
                    CollectionAssert.Contains(names, "fine/name.eml");
                    CollectionAssert.Contains(names, "dup.eml");
                    Assert.IsFalse(names.Any(n => n.Contains("..")), "no name with ..");
                    Assert.AreEqual(4, names.Distinct(StringComparer.OrdinalIgnoreCase).Count(), "no name twice");
                }
            }
        }
    }
}
