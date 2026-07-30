namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXCDATA;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class RecipientRowTests
    {
        [TestMethod]
        public void Setting_string_properties_should_set_flags()
        {
            var row = new RecipientRow();
            Assert.IsFalse(row.RecipientFlags.IsAddressTypeIncluded);
            Assert.IsFalse(row.RecipientFlags.IsEmailAddressIncluded);
            Assert.IsFalse(row.RecipientFlags.IsDisplayNameIncluded);
            Assert.IsFalse(row.RecipientFlags.IsSimpleDisplayNameIncluded);
            Assert.IsFalse(row.RecipientFlags.IsTransmittableDisplayNameIncluded);

            row.AddressType = "TestAddressType";
            row.EmailAddress = "TestEmailAddress";
            row.DisplayName = "TestDisplayName";
            row.SimpleDisplayName = "TestSimpleDisplayName";
            row.TransmittableDisplayName = "TestTransmittableDisplayName";

            Assert.AreEqual("TestAddressType", row.AddressType);
            Assert.AreEqual("TestEmailAddress", row.EmailAddress);
            Assert.AreEqual("TestDisplayName", row.DisplayName);
            Assert.AreEqual("TestSimpleDisplayName", row.SimpleDisplayName);
            Assert.AreEqual("TestTransmittableDisplayName", row.TransmittableDisplayName);

            Assert.IsTrue(row.RecipientFlags.IsAddressTypeIncluded);
            Assert.IsTrue(row.RecipientFlags.IsEmailAddressIncluded);
            Assert.IsTrue(row.RecipientFlags.IsDisplayNameIncluded);
            Assert.IsTrue(row.RecipientFlags.IsSimpleDisplayNameIncluded);
            Assert.IsTrue(row.RecipientFlags.IsTransmittableDisplayNameIncluded);
        }

        [TestMethod]
        public void Write_Read_Ansi()
        {
            var row = new RecipientRow();
            row.RecipientFlags.IsUnicode = false;
            row.AddressType = "TestAddressType";
            row.EmailAddress = "TestEmailAddress";
            row.DisplayName = "TestDisplayName";
            row.SimpleDisplayName = "TestSimpleDisplayName";
            row.TransmittableDisplayName = "TestTransmittableDisplayName";

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                row.Write(writer);

                stream.Position = 0;
                var reader = new BinaryReader(stream);
                var actualRow = new RecipientRow();
                actualRow.Read(reader);

                Assert.AreEqual("TestAddressType", actualRow.AddressType);
                Assert.AreEqual("TestEmailAddress", actualRow.EmailAddress);
                Assert.AreEqual("TestDisplayName", actualRow.DisplayName);
                Assert.AreEqual("TestSimpleDisplayName", actualRow.SimpleDisplayName);
                Assert.AreEqual("TestTransmittableDisplayName", actualRow.TransmittableDisplayName);
            }
        }

        [TestMethod]
        public void Write_Read_Unicode()
        {
            var row = new RecipientRow();
            row.RecipientFlags.IsUnicode = true;
            row.AddressType = "TestAddressType";
            row.EmailAddress = "TestEmailAddress";
            row.DisplayName = "TestDisplayName";
            row.SimpleDisplayName = "TestSimpleDisplayName";
            row.TransmittableDisplayName = "TestTransmittableDisplayName";

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                row.Write(writer);

                stream.Position = 0;
                var reader = new BinaryReader(stream);
                var actualRow = new RecipientRow();
                actualRow.Read(reader);

                Assert.AreEqual("TestAddressType", actualRow.AddressType);
                Assert.AreEqual("TestEmailAddress", actualRow.EmailAddress);
                Assert.AreEqual("TestDisplayName", actualRow.DisplayName);
                Assert.AreEqual("TestSimpleDisplayName", actualRow.SimpleDisplayName);
                Assert.AreEqual("TestTransmittableDisplayName", actualRow.TransmittableDisplayName);
            }
        }
    }
}
