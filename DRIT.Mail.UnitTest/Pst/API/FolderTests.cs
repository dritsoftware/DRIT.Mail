namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class FolderTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiFolder _mapiFolder;

        private Folder _folder;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiFolder = new MapiFolder(this._propertyStorage, this._propertyStorage);
            this._folder = new Folder(this._mapiFolder);
        }

        [TestMethod]
        public void Test()
        {
            this._folder.AssociateContentCount = 1;
            Assert.AreEqual(1,this._folder.AssociateContentCount);

            this._folder.Comment = "TestComment";
            Assert.AreEqual("TestComment", this._folder.Comment);

            this._folder.Hidden = true;
            Assert.IsTrue(this._folder.Hidden.Value);

            this._folder.Class = Class.Mail;
            Assert.AreEqual(Class.Mail,this._folder.Class);
            Assert.AreEqual(ClassConverter.NoteContainerClass,this._folder.ContainerClass);

            this._folder.ContentCount = 2;
            Assert.AreEqual(2, this._folder.ContentCount);

            this._folder.ContentUnreadCount = 3;
            Assert.AreEqual(3, this._folder.ContentUnreadCount);

            this._folder.DeletedCountTotal = 4;
            Assert.AreEqual(4, this._folder.DeletedCountTotal);

            this._folder.DisplayName = "TestDisplayName";
            Assert.AreEqual("TestDisplayName", this._folder.DisplayName);

            this._folder.FolderId = 5;
            Assert.AreEqual(5, this._folder.FolderId);

            Assert.IsNull(this._folder.Type);
            this._folder.Type = FolderType.Search;
            Assert.AreEqual(FolderType.Search, this._folder.Type);
            this._folder.Type = null;
            Assert.IsNull(this._folder.Type);

           
        }
    }
}
