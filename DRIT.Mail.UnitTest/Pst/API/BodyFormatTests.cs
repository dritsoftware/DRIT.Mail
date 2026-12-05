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
        public void Html_SetTrue_IsNotAlsoPlainTextOrRichText()
        {
            this._message.BodyFormat.Html = true;

            Assert.IsFalse(this._message.BodyFormat.PlainText);
            Assert.IsFalse(this._message.BodyFormat.RichTextFormat);
            Assert.IsFalse(this._message.BodyFormat.ClearSigned);
            Assert.IsFalse(this._message.BodyFormat.Undefined);
            Assert.AreEqual(3, this._mapiMessage.NativeBody, "HTML is the value 3 of PidTagNativeBody");
        }

        [TestMethod]
        public void BodyFormat_OfAMessageWithoutNativeBody_IsUndefined()
        {
            var message = new Message(new MapiMessage(new StubMapiPropertyReaderWriter(), new StubMapiPropertyReaderWriter()));

            Assert.IsTrue(message.BodyFormat.Undefined);
            Assert.IsFalse(message.BodyFormat.PlainText);
        }

        [TestMethod]
        public void BodyFormat_SetAndReadBack_DoesNotTouchTheBodyText()
        {
            this._mapiMessage.Body = "the text";

            this._message.BodyFormat.RichTextFormat = true;

            Assert.AreEqual("the text", this._mapiMessage.Body);
            Assert.IsTrue(this._message.BodyFormat.RichTextFormat);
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
        public void Undefined_SetTrue_GetReturnsTrue()
        {
            this._message.BodyFormat.PlainText = true;

            this._message.BodyFormat.Undefined = true;

            Assert.IsTrue(this._message.BodyFormat.Undefined);
            Assert.IsFalse(this._message.BodyFormat.PlainText);
        }

        [TestMethod]
        public void Undefined_SetFalse_KeepsTheOtherFormat()
        {
            this._message.BodyFormat.Html = true;
            this._message.BodyFormat.Undefined = false;

            Assert.IsTrue(this._message.BodyFormat.Html);
            Assert.IsFalse(this._message.BodyFormat.Undefined);
        }

        [TestMethod]
        public void PlainText_ThenRichTextFormat_LeavesTheLastOne()
        {
            // PidTagNativeBody is one value, the best format of the body, not a set of formats.
            this._message.BodyFormat.PlainText = true;
            this._message.BodyFormat.RichTextFormat = true;

            Assert.IsFalse(this._message.BodyFormat.PlainText);
            Assert.IsTrue(this._message.BodyFormat.RichTextFormat);
        }

        [TestMethod]
        public void ClearingAFormatThatIsNotTheNativeBody_DoesNotAffectTheNativeBody()
        {
            this._message.BodyFormat.PlainText = true;
            this._message.BodyFormat.Html = true;

            this._message.BodyFormat.PlainText = false;

            Assert.IsFalse(this._message.BodyFormat.PlainText);
            Assert.IsTrue(this._message.BodyFormat.Html);
        }
    }
}
