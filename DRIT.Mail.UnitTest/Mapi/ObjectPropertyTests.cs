namespace DRIT.Mail.Mapi.UnitTest
{
    using DRIT.Mail.Mapi.Property;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The tables of a message and of a folder are properties of the type object, not binary: the type that is written
    ///     is the one of the tag, and removing the value removes the property.
    /// </summary>
    [TestClass]
    public class ObjectPropertyTests
    {
        private static readonly byte[] Value = { 1, 2, 3, 4, 5, 6, 7, 8 };

        [TestMethod]
        public void MessageTables_AreWrittenAsObjects()
        {
            var storage = new StubMapiPropertyReaderWriter();
            var message = new MapiMessage(storage, storage);

            message.MessageRecipients = Value;
            message.MessageAttachments = Value;

            Assert.AreEqual(PropertyType.PtypObject, storage.GetPropertyType(Constants.PidTagMessageRecipients));
            Assert.AreEqual(PropertyType.PtypObject, storage.GetPropertyType(Constants.PidTagMessageAttachments));
            CollectionAssert.AreEqual(Value, message.MessageRecipients);
            CollectionAssert.AreEqual(Value, message.MessageAttachments);
        }

        [TestMethod]
        public void FolderTables_AreWrittenAsObjects()
        {
            var storage = new StubMapiPropertyReaderWriter();
            var folder = new MapiFolder(storage, storage);

            folder.ContainerHierarchy = Value;
            folder.FolderAssociatedContents = Value;

            Assert.AreEqual(PropertyType.PtypObject, storage.GetPropertyType(Constants.PidTagContainerHierarchy));
            Assert.AreEqual(PropertyType.PtypObject, storage.GetPropertyType(Constants.PidTagFolderAssociatedContents));
            CollectionAssert.AreEqual(Value, folder.ContainerHierarchy);
            CollectionAssert.AreEqual(Value, folder.FolderAssociatedContents);
        }

        [TestMethod]
        public void ATableSetToNull_IsRemoved()
        {
            var storage = new StubMapiPropertyReaderWriter();
            var message = new MapiMessage(storage, storage);
            message.MessageRecipients = Value;

            message.MessageRecipients = null;

            Assert.IsNull(message.MessageRecipients);
        }
    }
}
