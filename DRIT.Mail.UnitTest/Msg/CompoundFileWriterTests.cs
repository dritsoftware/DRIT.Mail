using System;
using System.IO;
using System.Linq;
using DRIT.Mail.Mapi;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;
using DRIT.Mail.Msg.Office.Compound.Read;
using DRIT.Mail.Msg.Office.Compound.Write;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Msg.UnitTest
{
    /// <summary>
    ///     The compound file that is written follows MS-CFB: streams under 4096 bytes are in the mini stream, the mini FAT is
    ///     a chain, the data of every stream is written, and a save that fails leaves the file as it was.
    /// </summary>
    [TestClass]
    public class CompoundFileWriterTests
    {
        private static byte[] Pattern(int length, int seed)
        {
            var data = new byte[length];
            for (int i = 0; i < length; i++)
                data[i] = (byte)((i * 31 + seed) % 251 + 1);
            return data;
        }

        private static CompoundFileModel Read(Stream stream)
        {
            stream.Position = 0;
            return new CompoundFileReader(stream).Read();
        }

        private static byte[] ReadStream(Stream stream, CompoundFileModel model, int entryIndex)
        {
            var reader = new MiniStreamReader(stream, model.Header, (int[])model.Fat, (int[])model.MiniFat, model.DirectoryEntries);
            return reader.ReadStreamData(model.DirectoryEntries[entryIndex]);
        }

        [DataTestMethod]
        [DataRow(3)]
        [DataRow(4)]
        public void WrittenFile_ReadsBackEveryStreamOfEverySize(int majorVersion)
        {
            var version = (CompoundVersion)majorVersion;
            var sizes = new[] { 0, 1, 63, 64, 65, 511, 512, 4095, 4096, 4097, 8192, 100000 };
            var builder = new CompoundFileBuilder(version);
            for (int i = 0; i < sizes.Length; i++)
                builder.AddStream("stream" + i, Pattern(sizes[i], i));

            using (var stream = new MemoryStream())
            {
                new CompoundFileWriter().Write(builder.Build(), stream);
                var model = Read(stream);

                for (int i = 0; i < sizes.Length; i++)
                {
                    var entry = model.DirectoryEntries[i + 1];
                    Assert.AreEqual("stream" + i, entry.Name);
                    CollectionAssert.AreEqual(Pattern(sizes[i], i), ReadStream(stream, model, i + 1), "size " + sizes[i]);
                }

                Assert.AreEqual(0, stream.Length % model.Header.SectorSize, "the file is whole sectors");
            }
        }

        [TestMethod]
        public void StreamsUnder4096Bytes_AreInTheMiniStreamAndChainedInTheMiniFat()
        {
            var builder = new CompoundFileBuilder();
            builder.AddStream("small", Pattern(100, 1));
            builder.AddStream("edge", Pattern(4095, 2));
            builder.AddStream("big", Pattern(4096, 3));

            using (var stream = new MemoryStream())
            {
                new CompoundFileWriter().Write(builder.Build(), stream);
                var model = Read(stream);

                Assert.IsTrue(model.Header.MiniFatSectorCount > 0, "there is a mini FAT");
                Assert.AreEqual(100 / 64 + 1 + 4095 / 64 + 1, model.MiniFat.Count(x => x != SidConstants.FREESECT), "the mini sectors of the two small streams");

                var root = model.DirectoryEntries[0];
                Assert.AreEqual(DirectoryEntryType.Root, root.ObjectType);
                Assert.AreEqual((long)((100 / 64 + 1 + 4095 / 64 + 1) * 64), root.StreamSize, "the size of the root entry is the size of the mini stream");

                var fatChain = new ChainResolver((int[])model.Fat, model.Fat.Count);
                var miniChain = new ChainResolver((int[])model.MiniFat, model.MiniFat.Count);
                Assert.AreEqual(2, miniChain.TraverseChain(model.DirectoryEntries[1].StartingSector).Count);
                Assert.AreEqual(64, miniChain.TraverseChain(model.DirectoryEntries[2].StartingSector).Count);
                Assert.AreEqual(8, fatChain.TraverseChain(model.DirectoryEntries[3].StartingSector).Count, "4096 bytes is not under the cutoff");
            }
        }

        [TestMethod]
        public void MiniFat_IsAChainOfSectorsInTheFat()
        {
            // 5,000 small streams need more than one sector of mini FAT.
            var builder = new CompoundFileBuilder();
            for (int i = 0; i < 400; i++)
                builder.AddStream("s" + i, Pattern(2000, i));

            using (var stream = new MemoryStream())
            {
                new CompoundFileWriter().Write(builder.Build(), stream);
                var model = Read(stream);

                Assert.IsTrue(model.Header.MiniFatSectorCount > 1);
                var chain = new ChainResolver((int[])model.Fat, model.Fat.Count).TraverseChain(model.Header.MiniFatFirstSector);
                Assert.AreEqual(model.Header.MiniFatSectorCount, chain.Count);
                Assert.IsFalse(chain.Any(s => model.Fat[s] == SidConstants.FATSECT), "no mini FAT sector is marked as a FAT sector");
            }
        }

        [TestMethod]
        public void EmptyStream_StartsWithTheEndOfChain()
        {
            var builder = new CompoundFileBuilder();
            builder.AddStream("empty", new byte[0]);
            builder.AddStream("full", Pattern(10, 1));

            using (var stream = new MemoryStream())
            {
                new CompoundFileWriter().Write(builder.Build(), stream);
                var model = Read(stream);

                Assert.AreEqual(SidConstants.ENDOFCHAIN, model.DirectoryEntries[1].StartingSector);
                Assert.AreEqual(0, model.DirectoryEntries[1].StreamSize);
            }
        }

        [TestMethod]
        public void FreeDirectoryEntries_HaveNoSiblingsAndNoChild()
        {
            var builder = new CompoundFileBuilder();
            builder.AddStream("one", Pattern(10, 1));

            using (var stream = new MemoryStream())
            {
                new CompoundFileWriter().Write(builder.Build(), stream);
                var model = Read(stream);

                Assert.AreEqual(4, model.DirectoryEntries.Count, "a sector of 4 entries");
                var free = model.DirectoryEntries[3];
                Assert.AreEqual(DirectoryEntryType.Unused, free.ObjectType);
                Assert.AreEqual(SidConstants.NOSTREAM, free.LeftSibling);
                Assert.AreEqual(SidConstants.NOSTREAM, free.RightSibling);
                Assert.AreEqual(SidConstants.NOSTREAM, free.Child);
            }
        }

        [TestMethod]
        public void MoreThan109FatSectors_NeedDifatSectors_AndReadBack()
        {
            // 7.5 MB: 15,000 sectors, so 118 FAT sectors, of which 109 are in the header.
            var data = Pattern(7500000, 5);
            var builder = new CompoundFileBuilder();
            builder.AddStream("large", data);

            using (var stream = new MemoryStream())
            {
                new CompoundFileWriter().Write(builder.Build(), stream);
                var model = Read(stream);

                Assert.IsTrue(model.Header.FatSectorCount > 109);
                Assert.AreEqual(1, model.Header.DifatSectorCount);
                CollectionAssert.AreEqual(data, ReadStream(stream, model, 1));
            }
        }

        [TestMethod]
        public void Writer_RefusesAStreamWhoseDataIsNotThere()
        {
            var model = new CompoundFileBuilder().Build();
            var entries = model.DirectoryEntries.ToList();
            entries.Add(new DirectoryEntryModel("lost", 10, DirectoryEntryType.Stream, NodeColor.Black, -1, -1, -1, Guid.Empty, 0, 0, 0, 0, 1000));
            var withoutData = new CompoundFileModel(model.Header, model.Fat, model.Difat, entries, model.MiniFat, model.MiniStream);

            var exception = Assert.ThrowsException<CompoundException>(() => new CompoundFileWriter().Write(withoutData, new MemoryStream()));
            Assert.AreEqual(CompoundErrorCode.CorruptedState, exception.Code);
        }

        [TestMethod]
        public void Writer_RefusesANameOfMoreThan31Characters()
        {
            var builder = new CompoundFileBuilder();
            builder.AddStream(new string('x', 32), Pattern(10, 1));

            var exception = Assert.ThrowsException<CompoundException>(() => new CompoundFileWriter().Write(builder.Build(), new MemoryStream()));
            Assert.AreEqual(CompoundErrorCode.InvalidName, exception.Code);
        }

        [TestMethod]
        public void Save_AfterLoad_KeepsTheStreamsThatWereNotChanged()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Subject = "one";
                message.Body = "the body that stays";
                var attachment = Pattern(6000, 7);
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "f.bin", AttachDataBinary = attachment });
                message.Save();

                stream.Position = 0;
                var loaded = MsgMapiMessage.Load(stream);
                loaded.Subject = "changed";
                loaded.Save();

                stream.Position = 0;
                var reloaded = MsgMapiMessage.Load(stream);
                Assert.AreEqual("changed", reloaded.Subject);
                Assert.AreEqual("the body that stays", reloaded.Body);
                CollectionAssert.AreEqual(attachment, reloaded.Attachments[0].AttachDataBinary);
            }
        }

        [TestMethod]
        public void Save_Twice_KeepsTheStreamsThatWereNotChangedBetweenTheSaves()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Subject = "one";
                message.Body = "the body that stays";
                var attachment = Pattern(6000, 9);
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "f.bin", AttachDataBinary = attachment });
                message.Save();

                message.Subject = "two";
                message.Save();
                message.Subject = "three";
                message.Save();

                stream.Position = 0;
                var reloaded = MsgMapiMessage.Load(stream);
                Assert.AreEqual("three", reloaded.Subject);
                Assert.AreEqual("the body that stays", reloaded.Body);
                CollectionAssert.AreEqual(attachment, reloaded.Attachments[0].AttachDataBinary);
            }
        }

        /// <summary>A stream that fails when something is written to it, once, when it is told to.</summary>
        private sealed class FailingStream : MemoryStream
        {
            internal bool FailNextWrite;

            public override void Write(byte[] buffer, int offset, int count)
            {
                if (FailNextWrite)
                {
                    FailNextWrite = false;
                    base.Write(buffer, offset, Math.Min(count, 100));
                    throw new IOException("disk full");
                }

                base.Write(buffer, offset, count);
            }
        }

        [TestMethod]
        public void Save_ThatFailsWhileWriting_PutsTheOldFileBack()
        {
            using (var stream = new FailingStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Subject = "before";
                message.Body = "body";
                message.Save();
                var before = stream.ToArray();

                message.Subject = "after";
                stream.FailNextWrite = true;
                Assert.ThrowsException<IOException>(() => message.Save());

                CollectionAssert.AreEqual(before, stream.ToArray(), "the stream is as it was");
                stream.Position = 0;
                Assert.AreEqual("before", MsgMapiMessage.Load(stream).Subject);
            }
        }

        [TestMethod]
        public void LoadingAnEmailMessage_FromAFile_DoesNotChangeTheFile()
        {
            var path = Path.Combine(Path.GetTempPath(), "emailmessage-load-" + Guid.NewGuid().ToString("N") + ".msg");
            try
            {
                using (var file = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))
                {
                    var message = MsgMapiMessage.Create(file);
                    message.MessageClass = "IPM.Note";
                    message.Subject = "kept";
                    message.Attachments.Add(new MapiAttachment { AttachLongFilename = "f.bin", AttachDataBinary = Pattern(9000, 3) });
                    message.Save();
                }

                long length = new FileInfo(path).Length;
                var loaded = MsgMapiEmailMessage.Load(path);

                Assert.AreEqual(length, new FileInfo(path).Length, "the file is not emptied");
                Assert.AreEqual("kept", loaded.Subject);
                Assert.AreEqual(1, loaded.Attachments.Count);
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                try
                {
                    File.Delete(path);
                }
                catch (IOException)
                {
                    // The loaded message keeps the file open until it is collected.
                }
            }
        }

        [TestMethod]
        public void LoadingAnEmailMessage_FromAStream_ReadsTheMessage()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.MessageClass = "IPM.Note";
                message.Subject = "from a stream";
                message.Save();
                stream.Position = 0;

                var loaded = MsgMapiEmailMessage.Load(stream);

                Assert.AreEqual("from a stream", loaded.Subject);
                Assert.IsNotNull(loaded.Attachments);
            }
        }
    }
}
