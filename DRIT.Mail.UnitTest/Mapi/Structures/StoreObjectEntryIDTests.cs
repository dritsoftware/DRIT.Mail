namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXCDATA;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class StoreObjectEntryIDTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var entryId = new StoreObjectEntryID();
            entryId.WrappedProviderUID = Guid.NewGuid();
            entryId.ServerShortName = "TestServerShortName";
            entryId.MailboxDN = "TestMailboxDN";

            var actualEntryId = new StoreObjectEntryID();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                entryId.Write(writer);
                var reader = new BinaryReader(stream);
                stream.Position = 0;
                actualEntryId.Read(reader);

            }

            Assert.AreEqual(entryId.WrappedProviderUID, actualEntryId.WrappedProviderUID);
            Assert.AreEqual("TestServerShortName", actualEntryId.ServerShortName);
            Assert.AreEqual("TestMailboxDN", actualEntryId.MailboxDN);
            
        }
    }
}
