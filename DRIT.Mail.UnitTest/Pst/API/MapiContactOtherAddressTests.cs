namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Contacts;

    [TestClass]
    public class MapiContactOtherAddressTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiContact _mapiContact;

        private MapiContactOtherAddress _mapiContactOtherAddress;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiContact = new MapiContact(this._propertyStorage, this._propertyStorage);
            this._mapiContactOtherAddress = new MapiContactOtherAddress(this._mapiContact);
        }

        [TestMethod]
        public void Test()
        {
            this._mapiContact.OtherAddress = "TestOtherAddress";
            Assert.AreEqual("TestOtherAddress", this._mapiContactOtherAddress.CompleteAddress);

            this._mapiContactOtherAddress.City = "TestOtherAddressCity";
            Assert.AreEqual("TestOtherAddressCity", this._mapiContactOtherAddress.City);
            Assert.AreEqual("TestOtherAddressCity", this._mapiContact.OtherAddressCity);

            this._mapiContactOtherAddress.Country = "TestOtherAddressCountry";
            Assert.AreEqual("TestOtherAddressCountry", this._mapiContactOtherAddress.Country);
            Assert.AreEqual("TestOtherAddressCountry", this._mapiContact.OtherAddressCountry);

            this._mapiContactOtherAddress.CountryCode = "TestOtherAddressCountryCode";
            Assert.AreEqual("TestOtherAddressCountryCode", this._mapiContactOtherAddress.CountryCode);
            Assert.AreEqual("TestOtherAddressCountryCode", this._mapiContact.OtherAddressCountryCode);

            this._mapiContactOtherAddress.PostalCode = "TestOtherAddressPostalCode";
            Assert.AreEqual("TestOtherAddressPostalCode", this._mapiContactOtherAddress.PostalCode);
            Assert.AreEqual("TestOtherAddressPostalCode", this._mapiContact.OtherAddressPostalCode);

            this._mapiContactOtherAddress.PostOfficeBox = "TestOtherAddressPostOfficeBox";
            Assert.AreEqual("TestOtherAddressPostOfficeBox", this._mapiContactOtherAddress.PostOfficeBox);
            Assert.AreEqual("TestOtherAddressPostOfficeBox", this._mapiContact.OtherAddressPostOfficeBox);

            this._mapiContactOtherAddress.StateOrProvince = "TestOtherAddressStateOrProvince";
            Assert.AreEqual("TestOtherAddressStateOrProvince", this._mapiContactOtherAddress.StateOrProvince);
            Assert.AreEqual("TestOtherAddressStateOrProvince", this._mapiContact.OtherAddressStateOrProvince);

            this._mapiContactOtherAddress.Street = "TestOtherAddressStreet";
            Assert.AreEqual("TestOtherAddressStreet", this._mapiContactOtherAddress.Street);
            Assert.AreEqual("TestOtherAddressStreet", this._mapiContact.OtherAddressStreet);
        }
    }
}
