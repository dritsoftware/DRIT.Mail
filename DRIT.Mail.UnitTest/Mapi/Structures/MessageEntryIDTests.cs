namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXCDATA;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MessageEntryIDTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var entryId = new MessageEntryID();
            entryId.MessageType = 3;
            entryId.FolderDatabaseGuid = Guid.NewGuid();
            entryId.FolderGlobalCounter = 4;
            entryId.MessageDatabaseGuid = Guid.NewGuid();
            entryId.MessageGlobalCounter = 5;


            var actualEntryId = new MessageEntryID();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                entryId.Write(writer);
                var reader = new BinaryReader(stream);
                stream.Position = 0;
                actualEntryId.Read(reader);

            }

            Assert.AreEqual(3U, actualEntryId.MessageType);
            Assert.AreEqual(entryId.FolderDatabaseGuid, actualEntryId.FolderDatabaseGuid);
            Assert.AreEqual(4U, actualEntryId.FolderGlobalCounter);
            Assert.AreEqual(entryId.MessageDatabaseGuid, actualEntryId.MessageDatabaseGuid);
            Assert.AreEqual(5U, actualEntryId.MessageGlobalCounter);
        }
    }
}
