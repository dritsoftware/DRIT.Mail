namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Messages;

    [TestClass]
    public class RecipientTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiRecipient _mapiRecipient;

        private Recipient _recipient;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiRecipient = new MapiRecipient(this._propertyStorage);
            this._recipient = new Recipient(this._mapiRecipient);
        }

        [TestMethod]
        public void Test()
        {
            Assert.IsNull(this._recipient.Type);
            this._recipient.Type = RecipientType.BccRecipient;
            Assert.AreEqual(RecipientType.BccRecipient,this._recipient.Type);
            this._recipient.Type = null;
            Assert.IsNull(this._recipient.Type);

            this._recipient.DisplayName = "TestDisplayName";
            Assert.AreEqual("TestDisplayName", this._recipient.DisplayName);

            this._recipient.AddressType = "TestAddressType";
            Assert.AreEqual("TestAddressType", this._recipient.AddressType);

            this._recipient.EmailAddress = "TestEmailAddress";
            Assert.AreEqual("TestEmailAddress", this._recipient.EmailAddress);

            Assert.AreEqual("TESTADDRESSTYPE:TESTEMAILADDRESS\0", this._recipient.SearchKey);
        }
    }
}
