namespace DRIT.Mail.Pst.UnitTest.Tnef
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Tnef;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Decoding of TNEF streams ([MS-OXTNEF]). The streams are built here from the layout in the specification, so
    ///     the tests do not depend on files from a mail client.
    /// </summary>
    [TestClass]
    public class TnefMessageTests
    {
        private const int AttTnefVersion = 0x00089006;

        private const int AttOemCodepage = 0x00069007;

        private const int AttSubject = 0x00018004;

        private const int AttMessageClass = 0x00078008;

        private const int AttPriority = 0x0004800D;

        private const int AttMapiProps = 0x00069003;

        private const int AttAttachRendData = 0x00069002;

        private const int AttAttachTitle = 0x00018010;

        private const int AttAttachment = 0x00069005;

        private const ushort PtypInteger16 = 0x0002;

        private const ushort PtypInteger32 = 0x0003;

        private const ushort PtypBoolean = 0x000B;

        private const ushort PtypString = 0x001F;

        private const ushort PtypString8 = 0x001E;

        private const ushort PtypBinary = 0x0102;

        // ---------------------------------------------------------------------------------------------------------
        // Builders
        // ---------------------------------------------------------------------------------------------------------

        private static void WriteAttribute(BinaryWriter writer, byte level, int id, byte[] data)
        {
            writer.Write(level);
            writer.Write(id);
            writer.Write(data.Length);
            writer.Write(data);
            ushort checksum = 0;
            foreach (byte b in data)
            {
                checksum += b;
            }

            writer.Write(checksum);
        }

        private static byte[] Text(string value)
        {
            return Encoding.ASCII.GetBytes(value + "\0");
        }

        private static byte[] TnefStream(Action<BinaryWriter> attributes)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(0x223E9F78);
                writer.Write((ushort)0x1234);
                WriteAttribute(writer, 1, AttTnefVersion, BitConverter.GetBytes(0x00010000));
                attributes(writer);
                writer.Flush();
                return stream.ToArray();
            }
        }

        private static void Pad(BinaryWriter writer, int length)
        {
            for (int i = 0; i < (4 - length % 4) % 4; i++)
            {
                writer.Write((byte)0);
            }
        }

        private static void PropertyTag(BinaryWriter writer, ushort id, ushort type)
        {
            // A MAPI property tag is (property ID << 16) | property type.
            writer.Write((id << 16) | type);
        }

        private static void Int16Property(BinaryWriter writer, ushort id, short value)
        {
            PropertyTag(writer, id, PtypInteger16);
            writer.Write(value);
            writer.Write((short)0); // padded to 4 bytes
        }

        private static void BooleanProperty(BinaryWriter writer, ushort id, bool value)
        {
            PropertyTag(writer, id, PtypBoolean);
            writer.Write((short)(value ? 1 : 0));
            writer.Write((short)0);
        }

        private static void Int32Property(BinaryWriter writer, ushort id, int value)
        {
            PropertyTag(writer, id, PtypInteger32);
            writer.Write(value);
        }

        private static void String8Property(BinaryWriter writer, ushort id, string value)
        {
            var bytes = Text(value);
            PropertyTag(writer, id, PtypString8);
            writer.Write(1); // count of values
            writer.Write(bytes.Length);
            writer.Write(bytes);
            Pad(writer, bytes.Length);
        }

        private static void UnicodeProperty(BinaryWriter writer, ushort id, string value)
        {
            var bytes = Encoding.Unicode.GetBytes(value + "\0");
            PropertyTag(writer, id, PtypString);
            writer.Write(1);
            writer.Write(bytes.Length);
            writer.Write(bytes);
            Pad(writer, bytes.Length);
        }

        private static void BinaryProperty(BinaryWriter writer, ushort id, byte[] value)
        {
            PropertyTag(writer, id, PtypBinary);
            writer.Write(1);
            writer.Write(value.Length);
            writer.Write(value);
            Pad(writer, value.Length);
        }

        private static byte[] MapiStream(int count, Action<BinaryWriter> properties)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(count);
                properties(writer);
                writer.Flush();
                return stream.ToArray();
            }
        }

        private static TnefMessage Parse(byte[] tnef, out bool parsed)
        {
            var message = new TnefMessage(new MemoryStream(tnef));
            parsed = message.Parse();
            return message;
        }

        private static ushort[] PropertyIds(MapiMessage message)
        {
            return message.MapiPropertyReader.GetPropertyIds().OrderBy(x => x).ToArray();
        }

        // ---------------------------------------------------------------------------------------------------------
        // Attributes
        // ---------------------------------------------------------------------------------------------------------

        [TestMethod]
        public void Parse_PriorityAttributeOfTwoBytes_Parses()
        {
            // attPriority is an atpShort. Reading four bytes from its two byte payload threw an exception.
            var tnef = TnefStream(w => WriteAttribute(w, 1, AttPriority, BitConverter.GetBytes((short)2)));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.IsNotNull(message.MapiMessage);
            Assert.AreEqual(2, message.MapiMessage.Priority);
        }

        [TestMethod]
        public void Parse_TextAttributes_DoNotKeepTheTerminatingNul()
        {
            var tnef = TnefStream(w =>
            {
                WriteAttribute(w, 1, AttMessageClass, Text("IPM.Note"));
                WriteAttribute(w, 1, AttSubject, Text("Hello"));
            });

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("IPM.Note", message.MapiMessage.MessageClass);
            Assert.AreEqual("Hello", message.MapiMessage.Subject);
        }

        // ---------------------------------------------------------------------------------------------------------
        // MAPI property streams
        // ---------------------------------------------------------------------------------------------------------

        [TestMethod]
        public void Parse_MapiProperties_UseIdInTheHighWordAndTypeInTheLowWord()
        {
            var stream = MapiStream(2, w =>
            {
                String8Property(w, 0x0037, "Subject");
                Int32Property(w, 0x0017, 2);
            });
            var tnef = TnefStream(w => WriteAttribute(w, 1, AttMapiProps, stream));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            CollectionAssert.AreEqual(new ushort[] { 0x0017, 0x0037 }, PropertyIds(message.MapiMessage));
            Assert.AreEqual("Subject", message.MapiMessage.Subject);
            Assert.AreEqual(2, message.MapiMessage.Importance);
        }

        [TestMethod]
        public void Parse_SixteenBitAndBooleanValues_OccupyFourBytes()
        {
            // The properties after a 16 bit value and a boolean are only found when each takes a 4 byte slot.
            var stream = MapiStream(4, w =>
            {
                Int16Property(w, 0x7770, 7);
                BooleanProperty(w, 0x7771, true);
                String8Property(w, 0x0037, "After the small values");
                Int32Property(w, 0x0017, 1);
            });
            var tnef = TnefStream(w => WriteAttribute(w, 1, AttMapiProps, stream));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("After the small values", message.MapiMessage.Subject);
            Assert.AreEqual(1, message.MapiMessage.Importance);
            Assert.AreEqual(7, message.MapiMessage.MapiPropertyReader.GetInteger16(0x7770));
        }

        [TestMethod]
        public void Parse_StringsAndBinaryValues_AreCountedAndPaddedToFourBytes()
        {
            // Lengths 1, 2, 3 and 5 need 3, 2, 1 and 3 bytes of padding.
            var stream = MapiStream(5, w =>
            {
                BinaryProperty(w, 0x7780, new byte[] { 1 });
                BinaryProperty(w, 0x7781, new byte[] { 1, 2 });
                BinaryProperty(w, 0x7782, new byte[] { 1, 2, 3 });
                BinaryProperty(w, 0x7783, new byte[] { 1, 2, 3, 4, 5 });
                UnicodeProperty(w, 0x0037, "Subject");
            });
            var tnef = TnefStream(w => WriteAttribute(w, 1, AttMapiProps, stream));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("Subject", message.MapiMessage.Subject);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4, 5 }, message.MapiMessage.MapiPropertyReader.GetBinary(0x7783));
        }

        private static readonly Guid AppointmentSet = new Guid("00062002-0000-0000-C000-000000000046");

        private static void NamedNumberProperty(BinaryWriter w, ushort placeholderId, ushort type, Guid propertySet, uint number)
        {
            PropertyTag(w, placeholderId, type);
            w.Write(propertySet.ToByteArray());
            w.Write(0);
            w.Write(number);
        }

        private static void NamedNameProperty(BinaryWriter w, ushort placeholderId, ushort type, Guid propertySet, string name)
        {
            // MNID_STRING (1): the length of the Unicode name, the name and its padding follow the GUID.
            PropertyTag(w, placeholderId, type);
            w.Write(propertySet.ToByteArray());
            w.Write(1);
            var bytes = Encoding.Unicode.GetBytes(name + "\0");
            w.Write(bytes.Length);
            w.Write(bytes);
            Pad(w, bytes.Length);
        }

        [TestMethod]
        public void Parse_NamedPropertyWithNumber_IsStoredUnderItsPropertySetAndNumber()
        {
            // MNID_ID (0): a 4 byte number follows the GUID. 0x8215 of PSETID_Appointment is "all day event".
            var stream = MapiStream(4, w =>
            {
                NamedNumberProperty(w, 0x8004, PtypBoolean, AppointmentSet, 0x8215);
                w.Write((short)1);
                w.Write((short)0);
                String8Property(w, 0x0037, "Subject");
                NamedNumberProperty(w, 0x8005, PtypInteger32, AppointmentSet, 0x8213);
                w.Write(90);
                Int32Property(w, 0x0017, 1);
            });
            var tnef = TnefStream(w => WriteAttribute(w, 1, AttMapiProps, stream));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("Subject", message.MapiMessage.Subject);
            Assert.AreEqual(1, message.MapiMessage.Importance);
            Assert.AreEqual(true, message.MapiMessage.GetNullableBoolean(PropertySetIdentifier.Appointment, 0x8215));
            Assert.AreEqual(90, message.MapiMessage.GetNullableInteger32(PropertySetIdentifier.Appointment, 0x8213));
            Assert.IsNull(message.MapiMessage.GetNullableBoolean(PropertySetIdentifier.Appointment, 0x8216), "a property that is not in the stream");
        }

        [TestMethod]
        public void Parse_NamedPropertyWithName_IsStoredUnderItsName()
        {
            var stream = MapiStream(2, w =>
            {
                NamedNameProperty(w, 0x8010, PtypInteger16, new Guid("00020329-0000-0000-C000-000000000046"), "Keywords");
                w.Write((short)42);
                w.Write((short)0);
                String8Property(w, 0x0037, "Subject");
            });
            var tnef = TnefStream(w => WriteAttribute(w, 1, AttMapiProps, stream));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("Subject", message.MapiMessage.Subject);
            Assert.AreEqual((short)42, message.MapiMessage.MapiPropertyReader.GetNullableInteger16("Keywords"));
        }

        [TestMethod]
        public void Parse_NamedPropertiesOfTheMessageAndOfAnAttachment_KeepTheirOwnValues()
        {
            // The placeholder identifiers are only unique within one stream: both streams use 0x8000 for another property.
            var messageStream = MapiStream(1, w =>
            {
                NamedNumberProperty(w, 0x8000, PtypInteger32, AppointmentSet, 0x8213);
                w.Write(15);
            });
            var attachmentStream = MapiStream(1, w =>
            {
                NamedNumberProperty(w, 0x8000, PtypInteger32, AppointmentSet, 0x8214);
                w.Write(7);
            });
            var tnef = TnefStream(w =>
            {
                WriteAttribute(w, 1, AttMapiProps, messageStream);
                WriteAttribute(w, 2, AttAttachRendData, new byte[14]);
                WriteAttribute(w, 2, AttAttachment, attachmentStream);
            });

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual(15, message.MapiMessage.GetNullableInteger32(PropertySetIdentifier.Appointment, 0x8213));
            Assert.IsNull(message.MapiMessage.GetNullableInteger32(PropertySetIdentifier.Appointment, 0x8214));
            var attachment = message.MapiMessage.Attachments.Single();
            Assert.AreEqual(7, attachment.GetNullableInteger32(PropertySetIdentifier.Appointment, 0x8214));
            Assert.IsNull(attachment.GetNullableInteger32(PropertySetIdentifier.Appointment, 0x8213));
        }

        [TestMethod]
        public void Parse_NamedPropertyWithANumberBeyond16Bits_IsSkippedAndDoesNotShiftTheStream()
        {
            var stream = MapiStream(3, w =>
            {
                NamedNumberProperty(w, 0x8000, PtypInteger32, AppointmentSet, 0x12345678);
                w.Write(5);
                String8Property(w, 0x0037, "Subject");
                Int32Property(w, 0x0017, 2);
            });
            var tnef = TnefStream(w => WriteAttribute(w, 1, AttMapiProps, stream));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("Subject", message.MapiMessage.Subject);
            Assert.AreEqual(2, message.MapiMessage.Importance);
            Assert.IsFalse(PropertyIds(message.MapiMessage).Any(id => id >= 0x8000), "nothing could be stored under a placeholder");
        }

        [TestMethod]
        public void NamedPropertiesOfATnefMessage_CopiedIntoAPst_AreReadBackWithTheirNames()
        {
            var stream = MapiStream(2, w =>
            {
                NamedNumberProperty(w, 0x8000, PtypInteger32, AppointmentSet, 0x8213);
                w.Write(30);
                NamedNameProperty(w, 0x8001, PtypInteger16, new Guid("00020329-0000-0000-C000-000000000046"), "Weight");
                w.Write((short)11);
                w.Write((short)0);
            });
            var tnef = TnefStream(w =>
            {
                WriteAttribute(w, 1, AttMessageClass, Text("IPM.Appointment"));
                WriteAttribute(w, 1, AttMapiProps, stream);
            });
            bool parsed;
            var message = Parse(tnef, out parsed);
            Assert.IsTrue(parsed);

            var pstStream = new MemoryStream();
            var file = new DRIT.Mail.Pst.PhysicalLayout.PstFile(pstStream);
            var folder = file.Folders.Top.AddSubFolder(DRIT.Mail.Mapi.API.Class.Appointment, "Calendar");
            folder.AddMapiMessage(message.MapiMessage);
            file.Write();

            var bytes = pstStream.ToArray();
            using (var reopened = new DRIT.Mail.Pst.PhysicalLayout.PstFile(new MemoryStream(bytes)))
            {
                var read = reopened.Folders.GetAllFoldersFlatDepthFirst().Single(f => f.DisplayName == "Calendar").GetMapiMessages().Single();
                Assert.AreEqual(30, read.GetNullableInteger32(PropertySetIdentifier.Appointment, 0x8213));
                Assert.AreEqual((short)11, read.MapiPropertyReader.GetNullableInteger16("Weight"));
            }
        }

        // ---------------------------------------------------------------------------------------------------------
        // Attachments
        // ---------------------------------------------------------------------------------------------------------

        [TestMethod]
        public void Parse_Attachment_TakesNameAndDataFromItsMapiProperties()
        {
            var data = Enumerable.Range(0, 1000).Select(i => (byte)(i * 7)).ToArray();
            var attachmentProperties = MapiStream(2, w =>
            {
                String8Property(w, 0x3707, "report.doc");
                BinaryProperty(w, 0x3701, data);
            });
            var tnef = TnefStream(w =>
            {
                WriteAttribute(w, 2, AttAttachRendData, new byte[14]);
                WriteAttribute(w, 2, AttAttachTitle, Text("report.doc"));
                WriteAttribute(w, 2, AttAttachment, attachmentProperties);
            });

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            var attachment = message.MapiMessage.Attachments.Single();
            Assert.AreEqual("report.doc", attachment.AttachLongFilename);
            CollectionAssert.AreEqual(data, attachment.AttachDataBinary);
        }

        [TestMethod]
        public void Parse_EightBitStrings_AreDecodedWithTheStreamCodePageAndStoredAsText()
        {
            // 0xF8 is o with a stroke in code page 1252. The model reads Subject as Unicode text.
            var oemCodepage = new byte[8];
            BitConverter.GetBytes(1252).CopyTo(oemCodepage, 0);
            var stream = MapiStream(1, w =>
            {
                PropertyTag(w, 0x0037, PtypString8);
                var bytes = new byte[] { (byte)'B', (byte)'o', (byte)'d', 0xF8, 0 };
                w.Write(1);
                w.Write(bytes.Length);
                w.Write(bytes);
                Pad(w, bytes.Length);
            });
            var tnef = TnefStream(w =>
            {
                WriteAttribute(w, 1, AttOemCodepage, oemCodepage);
                WriteAttribute(w, 1, AttMapiProps, stream);
            });

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("Bodø", message.MapiMessage.Subject);
        }

        [TestMethod]
        public void Parse_BodyAttribute_IsDecodedWithTheStreamCodePage()
        {
            // The attribute decoders read their payload from the base class constructor, before the encoding they need
            // was assigned; a body attribute always failed with a NullReferenceException.
            var tnef = TnefStream(w => WriteAttribute(w, 1, 0x0002800C, Text("Plain text body")));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("Plain text body", message.MapiMessage.Body);
        }

        [TestMethod]
        public void Parse_FromAttribute_ReadsSenderNameAndAddress()
        {
            // attFrom as the decoder lays it out: one-off marker, structure length, name length, address length (both
            // including the terminating NUL), then the name and the address.
            byte[] payload;
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                var name = Text("Alice");
                var address = Text("alice@example.org");
                writer.Write((short)1);
                writer.Write((ushort)(8 + name.Length + address.Length));
                writer.Write((ushort)name.Length);
                writer.Write((ushort)address.Length);
                writer.Write(name);
                writer.Write(address);
                writer.Flush();
                payload = stream.ToArray();
            }

            var tnef = TnefStream(w => WriteAttribute(w, 1, 0x00008000, payload));

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("Alice", message.MapiMessage.SenderName);
            Assert.AreEqual("alice@example.org", message.MapiMessage.SenderEmailAddress);
        }

        [TestMethod]
        public void Parse_AttachmentTitleAttribute_SetsTheAttachmentName()
        {
            var tnef = TnefStream(w =>
            {
                WriteAttribute(w, 2, AttAttachRendData, new byte[14]);
                WriteAttribute(w, 2, AttAttachTitle, Text("notes.txt"));
            });

            bool parsed;
            var message = Parse(tnef, out parsed);

            Assert.IsTrue(parsed);
            Assert.AreEqual("notes.txt", message.MapiMessage.Attachments.Single().AttachLongFilename);
        }
    }
}
