using System;
using System.IO;
using System.Linq;
using System.Text;
using DRIT.Mail.Mapi;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Msg.Office.Compound;
using DRIT.Mail.Msg.Office.Compound.Core;
using DRIT.Mail.Msg.Office.Compound.Model;
using DRIT.Mail.Msg.Office.Compound.Read;
using DRIT.Mail.Msg.Office.Compound.Write;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Msg.UnitTest
{
    /// <summary>
    ///     Properties of an MSG message: removing, replacing with another type, entries that are kept as they are, the property
    ///     sets of names, the files, and the container that is read from damaged files.
    /// </summary>
    [TestClass]
    public class MsgPropertyTests
    {
        private static ICompoundFile Open(MemoryStream stream)
        {
            stream.Position = 0;
            return MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream);
        }

        private static MsgMapiMessage Reload(MemoryStream stream, MsgMapiMessage message)
        {
            message.Save();
            stream.Position = 0;
            return MsgMapiMessage.Load(stream);
        }

        // ------------------------------------------------------------------------------------ removing and replacing

        [TestMethod]
        public void Subject_SetToNull_IsRemovedAlsoFromTheFile()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Subject = "to be removed";
                message.Importance = 2;
                message.Save();

                message.Subject = null;
                message.Importance = null;
                var loaded = Reload(stream, message);

                Assert.IsNull(loaded.Subject);
                Assert.IsNull(loaded.Importance);
                var names = Open(stream).GetRootStorage().GetStreamNames().ToList();
                Assert.IsFalse(names.Any(x => x.StartsWith("__substg1.0_0037")), "the stream of the subject is gone");
            }
        }

        [TestMethod]
        public void RemoveProperty_RemovesTheValueStreamsOfAMultiValuedProperty()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.MsgFile.RootEntry.SetMultipleString(0x6002, new[] { "a", "b" });
                message.Save();
                Assert.IsTrue(Open(stream).GetRootStorage().GetStreamNames().Count(x => x.StartsWith("__substg1.0_6002")) == 3);

                message.MsgFile.RootEntry.RemoveProperty(0x6002);
                message.Save();

                Assert.AreEqual(0, Open(stream).GetRootStorage().GetStreamNames().Count(x => x.StartsWith("__substg1.0_6002")));
                Assert.IsFalse(message.MsgFile.RootEntry.IsPropertyIdSet(0x6002));
            }
        }

        [TestMethod]
        public void RemoveProperty_OfAPropertyThatIsNotThere_DoesNothing()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);

                message.MsgFile.RootEntry.RemoveProperty(0x6777);

                Assert.IsFalse(message.MsgFile.RootEntry.IsPropertyIdSet(0x6777));
            }
        }

        [TestMethod]
        public void Property_StoredAgainWithAnotherType_HasTheNewTypeAndOnlyItsStream()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.SetInteger32(0x6004, 5);
                message.Save();

                message.SetString(0x6004, "now a string");
                message.Save();
                Assert.AreEqual(PropertyType.PtypString, message.MsgFile.RootEntry.GetPropertyType(0x6004));

                message.SetBinary(0x6004, new byte[] { 1, 2, 3 });
                var loaded = Reload(stream, message);

                Assert.AreEqual(PropertyType.PtypBinary, loaded.MsgFile.RootEntry.GetPropertyType(0x6004));
                CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, loaded.GetBinary(0x6004));
                CollectionAssert.AreEqual(
                    new[] { "__substg1.0_60040102" },
                    Open(stream).GetRootStorage().GetStreamNames().Where(x => x.StartsWith("__substg1.0_6004")).ToArray());

                loaded.SetInteger32(0x6004, 9);
                loaded = Reload(stream, loaded);
                Assert.AreEqual(9, loaded.GetNullableInteger32(0x6004));
                Assert.AreEqual(0, Open(stream).GetRootStorage().GetStreamNames().Count(x => x.StartsWith("__substg1.0_6004")), "a number has no stream");
            }
        }

        [TestMethod]
        public void MultiValuedProperty_StoredAgainWithAnotherType_ReplacesTheOldOne()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.SetString(0x6004, "single");
                message.Save();

                message.MsgFile.RootEntry.SetMultipleString(0x6004, new[] { "x", "y" });
                Reload(stream, message);

                var names = Open(stream).GetRootStorage().GetStreamNames().Where(x => x.StartsWith("__substg1.0_6004")).ToArray();
                CollectionAssert.AreEqual(new[] { "__substg1.0_6004101F", "__substg1.0_6004101F-00000000", "__substg1.0_6004101F-00000001" }, names);
            }
        }

        // ------------------------------------------------------------------------------------ entries that are kept as they are

        private static byte[] PropertyEntry(ushort id, ushort type, uint flags, byte[] value)
        {
            var entry = new byte[16];
            BitConverter.GetBytes(type).CopyTo(entry, 0);
            BitConverter.GetBytes(id).CopyTo(entry, 2);
            BitConverter.GetBytes(flags).CopyTo(entry, 4);
            Array.Copy(value, 0, entry, 8, Math.Min(8, value.Length));
            return entry;
        }

        private static MemoryStream OddFile()
        {
            // A property 0x1000 as text and as binary (the same number with two types), and a property 0x6005 of a type that is not
            // known (0x0030), with their streams.
            var properties = new MemoryStream();
            properties.Write(new byte[32], 0, 32);
            foreach (var entry in new[]
                     {
                         PropertyEntry(0x1000, 0x001E, 6, BitConverter.GetBytes(6)),
                         PropertyEntry(0x1000, 0x0102, 6, BitConverter.GetBytes(3)),
                         PropertyEntry(0x6005, 0x0030, 6, BitConverter.GetBytes(4))
                     })
            {
                properties.Write(entry, 0, entry.Length);
            }

            var builder = new CompoundFileBuilder();
            // the entries of a directory are ordered by length and then by name
            builder.AddStream("__substg1.0_1000001E", Encoding.ASCII.GetBytes("first"));
            builder.AddStream("__substg1.0_10000102", new byte[] { 7, 8, 9 });
            builder.AddStream("__substg1.0_60050030", new byte[] { 1, 2, 3, 4 });
            builder.AddStream("__properties_version1.0", properties.ToArray());

            var file = new MemoryStream();
            new CompoundFileWriter().Write(builder.Build(), file);
            file.Position = 0;
            return file;
        }

        [TestMethod]
        public void Load_OfAStreamWithTheSameNumberAndTwoTypes_Works_AndSaveKeepsBothEntries()
        {
            var file = OddFile();
            var message = MsgMapiMessage.Load(file);

            Assert.AreEqual("first", message.GetString(0x1000), "the first entry of the number is the one that is used");
            message.Subject = "changed";
            var loaded = Reload(file, message);

            var root = Open(file).GetRootStorage();
            var properties = root.GetStream("__properties_version1.0").GetData();
            var entries = Enumerable.Range(0, (properties.Length - 32) / 16).Select(i => new { Id = BitConverter.ToUInt16(properties, 32 + 16 * i + 2), Type = BitConverter.ToUInt16(properties, 32 + 16 * i) }).ToList();
            Assert.AreEqual(2, entries.Count(e => e.Id == 0x1000), "both entries of the number are written");
            Assert.IsTrue(root.ContainsStream("__substg1.0_10000102"), "and the stream of the second one is in the file");
            Assert.AreEqual("changed", loaded.Subject);
        }

        [TestMethod]
        public void PropertyOfAnUnknownType_IsKeptWhenTheMessageIsSaved()
        {
            var file = OddFile();
            var message = MsgMapiMessage.Load(file);
            message.Subject = "changed";
            Reload(file, message);

            var root = Open(file).GetRootStorage();
            var properties = root.GetStream("__properties_version1.0").GetData();
            bool found = false;
            for (int offset = 32; offset + 16 <= properties.Length; offset += 16)
            {
                if (BitConverter.ToUInt16(properties, offset + 2) == 0x6005 && BitConverter.ToUInt16(properties, offset) == 0x0030)
                    found = true;
            }

            Assert.IsTrue(found, "the entry is still in the property stream");
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4 }, root.GetStream("__substg1.0_60050030").GetData());
        }

        // ------------------------------------------------------------------------------------ the files

        private static string TempPath()
        {
            return Path.Combine(Path.GetTempPath(), "msgproperty-" + Guid.NewGuid().ToString("N") + ".msg");
        }

        private static void CreateFile(string path, string subject)
        {
            using (var file = new FileStream(path, FileMode.Create, FileAccess.ReadWrite))
            {
                var message = MsgMapiMessage.Create(file);
                message.MessageClass = "IPM.Note";
                message.Subject = subject;
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "f.bin", AttachDataBinary = new byte[6000] });
                message.Save();
            }
        }

        [TestMethod]
        public void LoadedFile_IsNotLockedAndCanBeSavedToItsPath()
        {
            var path = TempPath();
            try
            {
                CreateFile(path, "before");

                var message = MsgMapiMessage.Load(path);
                File.Delete(path);
                Assert.IsFalse(File.Exists(path), "the loaded message does not hold the file");
                Assert.AreEqual("before", message.Subject);

                message.Subject = "after";
                message.Save();
                Assert.IsTrue(File.Exists(path), "saving writes the file again");
                using (var loaded = MsgMapiMessage.Load(path))
                {
                    Assert.AreEqual("after", loaded.Subject);
                    Assert.AreEqual(6000, loaded.Attachments[0].AttachDataBinary.Length);
                }

                Assert.AreEqual(0, Directory.GetFiles(Path.GetDirectoryName(path), Path.GetFileName(path) + ".*.tmp").Length, "no temporary file is left");
                message.Dispose();
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void ReadOnlyFile_CanBeLoaded_AndSavingItLeavesItAsItWas()
        {
            var path = TempPath();
            try
            {
                CreateFile(path, "read only");
                File.SetAttributes(path, FileAttributes.ReadOnly);
                byte[] before = File.ReadAllBytes(path);

                using (var message = MsgMapiMessage.Load(path))
                {
                    Assert.AreEqual("read only", message.Subject);
                    message.Subject = "changed";

                    bool refused = false;
                    try
                    {
                        message.Save();
                    }
                    catch (UnauthorizedAccessException)
                    {
                        refused = true;
                    }
                    catch (IOException)
                    {
                        refused = true;
                    }

                    Assert.IsTrue(refused, "a read-only file is not written");
                }

                CollectionAssert.AreEqual(before, File.ReadAllBytes(path));
                Assert.AreEqual(0, Directory.GetFiles(Path.GetDirectoryName(path), Path.GetFileName(path) + ".*.tmp").Length, "no temporary file is left");
            }
            finally
            {
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
            }
        }

        // ------------------------------------------------------------------------------------ damaged files

        private static MemoryStream ValidFile(CompoundFileBuilder builder)
        {
            var file = new MemoryStream();
            new CompoundFileWriter().Write(builder.Build(), file);
            return file;
        }

        private static void Patch(MemoryStream file, long offset, byte[] value)
        {
            file.Position = offset;
            file.Write(value, 0, value.Length);
        }

        [TestMethod]
        public void Header_WithAHugeNumberOfFatSectors_IsRefusedWithoutAllocatingForIt()
        {
            var builder = new CompoundFileBuilder();
            builder.AddStream("a", new byte[10]);
            var file = ValidFile(builder);
            Patch(file, 44, BitConverter.GetBytes(0x7FFFFFFF));
            file.Position = 0;

            var exception = Assert.ThrowsException<CompoundException>(() => new CompoundFileReader(file).Read());
            Assert.AreEqual(CompoundErrorCode.InvalidFat, exception.Code);
        }

        [TestMethod]
        public void Directory_ThatIsEmpty_IsRefusedAsACompoundException()
        {
            var builder = new CompoundFileBuilder();
            builder.AddStream("a", new byte[10]);
            var file = ValidFile(builder);
            Patch(file, 48, BitConverter.GetBytes(SidConstants.ENDOFCHAIN));
            file.Position = 0;

            Assert.ThrowsException<CompoundException>(() => new CompoundFileReader(file).Read());
        }

        [TestMethod]
        public void StreamSize_ThatTheChainCannotHold_IsRefusedBeforeAnythingIsAllocated()
        {
            var builder = new CompoundFileBuilder();
            builder.AddStream("big", new byte[5000]);
            var file = ValidFile(builder);

            file.Position = 48;
            int directorySector = new BinaryReader(file).ReadInt32();
            Patch(file, (directorySector + 1) * 512 + 128 + 120, BitConverter.GetBytes(0x7FFFFF00));

            file.Position = 0;
            var model = new CompoundFileReader(file).Read();
            var reader = new MiniStreamReader(file, model.Header, (int[])model.Fat, (int[])model.MiniFat, model.DirectoryEntries);

            var exception = Assert.ThrowsException<CompoundException>(() => reader.ReadStreamData(model.DirectoryEntries[1]));
            Assert.AreEqual(CompoundErrorCode.ChainTerminationError, exception.Code);
        }

        [TestMethod]
        public void FileWhoseLastSectorIsShort_IsReadWithZerosForTheMissingBytes()
        {
            var data = Enumerable.Range(0, 3000).Select(i => (byte)(i % 200 + 1)).ToArray();
            var builder = new CompoundFileBuilder();
            builder.AddStream("data", data);
            var file = ValidFile(builder);

            // The last sector is the FAT; its end holds only free entries.
            file.SetLength(file.Length - 100);
            file.Position = 0;
            var model = new CompoundFileReader(file).Read();
            var reader = new MiniStreamReader(file, model.Header, (int[])model.Fat, (int[])model.MiniFat, model.DirectoryEntries);

            CollectionAssert.AreEqual(data, reader.ReadStreamData(model.DirectoryEntries[1]));
        }

        [TestMethod]
        public void EntryWithANameThatIsNotAPropertyStream_IsIgnored()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Subject = "x";
                message.Save();

                var compound = Open(stream);
                var root = compound.GetRootStorage();
                root.CreateStream("__substg1.0_ZZZZZZZZ");
                root.CreateStream("__substg1.0_1");
                compound.Save();

                stream.Position = 0;
                Assert.AreEqual("x", MsgMapiMessage.Load(stream).Subject);
            }
        }

        // ------------------------------------------------------------------------------------ the tree of the entries

        private static int BlackHeight(DirectoryEntryModel[] entries, int sid, int parentIsRed, System.Collections.Generic.List<string> order)
        {
            if (sid == SidConstants.NOSTREAM)
                return 1;

            var entry = entries[sid];
            bool red = entry.Color == NodeColor.Red;
            Assert.IsFalse(red && parentIsRed == 1, "a red entry has a red entry above it");
            int left = BlackHeight(entries, entry.LeftSibling, red ? 1 : 0, order);
            order.Add(entry.Name);
            int right = BlackHeight(entries, entry.RightSibling, red ? 1 : 0, order);
            Assert.AreEqual(left, right, "the black height of the two sides of " + entry.Name);
            return left + (red ? 0 : 1);
        }

        [DataTestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(7)]
        [DataRow(8)]
        [DataRow(15)]
        [DataRow(16)]
        [DataRow(31)]
        [DataRow(100)]
        [DataRow(257)]
        public void WrittenDirectory_IsARedBlackTreeInTheOrderOfTheNames(int count)
        {
            var builder = new CompoundFileBuilder();
            var names = Enumerable.Range(0, count).Select(i => "stream" + ((i * 37) % 1000).ToString("D4") + "x" + i).ToList();
            foreach (var name in names)
                builder.AddStream(name, new byte[] { 1 });
            var file = ValidFile(builder);
            file.Position = 0;
            var model = new CompoundFileReader(file).Read();
            var entries = model.DirectoryEntries.ToArray();

            var root = entries[0];
            Assert.AreEqual(NodeColor.Black, entries[root.Child].Color, "the entry at the top is black");
            var order = new System.Collections.Generic.List<string>();
            BlackHeight(entries, root.Child, 0, order);

            Assert.AreEqual(count, order.Count);
            var expected = names.OrderBy(x => x, NameComparer.Instance).ToList();
            CollectionAssert.AreEqual(expected, order, "in the order of the names of MS-CFB (shorter first, then without the case)");
        }

        // ------------------------------------------------------------------------------------ the mini stream is read once

        private sealed class CountingStream : MemoryStream
        {
            internal long BytesRead;

            public override int Read(byte[] buffer, int offset, int count)
            {
                int read = base.Read(buffer, offset, count);
                this.BytesRead += read;
                return read;
            }
        }

        [TestMethod]
        public void ManySmallStreams_ReadTheMiniStreamOnce()
        {
            var bytes = new MemoryStream();
            var message = MsgMapiMessage.Create(bytes);
            for (int i = 0; i < 300; i++)
                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "f" + i, AttachDataBinary = Encoding.ASCII.GetBytes("content " + i) });
            message.Save();

            var counting = new CountingStream();
            counting.Write(bytes.ToArray(), 0, (int)bytes.Length);
            counting.Position = 0;
            counting.BytesRead = 0;

            var loaded = MsgMapiMessage.Load(counting);
            for (int i = 0; i < loaded.Attachments.Count; i++)
                Assert.AreEqual("content " + i, Encoding.ASCII.GetString(loaded.Attachments[i].AttachDataBinary));

            Assert.IsTrue(counting.BytesRead < 3 * counting.Length,
                "read " + counting.BytesRead + " bytes of a file of " + counting.Length + ": the mini stream is not read for each stream");
        }

        // ------------------------------------------------------------------------------------ the property set of a name

        private static readonly Guid InternetHeaders = new Guid("00020386-0000-0000-C000-000000000046");

        [TestMethod]
        public void NameInTheSetOfTheInternetHeaders_KeepsItsSetWhenSaved()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.SetString("X-Header", "value");
                message.MsgFile.MsgNamePropertyLookupMap.SetPropertyNameSet("X-Header", InternetHeaders);
                message.SetString("X-Other", "other");

                var loaded = Reload(stream, message);
                Assert.AreEqual(InternetHeaders, loaded.MsgFile.MsgNamePropertyLookupMap.GetPropertyNameSet("X-Header"));
                Assert.AreNotEqual(InternetHeaders, loaded.MsgFile.MsgNamePropertyLookupMap.GetPropertyNameSet("X-Other"), "the others are in the public strings");

                loaded = Reload(stream, loaded);
                Assert.AreEqual(InternetHeaders, loaded.MsgFile.MsgNamePropertyLookupMap.GetPropertyNameSet("X-Header"), "also after another save");
                Assert.AreEqual("value", loaded.GetString("X-Header"));
            }
        }

        [TestMethod]
        public void NameInTheSetOfTheInternetHeaders_KeepsItsSetWhenTheMessageIsCopied()
        {
            using (var sourceStream = new MemoryStream())
            using (var targetStream = new MemoryStream())
            {
                var source = MsgMapiMessage.Create(sourceStream);
                source.SetString("X-Header", "value");
                source.MsgFile.MsgNamePropertyLookupMap.SetPropertyNameSet("X-Header", InternetHeaders);

                var target = MsgMapiMessage.Create(targetStream);
                target.From(source);

                var loaded = Reload(targetStream, target);
                Assert.AreEqual(InternetHeaders, loaded.MsgFile.MsgNamePropertyLookupMap.GetPropertyNameSet("X-Header"));
            }
        }

        [TestMethod]
        public void NewMessage_HasTheDefaultName_ButALoadedOneIsNotGivenNames()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Save();
                Assert.IsNotNull(message.MsgFile.MsgNamePropertyLookupMap.GetPropertyIdentifier("content-class"), "a new message has the name");

                // A message whose name map has no names: it is read and saved, and still has none.
                var compound = Open(stream);
                var map = compound.GetRootStorage().GetStorage("__nameid_version1.0");
                foreach (var name in map.GetStreamNames().ToList())
                    map.GetStream(name).SetData(new byte[0]);
                compound.Save();

                stream.Position = 0;
                var loaded = MsgMapiMessage.Load(stream);
                loaded.Save();

                var after = Open(stream).GetRootStorage().GetStorage("__nameid_version1.0");
                Assert.AreEqual(0L, after.GetStream("__substg1.0_00030102").StreamSize, "no entry was added");
                Assert.AreEqual(0L, after.GetStream("__substg1.0_00040102").StreamSize, "no name was added");
            }
        }
    }
}
