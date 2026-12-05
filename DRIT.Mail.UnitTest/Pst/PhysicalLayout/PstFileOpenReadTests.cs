namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Opening a PST file to read it must need no write access, must not create or change anything, and must not
    ///     keep the file locked.
    /// </summary>
    [TestClass]
    public class PstFileOpenReadTests
    {
        private string _directory;

        [TestInitialize]
        public void TestInitialize()
        {
            this._directory = Path.Combine(Path.GetTempPath(), "PstOpenRead_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this._directory);
        }

        [TestCleanup]
        public void TestCleanup()
        {
            foreach (var file in Directory.GetFiles(this._directory))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }

            Directory.Delete(this._directory, true);
        }

        private string CreatePstFile(string name)
        {
            var path = Path.Combine(this._directory, name);
            using (var file = new PstFile(path))
            {
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                var message = new MapiMessage { Subject = "hello", Body = "body", MessageClass = "IPM.Note" };
                message.Recipients.Add(new MapiRecipient { DisplayName = "Alice", EmailAddress = "alice@example.org", AddressType = "SMTP", RecipientType = 1 });
                inbox.AddMapiMessage(message);
                file.Write();
            }

            return path;
        }

        [TestMethod]
        public void OpenRead_ReadOnlyFile_Opens()
        {
            var path = this.CreatePstFile("readonly.pst");
            File.SetAttributes(path, FileAttributes.ReadOnly);

            using (var file = PstFile.OpenRead(path))
            {
                Assert.IsNotNull(file.Folders.Top);
                Assert.AreEqual(0, file.ValidationResults.Issues.Count);
            }
        }

        [TestMethod]
        public void OpenRead_FileThatAnotherReaderHoldsOpen_Opens()
        {
            var path = this.CreatePstFile("shared.pst");

            // Another program reading the file and refusing writers. The PstFile(string) constructor asks for write
            // access and fails with a sharing violation.
            using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                using (var file = PstFile.OpenRead(path))
                {
                    Assert.IsNotNull(file.Folders.Top);
                }
            }
        }

        [TestMethod]
        public void OpenRead_MissingFile_ThrowsAndDoesNotCreateIt()
        {
            var path = Path.Combine(this._directory, "missing.pst");

            try
            {
                PstFile.OpenRead(path);
                Assert.Fail("A missing file must not open.");
            }
            catch (FileNotFoundException)
            {
            }

            Assert.IsFalse(File.Exists(path), "Opening for reading must not create the file.");
        }

        [TestMethod]
        public void OpenRead_EmptyFile_ThrowsAndLeavesItEmpty()
        {
            var path = Path.Combine(this._directory, "empty.pst");
            File.WriteAllBytes(path, new byte[0]);

            try
            {
                PstFile.OpenRead(path);
                Assert.Fail("An empty file is not a PST.");
            }
            catch (InvalidDataException)
            {
            }

            Assert.AreEqual(0, new FileInfo(path).Length);
        }

        [TestMethod]
        public void OpenRead_Disposed_ReleasesTheFile()
        {
            var path = this.CreatePstFile("release.pst");

            PstFile.OpenRead(path).Dispose();

            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
            }
        }

        [TestMethod]
        public void Write_OnAFileOpenedForReading_ThrowsAClearError()
        {
            var path = this.CreatePstFile("nowrite.pst");

            using (var file = PstFile.OpenRead(path))
            {
                try
                {
                    file.Write();
                    Assert.Fail("A read-only PST cannot be written.");
                }
                catch (InvalidOperationException ex)
                {
                    StringAssert.Contains(ex.Message, "read-only");
                }
            }
        }

        [TestMethod]
        public void MailFileOpenPst_ReadOnlyFile_Opens()
        {
            var path = this.CreatePstFile("mailfile.pst");
            File.SetAttributes(path, FileAttributes.ReadOnly);

            using (var file = MailFile.OpenPst(path))
            {
                Assert.IsNotNull(file.Folders.Top);
            }
        }

        [TestMethod]
        public void MailFileOpenPst_MissingPath_DoesNotCreateAFile()
        {
            var path = Path.Combine(this._directory, "typo.pst");

            try
            {
                MailFile.OpenPst(path);
                Assert.Fail("A missing file must not open.");
            }
            catch (FileNotFoundException)
            {
            }

            Assert.IsFalse(File.Exists(path));
        }

        [TestMethod]
        public void MailFileOpenPst_EmptyStream_ThrowsAndLeavesItEmpty()
        {
            using (var stream = new MemoryStream())
            {
                try
                {
                    MailFile.OpenPst(stream);
                    Assert.Fail("An empty stream is not a PST.");
                }
                catch (InvalidDataException)
                {
                }

                Assert.AreEqual(0, stream.Length, "Opening for reading must not write a new PST into the stream.");
            }
        }

        [TestMethod]
        public void CloneFrom_ReadOnlySourceFile_ClonesAndReleasesTheSource()
        {
            var source = this.CreatePstFile("source.pst");
            File.SetAttributes(source, FileAttributes.ReadOnly);
            var destination = Path.Combine(this._directory, "clone.pst");

            using (var clone = PstFile.CloneFrom(destination, source, new PstCloneOptions()))
            {
                clone.Write();
            }

            // The source is closed again...
            using (new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.None))
            {
            }

            // ...and the clone does not depend on it.
            using (var reopened = PstFile.OpenRead(destination))
            {
                var inbox = reopened.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                var message = inbox.GetMapiMessages().Single();
                Assert.AreEqual("hello", message.Subject);
                Assert.AreEqual("Alice", message.Recipients.Single().DisplayName);
            }
        }

        [TestMethod]
        public void CloneFrom_MissingSourceFile_DoesNotCreateTheDestination()
        {
            var destination = Path.Combine(this._directory, "never.pst");

            try
            {
                PstFile.CloneFrom(destination, Path.Combine(this._directory, "missing.pst"), new PstCloneOptions());
                Assert.Fail("A missing source must not clone.");
            }
            catch (FileNotFoundException)
            {
            }

            Assert.IsFalse(File.Exists(destination));
        }
    }
}
