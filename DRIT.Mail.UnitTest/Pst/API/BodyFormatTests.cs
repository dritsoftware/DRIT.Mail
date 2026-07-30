namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.API.Messages;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class BodyFormatTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiMessage _mapiMessage;

        private Message _message;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiMessage = new MapiMessage(this._propertyStorage, this._propertyStorage);
            this._mapiMessage.NativeBody = 0;
            this._message = new Message(this._mapiMessage);
        }

        [TestMethod]
        public void PlainText_SetTrue_GetReturnsTrue()
        {
            this._message.BodyFormat.PlainText = true;

            Assert.IsTrue(this._message.BodyFormat.PlainText);
        }

        [TestMethod]
        public void PlainText_SetFalse_GetReturnsFalse()
        {
            this._message.BodyFormat.PlainText = true;
            this._message.BodyFormat.PlainText = false;

            Assert.IsFalse(this._message.BodyFormat.PlainText);
        }

        [TestMethod]
        public void Html_SetTrue_GetReturnsTrue()
        {
            this._message.BodyFormat.Html = true;

            Assert.IsTrue(this._message.BodyFormat.Html);
        }

        [TestMethod]
        public void Html_SetFalse_GetReturnsFalse()
        {
            this._message.BodyFormat.Html = true;
            this._message.BodyFormat.Html = false;

            Assert.IsFalse(this._message.BodyFormat.Html);
        }

        [TestMethod]
        public void RichTextFormat_SetTrue_GetReturnsTrue()
        {
            this._message.BodyFormat.RichTextFormat = true;

            Assert.IsTrue(this._message.BodyFormat.RichTextFormat);
        }

        [TestMethod]
        public void RichTextFormat_SetFalse_GetReturnsFalse()
        {
            this._message.BodyFormat.RichTextFormat = true;
            this._message.BodyFormat.RichTextFormat = false;

            Assert.IsFalse(this._message.BodyFormat.RichTextFormat);
        }

        [TestMethod]
        public void ClearSigned_SetTrue_GetReturnsTrue()
        {
            this._message.BodyFormat.ClearSigned = true;

            Assert.IsTrue(this._message.BodyFormat.ClearSigned);
        }

        [TestMethod]
        public void ClearSigned_SetFalse_GetReturnsFalse()
        {
            this._message.BodyFormat.ClearSigned = true;
            this._message.BodyFormat.ClearSigned = false;

            Assert.IsFalse(this._message.BodyFormat.ClearSigned);
        }

        [TestMethod]
        public void Undefined_SetTrue_GetReturnsFalse_BecauseUndefinedIsZeroValue()
        {
            this._message.BodyFormat.Undefined = true;

            Assert.IsFalse(this._message.BodyFormat.Undefined);
        }

        [TestMethod]
        public void Undefined_SetFalse_GetReturnsFalse()
        {
            this._message.BodyFormat.Undefined = true;
            this._message.BodyFormat.Undefined = false;

            Assert.IsFalse(this._message.BodyFormat.Undefined);
        }

        [TestMethod]
        public void PlainText_And_RichTextFormat_SetIndependently()
        {
            this._message.BodyFormat.PlainText = true;
            this._message.BodyFormat.RichTextFormat = true;

            Assert.IsTrue(this._message.BodyFormat.PlainText);
            Assert.IsTrue(this._message.BodyFormat.RichTextFormat);
        }

        [TestMethod]
        public void ClearingOneFlag_DoesNotAffectOtherFlags()
        {
            this._message.BodyFormat.PlainText = true;
            this._message.BodyFormat.Html = true;

            this._message.BodyFormat.PlainText = false;

            Assert.IsFalse(this._message.BodyFormat.PlainText);
            Assert.IsTrue(this._message.BodyFormat.Html);
        }
    }
}
