using System;
using System.IO;
using System.Linq;
using System.Text;
using DRIT.Mail.Mapi;
using DRIT.Mail.Mapi.NamePropertyLookup;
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
    ///     The MSG file follows MS-OXMSG: the sizes and counts in the property streams, the layout of multi-valued properties, the
    ///     hash of a property name, the code page of ANSI messages, and the size of a stream in a compound file of version 3.
    /// </summary>
    [TestClass]
    public class MsgFormatTests
    {
        private static ICompoundFile Open(MemoryStream stream)
        {
            stream.Position = 0;
            return MsgCompoundFileFactory.CreateCompoundFileFactory().Load(stream);
        }

        private static byte[] PropertyEntry(ushort id, ushort type, uint flags, byte[] value)
        {
            var entry = new byte[16];
            BitConverter.GetBytes(type).CopyTo(entry, 0);
            BitConverter.GetBytes(id).CopyTo(entry, 2);
            BitConverter.GetBytes(flags).CopyTo(entry, 4);
            Array.Copy(value, 0, entry, 8, Math.Min(8, value.Length));
            return entry;
        }

        private static byte[] SizeValue(int size)
        {
            return BitConverter.GetBytes(size);
        }

        // ------------------------------------------------------------------------------------ the size of a stream (version 3)

        private static MemoryStream FileWithJunkInTheSizeOfAStream(CompoundVersion version, out int streamEntryOffset)
        {
            var builder = new CompoundFileBuilder(version);
            builder.AddStream("data", Enumerable.Range(0, 5000).Select(i => (byte)(i % 200 + 1)).ToArray());
            var file = new MemoryStream();
            new CompoundFileWriter().Write(builder.Build(), file);

            // the directory: the first sector is in the header at offset 48; the stream is the second entry
            file.Position = 48;
            int directorySector = new BinaryReader(file).ReadInt32();
            int sectorSize = version == CompoundVersion.V4 ? 4096 : 512;
            streamEntryOffset = (directorySector + 1) * sectorSize + 128;
            file.Position = streamEntryOffset + 124;
            file.Write(new byte[] { 0x7B, 0x00, 0x00, 0x40 }, 0, 4);
            return file;
        }

        [TestMethod]
        public void StreamSize_InAVersion3File_IgnoresTheUpperBits()
        {
            int offset;
            var file = FileWithJunkInTheSizeOfAStream(CompoundVersion.V3, out offset);

            file.Position = 0;
            var model = new CompoundFileReader(file).Read();
            var reader = new MiniStreamReader(file, model.Header, (int[])model.Fat, (int[])model.MiniFat, model.DirectoryEntries);

            Assert.AreEqual(5000, model.DirectoryEntries[1].StreamSize);
            Assert.AreEqual(5000, reader.ReadStreamData(model.DirectoryEntries[1]).Length);
        }

        [TestMethod]
        public void StreamSize_InAVersion4FileThatIsTooLarge_IsAnErrorAndNotAnEmptyStream()
        {
            int offset;
            var file = FileWithJunkInTheSizeOfAStream(CompoundVersion.V4, out offset);

            file.Position = 0;
            var model = new CompoundFileReader(file).Read();
            var reader = new MiniStreamReader(file, model.Header, (int[])model.Fat, (int[])model.MiniFat, model.DirectoryEntries);

            var exception = Assert.ThrowsException<CompoundException>(() => reader.ReadStreamData(model.DirectoryEntries[1]));
            Assert.AreEqual(CompoundErrorCode.FileTooLarge, exception.Code);
        }

        // ------------------------------------------------------------------------------------ the code page of ANSI messages

        private static MsgMapiMessage AnsiMessage(byte[] body, int? messageCodepage, int? internetCodepage)
        {
            var properties = new MemoryStream();
            properties.Write(new byte[32], 0, 32);
            byte[] entry = PropertyEntry(0x1000, 0x001E, 6, SizeValue(body.Length + 1));
            properties.Write(entry, 0, entry.Length);
            if (messageCodepage.HasValue)
            {
                entry = PropertyEntry(0x3FFD, 0x0003, 6, BitConverter.GetBytes(messageCodepage.Value));
                properties.Write(entry, 0, entry.Length);
            }

            if (internetCodepage.HasValue)
            {
                entry = PropertyEntry(0x3FDE, 0x0003, 6, BitConverter.GetBytes(internetCodepage.Value));
                properties.Write(entry, 0, entry.Length);
            }

            var builder = new CompoundFileBuilder();
            // the shorter name first: the entries of a directory are ordered by length and then by name
            builder.AddStream("__substg1.0_1000001E", body);
            builder.AddStream("__properties_version1.0", properties.ToArray());
            var file = new MemoryStream();
            new CompoundFileWriter().Write(builder.Build(), file);
            file.Position = 0;
            return MsgMapiMessage.Load(file);
        }

        [TestMethod]
        public void AnsiMessage_IsReadWithTheCodePageOfTheMessage()
        {
            const string text = "Привет мир";
            var message = AnsiMessage(Encoding.GetEncoding(1251).GetBytes(text), 1251, null);

            Assert.AreEqual(text, message.Body);
            Assert.AreEqual(1251, message.Encoding.CodePage);
        }

        [TestMethod]
        public void AnsiMessage_WithOnlyTheInternetCodePage_IsReadWithThatOne()
        {
            const string text = "ทดสอบ";
            var message = AnsiMessage(Encoding.GetEncoding(874).GetBytes(text), null, 874);

            Assert.AreEqual(text, message.Body);
        }

        [TestMethod]
        public void AnsiMessage_WithoutACodePage_IsReadAsWindows1252()
        {
            var message = AnsiMessage(new byte[] { 0x63, 0x61, 0x66, 0xE9 }, null, null);

            Assert.AreEqual("café", message.Body);
            Assert.AreEqual(1252, message.Encoding.CodePage);
        }

        [TestMethod]
        public void UnicodeMessage_ReportsUtf16()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);

                Assert.AreEqual(Encoding.Unicode.CodePage, message.Encoding.CodePage);
            }
        }

        // ------------------------------------------------------------------------------------ the hash of a property name

        [DataTestMethod]
        [DataRow("ApprovalDecision", 3209398736u)]
        [DataRow("ApprovalDecisionMaker", 870979398u)]
        [DataRow("ApprovalDecisionTime", 3284840389u)]
        [DataRow("content-class", 3858796389u)]
        [DataRow("content-transfer-encoding", 2908526955u)]
        [DataRow("content-type", 72398937u)]
        [DataRow("ConversationIndexTrackingEx", 2851043961u)]
        [DataRow("DRMLicense", 3796461380u)]
        [DataRow("Emon Scanner Build", 2419735311u)]
        [DataRow("http://schemas.microsoft.com/exchange/junkemailmovestamp", 1876173492u)]
        [DataRow("http://schemas.microsoft.com/outlook/phishingstamp", 3099233160u)]
        [DataRow("http://schemas.microsoft.com/outlook/spoofingstamp", 3215457076u)]
        [DataRow("Keywords", 786058555u)]
        [DataRow("Internet Charset Body", 449469323u)]
        [DataRow("OscContactSources", 565084808u)]
        [DataRow("STS_Id", 988174813u)]
        [DataRow("urn:schemas-microsoft-com:office:outlook#serverfoldersizes", 321021864u)]
        [DataRow("urn:schemas-microsoft-com:office:outlook#storetypeprivate", 4215567391u)]
        [DataRow("X-Antivirus-Scanner", 2422978163u)]
        [DataRow("X-Mailer", 4032753164u)]
        [DataRow("X-MimeOLE", 3227692800u)]
        [DataRow("x-cr-hashedpuzzle", 1689356979u)]
        [DataRow("x-cr-puzzleid", 2797269251u)]
        [DataRow("x-ms-exchange-organization-authas", 698835433u)]
        [DataRow("x-ms-exchange-organization-authdomain", 3920729211u)]
        [DataRow("x-ms-exchange-organization-dlp-detectedclassifications", 827039428u)]
        [DataRow("x-ms-exchange-organization-dlp-falsepositive", 2237966918u)]
        [DataRow("x-ms-exchange-organization-dlp-senderoverridejustification", 2313307573u)]
        public void NamedPropertyHash_IsTheValueThatRealFilesHave(string name, uint expected)
        {
            // The values are the ones that Outlook wrote for these names.
            Assert.AreEqual(expected, new NamedPropertyCrc32HashCalculator().CalculateCrc32Hash(name));
        }

        [TestMethod]
        public void NamedPropertyHash_CountsTheCaseOfTheName()
        {
            var calculator = new NamedPropertyCrc32HashCalculator();

            Assert.AreNotEqual(calculator.CalculateCrc32Hash("X-Mailer"), calculator.CalculateCrc32Hash("x-mailer"));
        }

        [TestMethod]
        public void NamedStringProperty_WithAnyName_IsSavedAndReadBack()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.SetString("X-Any-Header-That-Is-Not-Known", "the value");
                message.Save();

                stream.Position = 0;
                var loaded = MsgMapiMessage.Load(stream);
                Assert.AreEqual("the value", loaded.GetString("X-Any-Header-That-Is-Not-Known"));
            }
        }

        private static int NameMapSize(MemoryStream stream)
        {
            var root = Open(stream).GetRootStorage();
            var map = root.GetStorage("__nameid_version1.0");
            return map.GetStreamNames().Sum(name => (int)map.GetStream(name).StreamSize);
        }

        [TestMethod]
        public void SavingAgain_DoesNotAddTheEntriesOfTheNameMapOnceMore()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.SetString("X-First", "1");
                message.SetString("X-Second", "2");
                message.Save();
                int afterOne = NameMapSize(stream);

                message.Save();
                message.Save();

                Assert.AreEqual(afterOne, NameMapSize(stream), "the streams of the name map have the same size after three saves");
            }
        }

        [TestMethod]
        public void NameMap_WhoseMappingStreamLacksAnEntry_StillLoads()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.SetString("X-Lacking-Entry", "value");
                message.Save();

                // Take the mapping (hash bucket) streams out of the name map.
                var compound = Open(stream);
                var map = compound.GetRootStorage().GetStorage("__nameid_version1.0");
                foreach (var name in map.GetStreamNames().Where(x => x.Length == 20 && !x.StartsWith("__substg1.0_0002") && !x.StartsWith("__substg1.0_0003") && !x.StartsWith("__substg1.0_0004")).ToList())
                    map.RemoveStorage(name);
                compound.Save();

                stream.Position = 0;
                var loaded = MsgMapiMessage.Load(stream);
                Assert.AreEqual("value", loaded.GetString("X-Lacking-Entry"));
            }
        }

        // ------------------------------------------------------------------------------------ the numbers in the property stream

        private static TopLevelPropertyStreamHeader TopHeader(MemoryStream stream)
        {
            var header = new TopLevelPropertyStreamHeader();
            header.Read(Open(stream).GetRootStorage().GetStream("__properties_version1.0").GetData());
            return header;
        }

        [TestMethod]
        public void Header_HasTheNumbersOfRecipientsAndAttachments()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Recipients.Add(new MapiRecipient { DisplayName = "a" });
                message.Recipients.Add(new MapiRecipient { DisplayName = "b" });
                for (int i = 0; i < 3; i++)
                    message.Attachments.Add(new MapiAttachment { AttachLongFilename = "f" + i, AttachDataBinary = new byte[] { 1 } });
                message.Save();

                var header = TopHeader(stream);
                Assert.AreEqual(2u, header.RecipientCount);
                Assert.AreEqual(3u, header.AttachmentCount);
                Assert.AreEqual(2u, header.NextRecipientID);
                Assert.AreEqual(3u, header.NextAttachmentID);

                message.Attachments.Add(new MapiAttachment { AttachLongFilename = "g", AttachDataBinary = new byte[] { 1 } });
                message.Save();
                header = TopHeader(stream);
                Assert.AreEqual(4u, header.AttachmentCount);
                Assert.AreEqual(4u, header.NextAttachmentID);
            }
        }

        [TestMethod]
        public void Header_OfAMessageWithoutRecipientsAndAttachments_HasZeros()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Subject = "x";
                message.Save();

                var header = TopHeader(stream);
                Assert.AreEqual(0u, header.RecipientCount + header.AttachmentCount + header.NextRecipientID + header.NextAttachmentID);
            }
        }

        [TestMethod]
        public void StringSize_InThePropertyStream_CountsTheTerminator()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Subject = "Subject";
                message.Body = "Body text";
                message.SetString("X-Named", "named value");
                message.MsgFile.RootEntry.SetByteArray(0x6001, new byte[] { 1, 2, 3 });
                message.Save();

                var root = Open(stream).GetRootStorage();
                var data = root.GetStream("__properties_version1.0").GetData();
                int checkedStrings = 0;
                for (int offset = 32; offset + 16 <= data.Length; offset += 16)
                {
                    ushort type = BitConverter.ToUInt16(data, offset);
                    ushort id = BitConverter.ToUInt16(data, offset + 2);
                    int size = BitConverter.ToInt32(data, offset + 8);
                    if (type != 0x1F && type != 0x1E && type != 0x102)
                        continue;

                    long length = root.GetStream(string.Format("__substg1.0_{0:X4}{1:X4}", id, type)).StreamSize;
                    Assert.AreEqual(length + (type == 0x1F ? 2 : type == 0x1E ? 1 : 0), size, "property " + id.ToString("X4"));
                    checkedStrings++;
                }

                Assert.IsTrue(checkedStrings >= 4, "the subject, the body, the named string and the binary value");
            }
        }

        // ------------------------------------------------------------------------------------ multi-valued properties

        [TestMethod]
        public void MultiValuedString_WrittenAgainWithFewerValues_HasOnlyTheNewValues()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Categories = new[] { "a", "b", "c" };
                message.Save();
                message.Categories = new[] { "x", "yy" };
                message.Save();

                stream.Position = 0;
                var loaded = MsgMapiMessage.Load(stream);
                CollectionAssert.AreEqual(new[] { "x", "yy" }, loaded.Categories);
            }
        }

        [TestMethod]
        public void MultiValuedString_IsWrittenAsTheFormatHasIt()
        {
            using (var stream = new MemoryStream())
            {
                var entry = MsgMapiMessage.Create(stream);
                entry.MsgFile.RootEntry.SetMultipleString(0x6002, new[] { "ab", "c" });
                entry.MsgFile.RootEntry.SetMultipleString8(0x6003, new[] { "ab", "c" }, Encoding.ASCII);
                entry.Save();

                var root = Open(stream).GetRootStorage();
                var properties = root.GetStream("__properties_version1.0").GetData();
                for (int offset = 32; offset + 16 <= properties.Length; offset += 16)
                {
                    ushort type = BitConverter.ToUInt16(properties, offset);
                    ushort id = BitConverter.ToUInt16(properties, offset + 2);
                    if (id != 0x6002 && id != 0x6003)
                        continue;

                    Assert.AreEqual(id == 0x6002 ? 0x101F : 0x101E, type, "the type of the property " + id.ToString("X4"));
                    Assert.AreEqual(8, BitConverter.ToInt32(properties, offset + 8), "the size is the size of the length stream: 4 bytes for each value");

                    string container = string.Format("__substg1.0_{0:X4}{1:X4}", id, type);
                    var lengths = root.GetStream(container).GetData();
                    int terminator = type == 0x101F ? 2 : 1;
                    Assert.AreEqual(8, lengths.Length);
                    Assert.AreEqual(2 * (type == 0x101F ? 2 : 1) + terminator, BitConverter.ToInt32(lengths, 0), "the length counts the terminator");
                    var first = root.GetStream(container + "-00000000").GetData();
                    Assert.AreEqual(BitConverter.ToInt32(lengths, 0), first.Length);
                    Assert.IsTrue(first.Skip(first.Length - terminator).All(b => b == 0), "the value ends with the terminator");
                }

                Assert.AreEqual(PropertyType.PtypMultipleString8, entry.MsgFile.RootEntry.GetPropertyType(0x6003));
                CollectionAssert.AreEqual(new[] { "ab", "c" }, entry.MsgFile.RootEntry.GetMultipleString8(0x6003, Encoding.ASCII));
                CollectionAssert.AreEqual(new[] { "ab", "c" }, entry.MsgFile.RootEntry.GetMultipleString(0x6002));
            }
        }

        [TestMethod]
        public void MultiValuedProperty_WithAMissingValueStream_IsAnErrorAndNotFewerValues()
        {
            using (var stream = new MemoryStream())
            {
                var message = MsgMapiMessage.Create(stream);
                message.Categories = new[] { "a", "b", "c" };
                message.Save();

                var compound = Open(stream);
                var root = compound.GetRootStorage();
                var valueStream = root.GetStreamNames().First(x => x.Length == 29 && x.EndsWith("-00000001"));
                root.RemoveStorage(valueStream);
                compound.Save();

                stream.Position = 0;
                var loaded = MsgMapiMessage.Load(stream);
                Assert.ThrowsException<InvalidDataException>(() => loaded.Categories);
            }
        }

        // ------------------------------------------------------------------------------------ the names of the entries

        [TestMethod]
        public void CreatingAnEntryThatExists_IsRefused_AlsoWhenTheCaseDiffers()
        {
            using (var stream = new MemoryStream())
            {
                var root = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream).GetRootStorage();
                root.CreateStream("Data");

                var exception = Assert.ThrowsException<CompoundException>(() => root.CreateStream("DATA"));
                Assert.AreEqual(CompoundErrorCode.DuplicateEntry, exception.Code);
                exception = Assert.ThrowsException<CompoundException>(() => root.CreateStorage("data"));
                Assert.AreEqual(CompoundErrorCode.DuplicateEntry, exception.Code);
                Assert.IsNotNull(root.EnsureStream("data"), "Ensure returns the stream that is there");
            }
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("abcdefghijklmnopqrstuvwxyz0123456")]
        [DataRow("a/b")]
        [DataRow("a\\b")]
        [DataRow("a:b")]
        [DataRow("a!b")]
        public void CreatingAnEntryWithAnInvalidName_IsRefused(string name)
        {
            using (var stream = new MemoryStream())
            {
                var root = MsgCompoundFileFactory.CreateCompoundFileFactory().Create(stream).GetRootStorage();

                var exception = Assert.ThrowsException<CompoundException>(() => root.CreateStream(name));
                Assert.AreEqual(CompoundErrorCode.InvalidName, exception.Code);
            }
        }
    }
}
