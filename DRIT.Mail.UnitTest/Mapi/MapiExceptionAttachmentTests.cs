namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiExceptionAttachmentTests
    {
        private MapiExceptionAttachment _mapiExceptionAttachment;

        [TestInitialize]
        public void TestInitialize()
        {

            this._mapiExceptionAttachment = new MapiExceptionAttachment();
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiExceptionAttachment.AttachmentHidden = true;
            Assert.IsTrue(this._mapiExceptionAttachment.AttachmentHidden.Value);

            this._mapiExceptionAttachment.AttachmentFlags = true;
            Assert.IsTrue(this._mapiExceptionAttachment.AttachmentFlags.Value);

            this._mapiExceptionAttachment.AttachMethod = 2;
            Assert.AreEqual(2, this._mapiExceptionAttachment.AttachMethod);

            this._mapiExceptionAttachment.ExceptionStartTime = new DateTime(2010,1,2);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiExceptionAttachment.ExceptionStartTime);

            this._mapiExceptionAttachment.ExceptionEndTime = new DateTime(2010, 1, 3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiExceptionAttachment.ExceptionEndTime);

            this._mapiExceptionAttachment.ExceptionReplaceTime = new DateTime(2010, 1, 4);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._mapiExceptionAttachment.ExceptionReplaceTime);
        }
    }
}
