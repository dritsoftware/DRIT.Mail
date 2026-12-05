namespace DRIT.Mail.UnitTest.Validation
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Msg;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A validation reads the file and changes nothing.
    /// </summary>
    [TestClass]
    public class MailValidatorTests
    {
        private string directory;

        [TestInitialize]
        public void CreateDirectory()
        {
            this.directory = Path.Combine(Path.GetTempPath(), "drit-mail-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.directory);
        }

        [TestCleanup]
        public void DeleteDirectory()
        {
            try
            {
                foreach (var file in Directory.GetFiles(this.directory))
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                }

                Directory.Delete(this.directory, true);
            }
            catch (IOException)
            {
            }
        }

        private string CreatePst()
        {
            string path = Path.Combine(this.directory, "valid.pst");
            using (var pst = new PstFile(path))
            {
                var top = pst.Folders.GetFolderByDisplayName("Top of Personal Folders");
                var inbox = top.AddSubFolder(Class.Mail, "Inbox");
                var mail = inbox.AddEmailMessage();
                mail.Subject = "hello";
                mail.Body = "body";
                mail.Save();
                inbox.Write();
                pst.Write();
            }

            return path;
        }

        private static byte[] MsgBytes(Action<MsgMapiMessage> fill)
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                fill(message);
                message.Save();
                return stream.ToArray();
            }
        }

        // ------------------------------------------------------------------ PST

        [TestMethod]
        public void ValidatePst_ValidFile_IsValid()
        {
            string path = this.CreatePst();

            var results = MailValidator.ValidatePst(path);

            Assert.IsTrue(results.IsValid, string.Join("; ", results.Items));
        }

        [TestMethod]
        public void ValidatePst_MissingFile_IsAProblemAndIsNotCreated()
        {
            string path = Path.Combine(this.directory, "missing.pst");

            var results = MailValidator.ValidatePst(path);

            Assert.IsFalse(results.IsValid);
            Assert.AreEqual(1, results.Items.Count);
            Assert.IsFalse(File.Exists(path), "validating does not create a file");
        }

        [TestMethod]
        public void ValidatePst_EmptyFile_IsAProblemAndStaysEmpty()
        {
            string path = Path.Combine(this.directory, "empty.pst");
            File.WriteAllBytes(path, new byte[0]);

            var results = MailValidator.ValidatePst(path);

            Assert.IsFalse(results.IsValid);
            Assert.AreEqual(0, new FileInfo(path).Length, "validating does not overwrite the file");
        }

        [TestMethod]
        public void ValidatePst_ReadOnlyFile_CanBeValidated()
        {
            string path = this.CreatePst();
            File.SetAttributes(path, FileAttributes.ReadOnly);

            var results = MailValidator.ValidatePst(path);

            Assert.IsTrue(results.IsValid, string.Join("; ", results.Items));
        }

        [TestMethod]
        public void ValidatePst_FileThatIsNotAPst_IsAProblemAndIsNotLocked()
        {
            string path = Path.Combine(this.directory, "garbage.pst");
            File.WriteAllBytes(path, Enumerable.Range(0, 5000).Select(i => (byte)(i * 7)).ToArray());

            var results = MailValidator.ValidatePst(path);

            Assert.IsFalse(results.IsValid);
            File.Delete(path);
            Assert.IsFalse(File.Exists(path), "the file was closed by the validation");
        }

        [TestMethod]
        public void ValidatePst_Stream_IsLeftOpenAndUnchanged()
        {
            byte[] bytes = File.ReadAllBytes(this.CreatePst());
            using (var stream = new MemoryStream())
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Position = 0;

                var results = MailValidator.ValidatePst(stream);

                Assert.IsTrue(results.IsValid, string.Join("; ", results.Items));
                Assert.IsTrue(stream.CanRead, "the stream of the caller is still open");
                Assert.AreEqual(0, stream.Position, "the position is restored");
                CollectionAssert.AreEqual(bytes, stream.ToArray(), "the content is unchanged");
            }
        }

        [TestMethod]
        public void ValidatePst_EmptyStream_IsAProblemAndStaysEmpty()
        {
            using (var stream = new MemoryStream())
            {
                var results = MailValidator.ValidatePst(stream);

                Assert.IsFalse(results.IsValid);
                Assert.AreEqual(0, stream.Length);
            }
        }

        // ------------------------------------------------------------------ MSG

        [TestMethod]
        public void ValidateMsg_ValidMessageWithAnAttachment_IsValid()
        {
            byte[] bytes = MsgBytes(m =>
            {
                m.MessageClass = "IPM.Note";
                m.Subject = "ok";
                m.Body = "text";
                var attachment = new MapiAttachment();
                attachment.AttachLongFilename = "a.bin";
                attachment.AttachDataBinary = new byte[] { 1, 2, 3 };
                m.Attachments.Add(attachment);
            });
            string path = Path.Combine(this.directory, "ok.msg");
            File.WriteAllBytes(path, bytes);

            var results = MailValidator.ValidateMsg(path);

            Assert.IsTrue(results.IsValid, string.Join("; ", results.Items));
            File.Delete(path);
            Assert.IsFalse(File.Exists(path), "the file was closed by the validation");
        }

        [TestMethod]
        public void ValidateMsg_GarbageFile_IsAProblem()
        {
            string path = Path.Combine(this.directory, "bad.msg");
            File.WriteAllBytes(path, Encoding.ASCII.GetBytes("this is not a compound file"));

            var results = MailValidator.ValidateMsg(path);

            Assert.IsFalse(results.IsValid);
        }

        [TestMethod]
        public void ValidateMsg_Stream_IsLeftOpen()
        {
            byte[] bytes = MsgBytes(m => { m.MessageClass = "IPM.Note"; m.Subject = "ok"; });
            using (var stream = new MemoryStream(bytes))
            {
                var results = MailValidator.ValidateMsg(stream);

                Assert.IsTrue(results.IsValid, string.Join("; ", results.Items));
                Assert.IsTrue(stream.CanRead, "the stream of the caller is still open");
            }
        }

        [TestMethod]
        public void ValidateMsg_FileWithAnAttachedMessage_ChecksTheAttachedMessageToo()
        {
            byte[] bytes = MsgBytes(m =>
            {
                m.MessageClass = "IPM.Note";
                m.Subject = "outer";
                var inner = new MapiAttachment();
                inner.AttachLongFilename = "inner.msg";
                inner.AttachMethod = 5;
                var embedded = new MapiEmailMessage();
                embedded.MessageClass = "IPM.Note";
                embedded.Subject = "inner";
                embedded.Body = "inner text";
                inner.EmbeddedMessage = embedded;
                m.Attachments.Add(inner);
            });
            using (var stream = new MemoryStream(bytes))
            {
                var results = MailValidator.ValidateMsg(stream);

                Assert.IsTrue(results.IsValid, string.Join("; ", results.Items));
            }
        }
    }
}
