namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXCDATA;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ContactAddressEntryIDTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var entryId = new ContactAddressEntryID();
            entryId.Index = 3;
            entryId.EntryIdCount = 5;
            entryId.EntryIdBytes = new byte[]{1,2,3,4,5};

            var actualEntryId = new ContactAddressEntryID();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                entryId.Write(writer);
                var reader = new BinaryReader(stream);
                stream.Position = 0;
                actualEntryId.Read(reader);

            }

            Assert.AreEqual(3U, actualEntryId.Index);
            Assert.AreEqual(5U, actualEntryId.EntryIdCount);
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4, 5 }, actualEntryId.EntryIdBytes);
        }
    }
}
