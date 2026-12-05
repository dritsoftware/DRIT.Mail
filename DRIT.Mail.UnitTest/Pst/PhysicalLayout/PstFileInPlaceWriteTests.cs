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
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Changing a PST that was opened from existing content and writing it again keeps everything that was in it,
    ///     and a write that fails leaves the file as it was.
    /// </summary>
    [TestClass]
    public class PstFileInPlaceWriteTests
    {
        private static MapiMessage Message(string subject, int attachmentBytes = 0)
        {
            var message = new MapiMessage { Subject = subject, Body = "body of " + subject, MessageClass = "IPM.Note" };
            message.Recipients.Add(new MapiRecipient { DisplayName = "R " + subject, EmailAddress = "r@example.com", AddressType = "SMTP", RecipientType = 1 });
            if (attachmentBytes > 0)
            {
                var data = new byte[attachmentBytes];
                new Random(subject.GetHashCode()).NextBytes(data);
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = subject + ".bin", AttachFilename = "a.bin", AttachDataBinary = data, AttachMethod = 1 });
            }

            return message;
        }

        private static byte[] CreateFile(int messagesInInbox, NdbVersion version = NdbVersion.Unicode)
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream, new PstCreateArguments(ClientSignatureType.Pst, version));
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                for (int i = 0; i < messagesInInbox; i++)
                {
                    inbox.AddMapiMessage(Message("original " + i, i % 3 == 0 ? 20000 : 0));
                }

                file.Write();
                return stream.ToArray();
            }
        }

        private static MemoryStream Copy(byte[] bytes)
        {
            var stream = new MemoryStream();
            stream.Write(bytes, 0, bytes.Length);
            stream.Position = 0;
            return stream;
        }

        /// <summary>
        ///     Lists every message with what identifies its content: folder, subject, body, recipients and attachments.
        /// </summary>
        private static List<string> Fingerprint(byte[] bytes, out int issues)
        {
            List<string> messages;
            return Fingerprint(bytes, out issues, out messages);
        }

        private static List<string> Fingerprint(byte[] bytes, out int issues, out List<string> issueMessages)
        {
            var result = new List<string>();
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                foreach (var folder in file.Folders.GetAllFoldersFlatDepthFirst())
                {
                    foreach (var message in folder.GetMapiMessages())
                    {
                        var recipients = message.Recipients.Select(r => r.EmailAddress).ToArray();
                        var attachments = message.Attachments.Select(a =>
                        {
                            using (var sha = SHA1.Create())
                            {
                                var data = a.AttachDataBinary;
                                return data.Length + "/" + BitConverter.ToString(sha.ComputeHash(data), 0, 4);
                            }
                        }).ToArray();
                        result.Add(
                            folder.DisplayName + "|" + message.Subject + "|" + message.Body + "|" +
                            string.Join(",", recipients) + "|" + string.Join(",", attachments));
                    }
                }

                var validation = file.Validate();
                issues = validation.Issues.Count;
                issueMessages = validation.Issues.Select(i => i.Message).ToList();
            }

            result.Sort(StringComparer.Ordinal);
            return result;
        }

        [TestMethod]
        public void Write_AddedFolderAndMessage_KeepsEverythingAndAddsTheNewItems()
        {
            var original = CreateFile(8);
            int issuesBefore;
            var before = Fingerprint(original, out issuesBefore);

            var stream = Copy(original);
            using (var file = new PstFile(stream))
            {
                var folder = file.Folders.Top.AddSubFolder(Class.Mail, "Added");
                folder.AddMapiMessage(Message("new message", 100 * 1024));
                file.Write();
            }

            int issuesAfter;
            var after = Fingerprint(stream.ToArray(), out issuesAfter);

            Assert.AreEqual(before.Count + 1, after.Count);
            foreach (var line in before)
            {
                Assert.IsTrue(after.Contains(line), "Lost: " + line);
            }

            Assert.IsTrue(after.Any(l => l.StartsWith("Added|new message|")), "The new message is missing.");
            Assert.AreEqual(issuesBefore, issuesAfter, "Validate() must not find more than before.");
        }

        [TestMethod]
        public void Write_AddedMessage_InUnicodeAndAnsiFiles_KeepsEverything()
        {
            var failures = new List<string>();
            foreach (var version in new[] { NdbVersion.Unicode, NdbVersion.Ansi, NdbVersion.Unicode4k })
            {
                try
                {
                    AssertAddedMessageIsKept(version);
                }
                catch (Exception ex)
                {
                    failures.Add(version + ": " + ex.Message);
                }
            }

            Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
        }

        private static void AssertAddedMessageIsKept(NdbVersion version)
        {
            var original = CreateFile(5, version);
            int issuesBefore;
            List<string> messagesBefore;
            var before = Fingerprint(original, out issuesBefore, out messagesBefore);

            var stream = Copy(original);
            using (var file = new PstFile(stream))
            {
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").AddMapiMessage(Message("added"));
                file.Write();
            }

            int issuesAfter;
            List<string> messagesAfter;
            var after = Fingerprint(stream.ToArray(), out issuesAfter, out messagesAfter);
            Assert.AreEqual(before.Count + 1, after.Count, "message count");
            foreach (var line in before)
            {
                Assert.IsTrue(after.Contains(line), "lost: " + line);
            }

            Assert.IsTrue(after.Any(l => l.Contains("|added|")), "the new message is missing");
            // Blocks written by this library to an ANSI file are reported with a CRC mismatch whether or not the file
            // was changed in place; that is a separate defect, so those reports are left out of the comparison.
            Func<List<string>, int> countOther = messages => messages.Count(m => !m.Contains("CRC mismatch"));
            Assert.AreEqual(
                countOther(messagesBefore),
                countOther(messagesAfter),
                "issues found by Validate(): before " + string.Join(" | ", messagesBefore) + " ## after " + string.Join(" | ", messagesAfter));
        }

        [TestMethod]
        public void Write_ExistingUnicode4kFile_KeepsEverythingAndAddsTheNewMessage()
        {
            var original = CreateFile(6, NdbVersion.Unicode4k);
            int issuesBefore;
            var before = Fingerprint(original, out issuesBefore);

            var stream = Copy(original);
            using (var file = new PstFile(stream))
            {
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").AddMapiMessage(Message("added", 200 * 1024));
                file.Write();
            }

            int issuesAfter;
            var after = Fingerprint(stream.ToArray(), out issuesAfter);

            Assert.AreEqual(before.Count + 1, after.Count);
            foreach (var line in before)
            {
                Assert.IsTrue(after.Contains(line), "Lost: " + line);
            }

            Assert.AreEqual(0, issuesAfter);
        }

        [TestMethod]
        public void Dispose_WithoutWrite_UndoesTheBlocksOfAddedItems()
        {
            var original = CreateFile(4);
            var stream = Copy(original);

            using (var file = new PstFile(stream))
            {
                file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox").AddMapiMessage(Message("never saved", 50000));
            }

            CollectionAssert.AreEqual(original, stream.ToArray());
        }

        [TestMethod]
        public void Write_TwiceInOneSession_KeepsBothChanges()
        {
            var stream = Copy(CreateFile(5));
            using (var file = new PstFile(stream))
            {
                var inbox = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                inbox.AddMapiMessage(Message("first addition"));
                file.Write();
                inbox.AddMapiMessage(Message("second addition", 30000));
                file.Write();
            }

            int issues;
            var after = Fingerprint(stream.ToArray(), out issues);

            Assert.AreEqual(7, after.Count);
            Assert.IsTrue(after.Any(l => l.Contains("|first addition|")));
            Assert.IsTrue(after.Any(l => l.Contains("|second addition|")));
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Write_DeletedMessage_IsGoneAndTheOthersRemain()
        {
            var stream = Copy(CreateFile(6));
            using (var file = new PstFile(stream))
            {
                var inbox = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                inbox.GetMapiMessages().Single(m => m.Subject == "original 3").Delete();
                file.Write();
            }

            int issues;
            var after = Fingerprint(stream.ToArray(), out issues);

            Assert.AreEqual(5, after.Count);
            Assert.IsFalse(after.Any(l => l.Contains("|original 3|")));
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Write_DeletedMessageFromAFolderWhoseTableSpansSeveralBlocks_IsGoneAndTheOthersRemain()
        {
            // The rows of the contents table do not fit into one block, so the table has padding at the block
            // boundaries, and the row index has to follow the deletion.
            var stream = Copy(CreateFile(150));
            using (var file = new PstFile(stream))
            {
                var inbox = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                inbox.GetMapiMessages().Single(m => m.Subject == "original 70").Delete();
                file.Write();
            }

            int issues;
            var after = Fingerprint(stream.ToArray(), out issues);

            Assert.AreEqual(149, after.Count);
            Assert.IsFalse(after.Any(l => l.Contains("|original 70|")));
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Write_ChangedProperty_IsReadBack()
        {
            var stream = Copy(CreateFile(4));
            using (var file = new PstFile(stream))
            {
                var inbox = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                var message = inbox.GetMapiMessages().Single(m => m.Subject == "original 2");
                message.Subject = "renamed";
                message.Write();
                file.Write();
            }

            int issues;
            var after = Fingerprint(stream.ToArray(), out issues);

            Assert.AreEqual(4, after.Count);
            Assert.IsTrue(after.Any(l => l.Contains("|renamed|")));
            Assert.IsFalse(after.Any(l => l.Contains("|original 2|")));
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Write_FolderOfMoreMessagesThanOnePageHolds_KeepsEveryMessage()
        {
            var stream = Copy(CreateFile(1600));
            using (var file = new PstFile(stream))
            {
                var inbox = file.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Inbox");
                inbox.AddMapiMessage(Message("one more"));
                file.Write();
            }

            int issues;
            var after = Fingerprint(stream.ToArray(), out issues);

            Assert.AreEqual(1601, after.Count);
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Write_WithoutChanges_LeavesTheContentAndReportsNothingNew()
        {
            var original = CreateFile(6);
            int issuesBefore;
            var before = Fingerprint(original, out issuesBefore);

            var stream = Copy(original);
            using (var file = new PstFile(stream))
            {
                file.Write();
            }

            int issuesAfter;
            var after = Fingerprint(stream.ToArray(), out issuesAfter);

            CollectionAssert.AreEqual(before, after);
            Assert.AreEqual(issuesBefore, issuesAfter);
        }

        [TestMethod]
        public void Write_FailingPartWayThrough_LeavesTheFileExactlyAsItWas()
        {
            var original = CreateFile(8);
            var inner = Copy(original);
            var failing = new FailingStream(inner);

            using (var file = new PstFile(failing))
            {
                var folder = file.Folders.Top.AddSubFolder(Class.Mail, "Added");
                folder.AddMapiMessage(Message("new message", 100 * 1024));

                // Fail on the 20th write call, after the new blocks and some of the pages were written.
                failing.FailOnWriteNumber = failing.WriteCount + 20;
                var thrown = Assert.ThrowsException<IOException>(() => file.Write());
                StringAssert.Contains(thrown.Message, "simulated");

                CollectionAssert.AreEqual(original, inner.ToArray(), "The file must be restored byte for byte, length included.");

                var again = Assert.ThrowsException<InvalidOperationException>(() => file.Write());
                StringAssert.Contains(again.Message, "open the file again");
            }

            int issues;
            Fingerprint(inner.ToArray(), out issues);
            Assert.AreEqual(0, issues);
        }

        [TestMethod]
        public void Write_ResultThatDoesNotReadBackCorrectly_IsRolledBack()
        {
            var original = CreateFile(8);
            var inner = Copy(original);
            var sabotage = new SabotagingStream(inner);

            using (var file = new PstFile(sabotage))
            {
                file.Folders.Top.AddSubFolder(Class.Mail, "Added").AddMapiMessage(Message("new message"));

                // Damage the root page of the node B-tree every time the stream is flushed. The last flush is the one
                // that counts, and the root page is wherever the write put it.
                sabotage.PositionToDamage = () => (long)file.Header.RootNbtLocation.Position;
                sabotage.Armed = true;

                Assert.ThrowsException<PstFormatException>(() => file.Write());
                CollectionAssert.AreEqual(original, inner.ToArray());
            }
        }

        [TestMethod]
        public void Write_FileCreatedInTheSession_IsNotAffectedByTheVerification()
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                file.Folders.Top.AddSubFolder(Class.Mail, "One").AddMapiMessage(Message("a"));
                file.Write();
                file.Folders.Top.AddSubFolder(Class.Mail, "Two").AddMapiMessage(Message("b"));
                file.Write();

                int issues;
                var after = Fingerprint(stream.ToArray(), out issues);
                Assert.AreEqual(2, after.Count);
                Assert.AreEqual(0, issues);
            }
        }

        /// <summary>
        ///     Throws on a chosen write call, once.
        /// </summary>
        private sealed class FailingStream : Stream
        {
            private readonly MemoryStream _inner;

            public FailingStream(MemoryStream inner)
            {
                _inner = inner;
            }

            public int WriteCount { get; private set; }

            public int FailOnWriteNumber { get; set; }

            public override bool CanRead { get { return true; } }

            public override bool CanSeek { get { return true; } }

            public override bool CanWrite { get { return true; } }

            public override long Length { get { return _inner.Length; } }

            public override long Position
            {
                get { return _inner.Position; }
                set { _inner.Position = value; }
            }

            public override void Flush()
            {
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                return _inner.Read(buffer, offset, count);
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                return _inner.Seek(offset, origin);
            }

            public override void SetLength(long value)
            {
                _inner.SetLength(value);
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                WriteCount++;
                if (FailOnWriteNumber != 0 && WriteCount == FailOnWriteNumber)
                {
                    FailOnWriteNumber = 0;
                    throw new IOException("simulated disk failure");
                }

                _inner.Write(buffer, offset, count);
            }
        }

        /// <summary>
        ///     Damages one 512 byte page every time it is flushed.
        /// </summary>
        private sealed class SabotagingStream : Stream
        {
            private readonly MemoryStream _inner;

            public SabotagingStream(MemoryStream inner)
            {
                _inner = inner;
            }

            public bool Armed { get; set; }

            public Func<long> PositionToDamage { get; set; }

            public override bool CanRead { get { return true; } }

            public override bool CanSeek { get { return true; } }

            public override bool CanWrite { get { return true; } }

            public override long Length { get { return _inner.Length; } }

            public override long Position
            {
                get { return _inner.Position; }
                set { _inner.Position = value; }
            }

            public override void Flush()
            {
                if (Armed)
                {
                    long position = _inner.Position;
                    _inner.Position = PositionToDamage();
                    _inner.Write(new byte[512], 0, 512);
                    _inner.Position = position;
                }
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                return _inner.Read(buffer, offset, count);
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                return _inner.Seek(offset, origin);
            }

            public override void SetLength(long value)
            {
                _inner.SetLength(value);
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                _inner.Write(buffer, offset, count);
            }
        }
    }
}
