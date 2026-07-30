namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiExceptionEmbeddedMessageTests
    {
        private MapiExceptionEmbeddedMessage _mapiExceptionEmbeddedMessage;

        [TestInitialize]
        public void TestInitialize()
        {

            this._mapiExceptionEmbeddedMessage = new MapiExceptionEmbeddedMessage();
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiExceptionEmbeddedMessage.MessageClass = "TestMessageClass";
            Assert.AreEqual("TestMessageClass", this._mapiExceptionEmbeddedMessage.MessageClass);

            this._mapiExceptionEmbeddedMessage.AppointmentStartWhole = new DateTime(2010, 1, 2);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiExceptionEmbeddedMessage.AppointmentStartWhole);

            this._mapiExceptionEmbeddedMessage.AppointmentEndWhole = new DateTime(2010, 1, 3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiExceptionEmbeddedMessage.AppointmentEndWhole);

            this._mapiExceptionEmbeddedMessage.ExceptionReplaceTime = new DateTime(2010, 1, 4);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._mapiExceptionEmbeddedMessage.ExceptionReplaceTime);

            this._mapiExceptionEmbeddedMessage.FExceptionalBody = true;
            Assert.IsTrue(this._mapiExceptionEmbeddedMessage.FExceptionalBody.Value);

            this._mapiExceptionEmbeddedMessage.FInvited = true;
            Assert.IsTrue(this._mapiExceptionEmbeddedMessage.FInvited.Value);
        }
    }
}
