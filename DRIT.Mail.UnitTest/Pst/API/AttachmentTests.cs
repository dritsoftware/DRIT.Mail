namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AttachmentTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiAttachment _mapiAttachment;

        private Attachment _attachment;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiAttachment = new MapiAttachment(this._propertyStorage);
            this._attachment = new Attachment(this._mapiAttachment);
        }

        [TestMethod]
        public void Simple_Property_Test()
        {
            this._attachment.Size = 2;
            this._attachment.Number = 3;
            this._attachment.DataBinary = new byte[] { 2, 3 };
            this._attachment.LongFilename = "TestLongFilename";
            this._attachment.Filename = "TestFilename";
            this._attachment.Extension = "TestExtension";

            Assert.AreEqual(2, this._attachment.Size);
            Assert.AreEqual(3, this._attachment.Number);
            CollectionAssert.AreEqual(new byte[] { 2, 3 },this._attachment.DataBinary);
            Assert.AreEqual("TestLongFilename", this._attachment.LongFilename);
            Assert.AreEqual("TestFilename", this._attachment.Filename);
            Assert.AreEqual("TestExtension", this._attachment.Extension);
        }

        [TestMethod]
        public void Method_Flags()
        {
            Assert.IsNull(this._attachment.Method);
            this._attachment.Method = AttachMethodValue.ByReferenceOnly;
            Assert.AreEqual(AttachMethodValue.ByReferenceOnly, this._attachment.Method);
            this._attachment.Method = null;
            Assert.IsNull(this._attachment.Method);

            Assert.IsNull(this._attachment.Flags);
            this._attachment.Flags = AttachFlagValues.InvisibleInHtml;
            Assert.AreEqual(AttachFlagValues.InvisibleInHtml, this._attachment.Flags);
            this._attachment.Flags = null;
            Assert.IsNull(this._attachment.Flags);
        }

        [TestMethod]
        public void SetTags()
        {
            this._attachment.SetTNEFTag();
            CollectionAssert.AreEqual(Attachment.TNEFTag,this._mapiAttachment.AttachTag);

            this._attachment.SetStorageTag();
            CollectionAssert.AreEqual(Attachment.StorageTag, this._mapiAttachment.AttachTag);

            this._attachment.SetMIMETag();
            CollectionAssert.AreEqual(Attachment.MIMETag, this._mapiAttachment.AttachTag);
        }

        [TestMethod]
        public void FromFile()
        {
            //TODO Shim test
        }

        [TestMethod]
        public void Save()
        {
            //TODO Shim test
        }
    }
}
