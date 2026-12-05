using System;
using DRIT.Mail.Pst.Shared.Bytes;

namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXCDATA;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class OneOffRecipientEntryIdTests
    {
        [TestMethod]
        public void Flags()
        {
            var entryId = new OneOffRecipientEntryId();

            Assert.AreEqual(OneOffRecipientEntryId.FormatValues.TextOnly, entryId.Format);
            
            Assert.AreEqual(OneOffRecipientEntryId.MacintoshSpecificEncodingValues.BinHex,entryId.MacintoshSpecificEncoding);
            entryId.MacintoshSpecificEncoding = OneOffRecipientEntryId.MacintoshSpecificEncodingValues.AppleDouble;
            Assert.AreEqual(OneOffRecipientEntryId.MacintoshSpecificEncodingValues.AppleDouble, entryId.MacintoshSpecificEncoding);

            

            Assert.AreEqual(OneOffRecipientEntryId.FormatValues.TextOnly, entryId.Format);
            entryId.Format = OneOffRecipientEntryId.FormatValues.TextAndHtml;
            Assert.AreEqual(OneOffRecipientEntryId.FormatValues.TextAndHtml, entryId.Format);

            Assert.IsFalse(entryId.IsMime);
            entryId.IsMime = true;
            Assert.IsTrue(entryId.IsMime);

            Assert.IsFalse(entryId.IsUnicode);
            entryId.IsUnicode = true;
            Assert.IsTrue(entryId.IsUnicode);

            Assert.IsFalse(entryId.ShouldLookupInAddressBook);
            entryId.ShouldLookupInAddressBook = true;
            Assert.IsTrue(entryId.ShouldLookupInAddressBook);
        }
        /// <summary>
        ///     The way Outlook writes a one-off entry id for an e-mail address: the flags field reads 0x8000 as a
        ///     little-endian number (the Unicode flag), and the three strings are UTF-16.
        /// </summary>
        private static byte[] OutlookOneOffEntryId(ushort flags, string name, string type, string address)
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                writer.Write(0u);
                writer.Write(new byte[] { 0x81, 0x2B, 0x1F, 0xA4, 0xBE, 0xA3, 0x10, 0x19, 0x9D, 0x6E, 0x00, 0xDD, 0x01, 0x0F, 0x54, 0x02 });
                writer.Write((ushort)0);
                writer.Write(flags);
                foreach (var text in new[] { name, type, address })
                {
                    writer.Write(System.Text.Encoding.Unicode.GetBytes(text));
                    writer.Write((ushort)0);
                }

                return stream.ToArray();
            }
        }

        [TestMethod]
        public void Read_OfAnEntryIdOfOutlook_ReadsTheUnicodeStrings()
        {
            var bytes = OutlookOneOffEntryId(0x8000, "Árpád Tóth", "SMTP", "arpad@example.org");

            var entryId = new OneOffRecipientEntryId();
            entryId.Read(bytes);

            Assert.IsTrue(entryId.IsUnicode);
            Assert.AreEqual("Árpád Tóth", entryId.DisplayName);
            Assert.AreEqual("SMTP", entryId.AddressType);
            Assert.AreEqual("arpad@example.org", entryId.EmailAddress);
            CollectionAssert.AreEqual(bytes, WrittenBytes(entryId));
        }

        [TestMethod]
        public void Flags_AsOutlookWritesThem_AreTheFlagsOfTheSpecification()
        {
            var entryId = new OneOffRecipientEntryId();
            entryId.Read(OutlookOneOffEntryId(0x8001, "n", "SMTP", "a@b.c"));

            Assert.IsTrue(entryId.IsUnicode, "0x8000 is the Unicode flag");
            Assert.IsTrue(entryId.IsMime, "0x0001 is the flag for a message in MIME format (no rich information)");
            Assert.IsFalse(entryId.ShouldLookupInAddressBook);

            var other = new OneOffRecipientEntryId();
            other.Read(OutlookOneOffEntryId(0x1000, "n", "SMTP", "a@b.c"));
            Assert.IsFalse(other.IsUnicode);
            Assert.IsTrue(other.ShouldLookupInAddressBook, "0x1000 is the flag that the address book cannot be used");
        }

        [TestMethod]
        public void Unicode_SetByTheProperty_IsTheBitOfTheFilesOfOutlook()
        {
            var entryId = new OneOffRecipientEntryId();
            entryId.Flags2 = 0;
            entryId.IsUnicode = true;

            Assert.AreEqual(0x8000, entryId.Flags2);
        }

        private static byte[] WrittenBytes(OneOffRecipientEntryId entryId)
        {
            using (var stream = new MemoryStream())
            {
                entryId.Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }

        [TestMethod]
        public void Write_Read_Ansi()
        {
            var entryId = new OneOffRecipientEntryId();
            entryId.Flags2 = 3;
            entryId.DisplayName = "TestDisplayName";
            entryId.AddressType = "TestAddressType";
            entryId.EmailAddress = "TestEmailAddress";

            var actualEntryId = new OneOffRecipientEntryId();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                entryId.Write(writer);
                var reader = new BinaryReader(stream);
                stream.Position = 0;
                actualEntryId.Read(reader);

            }

            Assert.AreEqual(3, actualEntryId.Flags2);
            Assert.AreEqual("TestDisplayName", actualEntryId.DisplayName);
            Assert.AreEqual("TestAddressType", actualEntryId.AddressType);
            Assert.AreEqual("TestEmailAddress", actualEntryId.EmailAddress);
        }
        [TestMethod]
        public void Write_Read_Unicode()
        {
            var entryId = new OneOffRecipientEntryId();
            entryId.IsUnicode = true;
            entryId.DisplayName = "TestDisplayName";
            entryId.AddressType = "TestAddressType";
            entryId.EmailAddress = "TestEmailAddress";

            var actualEntryId = new OneOffRecipientEntryId();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                entryId.Write(writer);
                var reader = new BinaryReader(stream);
                stream.Position = 0;
                actualEntryId.Read(reader);

            }

            Assert.IsTrue(actualEntryId.IsUnicode);
            Assert.AreEqual("TestDisplayName", actualEntryId.DisplayName);
            Assert.AreEqual("TestAddressType", actualEntryId.AddressType);
            Assert.AreEqual("TestEmailAddress", actualEntryId.EmailAddress);
        }
    }
}
