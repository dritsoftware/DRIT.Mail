namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXCDATA;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AddressBookEntryIdTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var entryId = new AddressBookEntryId();
            entryId.Type = AddressBookEntryIDType.Container;
            entryId.X500DN = "TestX500DN";

            var actualEntryId = new AddressBookEntryId();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                entryId.Write(writer);
                var reader = new BinaryReader(stream);
                stream.Position = 0;
                actualEntryId.Read(reader);

            }

            Assert.AreEqual(AddressBookEntryIDType.Container, actualEntryId.Type);
            Assert.AreEqual("TestX500DN", actualEntryId.X500DN);
        }
    }
}
