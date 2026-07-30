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
