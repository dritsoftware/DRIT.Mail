namespace DRIT.Mail.Mapi.UnitTest
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiAttachmentTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiAttachment _mapiAttachment;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiAttachment = new MapiAttachment(this._propertyStorage);
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiAttachment.AttachSize = 1;
            Assert.AreEqual(1,this._mapiAttachment.AttachSize);

            this._mapiAttachment.AttachNumber = 2;
            Assert.AreEqual(2, this._mapiAttachment.AttachNumber);

            this._mapiAttachment.AttachDataBinary = new byte[]{1,2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiAttachment.AttachDataBinary);

            this._mapiAttachment.AttachMethod = 3;
            Assert.AreEqual(3, this._mapiAttachment.AttachMethod);

            this._mapiAttachment.AttachLongFilename = "TestLongFilename";
            Assert.AreEqual("TestLongFilename", this._mapiAttachment.AttachLongFilename);

            this._mapiAttachment.AttachFilename = "TestAttachFilename";
            Assert.AreEqual("TestAttachFilename", this._mapiAttachment.AttachFilename);

            this._mapiAttachment.AttachExtension = "TestAttachExtension";
            Assert.AreEqual("TestAttachExtension", this._mapiAttachment.AttachExtension);

            this._mapiAttachment.AttachLongPathname = "TestAttachLongPathname";
            Assert.AreEqual("TestAttachLongPathname", this._mapiAttachment.AttachLongPathname);

            this._mapiAttachment.AttachPathname = "TestAttachPathname";
            Assert.AreEqual("TestAttachPathname", this._mapiAttachment.AttachPathname);

            this._mapiAttachment.RenderingPosition = 4;
            Assert.AreEqual(4, this._mapiAttachment.RenderingPosition);

            this._mapiAttachment.AttachRendering = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiAttachment.AttachRendering);

            this._mapiAttachment.AttachTransportName = "TestAttachTransportName";
            Assert.AreEqual("TestAttachTransportName", this._mapiAttachment.AttachTransportName);

            this._mapiAttachment.AttachEncoding = new byte[] { 5, 6 };
            CollectionAssert.AreEqual(new byte[] { 5, 6 }, this._mapiAttachment.AttachEncoding);

            this._mapiAttachment.AttachAdditionalInformation = new byte[] { 7, 8 };
            CollectionAssert.AreEqual(new byte[] { 7, 8 }, this._mapiAttachment.AttachAdditionalInformation);

            this._mapiAttachment.AttachmentLinkId = 5;
            Assert.AreEqual(5, this._mapiAttachment.AttachmentLinkId);

            this._mapiAttachment.AttachmentFlags = 6;
            Assert.AreEqual(6, this._mapiAttachment.AttachmentFlags);

            this._mapiAttachment.AttachmentHidden = true;
            Assert.IsTrue(this._mapiAttachment.AttachmentHidden.Value);

            this._mapiAttachment.TextAttachmentCharset = "TestTextAttachmentCharset";
            Assert.AreEqual("TestTextAttachmentCharset", this._mapiAttachment.TextAttachmentCharset);


            this._mapiAttachment.AttachMimeTag = "TestAttachMimeTag";
            Assert.AreEqual("TestAttachMimeTag", this._mapiAttachment.AttachMimeTag);

            this._mapiAttachment.AttachContentId = "TestAttachContentId";
            Assert.AreEqual("TestAttachContentId", this._mapiAttachment.AttachContentId);

            this._mapiAttachment.AttachContentLocation = "TestAttachContentLocation";
            Assert.AreEqual("TestAttachContentLocation", this._mapiAttachment.AttachContentLocation);

            this._mapiAttachment.AttachContentBase = "TestAttachContentBase";
            Assert.AreEqual("TestAttachContentBase", this._mapiAttachment.AttachContentBase);

            this._mapiAttachment.AttachPayloadClass = "TestAttachPayloadClass";
            Assert.AreEqual("TestAttachPayloadClass", this._mapiAttachment.AttachPayloadClass);

            this._mapiAttachment.AttachPayloadProviderGuidString = "TestAttachPayloadProviderGuidString";
            Assert.AreEqual("TestAttachPayloadProviderGuidString", this._mapiAttachment.AttachPayloadProviderGuidString);

            this._mapiAttachment.AttachmentMacContentType = "TestAttachmentMacContentType";
            Assert.AreEqual("TestAttachmentMacContentType", this._mapiAttachment.AttachmentMacContentType);

            this._mapiAttachment.AttachmentMacInfo = "TestAttachmentMacInfo";
            Assert.AreEqual("TestAttachmentMacInfo", this._mapiAttachment.AttachmentMacInfo);

            this._mapiAttachment.AttachmentContactPhoto = true;
            Assert.IsTrue(this._mapiAttachment.AttachmentContactPhoto.Value);
        }
    }
}
