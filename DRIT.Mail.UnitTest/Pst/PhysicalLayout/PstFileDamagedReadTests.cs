namespace DRIT.Mail.Pst.UnitTest.PhysicalLayout
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.Folders;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Reading a damaged PST either works or fails with <see cref="PstFormatException"/>; a damaged message in a
    ///     folder is skipped with the reason recorded. No other exception type may escape for damaged data.
    /// </summary>
    [TestClass]
    public class PstFileDamagedReadTests
    {
        private const int BlockSize = 512;

        private static byte[] CreatePst()
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                var inbox = file.Folders.Top.AddSubFolder(Class.Mail, "Inbox");
                for (int i = 0; i < 3; i++)
                {
                    var message = new MapiMessage
                    {
                        Subject = "message " + i,
                        Body = "body of message " + i,
                        MessageClass = "IPM.Note"
                    };
                    message.Recipients.Add(new MapiRecipient { DisplayName = "Recipient " + i, EmailAddress = "r" + i + "@example.com" });
                    message.Attachments.Add(new MapiAttachment { AttachLongFilename = "a" + i + ".txt", AttachDataBinary = new byte[] { 1, 2, 3 } });
                    inbox.AddMapiMessage(message);
                }

                file.Write();
                return stream.ToArray();
            }
        }

        /// <summary>
        ///     Reads everything a typical consumer reads and returns the number of messages that came back.
        /// </summary>
        private static int ReadEverything(PstFile file)
        {
            int messages = 0;
            foreach (var folder in file.Folders.GetAllFoldersFlatDepthFirst())
            {
                var unused = folder.DisplayName;
                foreach (var message in folder.GetMapiMessages())
                {
                    messages++;
                    unused = message.Subject;
                    unused = message.Body;
                    unused = message.MessageClass;
                    foreach (var recipient in message.Recipients)
                    {
                        unused = recipient.DisplayName;
                        unused = recipient.EmailAddress;
                    }

                    foreach (var attachment in message.Attachments)
                    {
                        unused = attachment.AttachLongFilename;
                        var data = attachment.AttachDataBinary;
                    }
                }
            }

            return messages;
        }

        private static string Describe(Exception exception)
        {
            return exception.GetType().Name + ": " + exception.Message + Environment.NewLine + exception.StackTrace;
        }

        [TestMethod]
        public void Open_FileShorterThanItsHeader_ThrowsPstFormatException()
        {
            var data = CreatePst();

            foreach (int length in new[] { 1, 3, 4, 10, 100 })
            {
                var truncated = data.Take(length).ToArray();
                try
                {
                    new PstFile(new MemoryStream(truncated));
                    Assert.Fail("A file of " + length + " bytes is not a PST.");
                }
                catch (PstFormatException)
                {
                }
            }
        }

        [TestMethod]
        public void Open_HeaderWithoutAKnownFormatVersion_ThrowsPstFormatException()
        {
            var data = CreatePst();
            data[10] = 0x55; // wVer

            try
            {
                new PstFile(new MemoryStream(data));
                Assert.Fail("The format version is not one that can be read.");
            }
            catch (PstFormatException)
            {
            }
        }

        [TestMethod]
        public void Open_TruncatedFile_OpensOrThrowsPstFormatException()
        {
            var data = CreatePst();
            var failures = new List<string>();

            for (int length = BlockSize; length < data.Length; length += BlockSize)
            {
                try
                {
                    using (var file = new PstFile(new MemoryStream(data.Take(length).ToArray())))
                    {
                        ReadEverything(file);
                    }
                }
                catch (PstFormatException)
                {
                }
                catch (Exception ex)
                {
                    failures.Add("length " + length + ": " + Describe(ex));
                }
            }

            Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures.Take(3)));
        }

        [TestMethod]
        public void Read_AnyOneBlockDamaged_NeverRaisesAnUntypedException()
        {
            var data = CreatePst();
            var failures = new List<string>();
            int skippedMessages = 0;

            for (int offset = 0; offset + BlockSize <= data.Length; offset += BlockSize)
            {
                var damaged = (byte[])data.Clone();
                for (int i = 0; i < BlockSize; i++)
                {
                    damaged[offset + i] = 0xFF;
                }

                try
                {
                    using (var file = new PstFile(new MemoryStream(damaged)))
                    {
                        int messages = ReadEverything(file);
                        if (messages < 3 && file.ValidationResults.Issues.Any(i => i.Message.Contains("skipped")))
                        {
                            skippedMessages++;
                        }
                    }
                }
                catch (PstFormatException)
                {
                }
                catch (Exception ex)
                {
                    failures.Add("block at " + offset + ": " + Describe(ex));
                }
            }

            Assert.AreEqual(0, failures.Count, failures.Count + " untyped failures; first:" + Environment.NewLine + string.Join(Environment.NewLine, failures.Take(3)));
            Assert.IsTrue(skippedMessages > 0, "Damage inside one message should skip that message and record why.");
        }

        [TestMethod]
        public void Read_RandomlyDamagedBytes_NeverRaisesAnUntypedException()
        {
            var data = CreatePst();
            var failures = new List<string>();

            // A fresh file is mostly empty; damage that lands in the empty parts proves nothing, so it is aimed at the
            // 512 byte blocks that hold data.
            var usedBlocks = new List<int>();
            for (int offset = 0; offset + BlockSize <= data.Length; offset += BlockSize)
            {
                if (data.Skip(offset).Take(BlockSize).Any(b => b != 0))
                {
                    usedBlocks.Add(offset);
                }
            }

            for (int seed = 0; seed < 3000; seed++)
            {
                var random = new Random(seed);
                var damaged = (byte[])data.Clone();
                int changes = 1 + random.Next(6);
                for (int i = 0; i < changes; i++)
                {
                    int position = usedBlocks[random.Next(usedBlocks.Count)] + random.Next(BlockSize);
                    damaged[position] = (byte)random.Next(256);
                }

                try
                {
                    using (var file = new PstFile(new MemoryStream(damaged)))
                    {
                        ReadEverything(file);
                    }
                }
                catch (PstFormatException)
                {
                }
                catch (Exception ex)
                {
                    failures.Add("seed " + seed + ": " + Describe(ex));
                }
            }

            Assert.AreEqual(0, failures.Count, failures.Count + " untyped failures; first:" + Environment.NewLine + string.Join(Environment.NewLine, failures.Take(3)));
        }

        [TestMethod]
        public void FoldersOfAFileWithAnUnreadableHierarchy_AreEmpty()
        {
            var data = CreatePst();
            for (int i = 0; i < BlockSize; i++)
            {
                data[37 * BlockSize + i] = 0;
            }

            var file = new PstFile(new MemoryStream(data));

            Assert.IsNull(file.Folders.Top);
            Assert.AreEqual(0, file.Folders.GetAllFoldersFlatDepthFirst().Count());
            Assert.IsTrue(file.ValidationResults.Issues.Any(i => i.Severity == ValidationSeverity.Error));
        }
    }
}
