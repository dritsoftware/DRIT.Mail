namespace DRIT.Mail.Mapi.UnitTest.Structures
{
    using System;
    using System.IO;

    using DRIT.Mail.Mapi.Structures.OXCDATA;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class FolderEntryIDTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var entryId = new FolderEntryID();
            entryId.FolderType = 3;
            entryId.DatabaseGuid = Guid.NewGuid();
            entryId.GlobalCounter = 4;
            

            var actualEntryId = new FolderEntryID();
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                entryId.Write(writer);
                var reader = new BinaryReader(stream);
                stream.Position = 0;
                actualEntryId.Read(reader);

            }

            Assert.AreEqual(3U, actualEntryId.FolderType);
            Assert.AreEqual(entryId.DatabaseGuid, actualEntryId.DatabaseGuid);
            Assert.AreEqual(4U, actualEntryId.GlobalCounter);
            
        }
    }
}
