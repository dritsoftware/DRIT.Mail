namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Contacts;

    [TestClass]
    public class MapiContactAddressTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiContact _mapiContact;

        private MapiContactAddress _mapiContactAddress;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiContact = new MapiContact(this._propertyStorage, this._propertyStorage);
            this._mapiContactAddress = new MapiContactAddress(this._mapiContact);
        }

        [TestMethod]
        public void Test()
        {
            this._mapiContact.PostalAddress = "TestPostalAddress";
            Assert.AreEqual("TestPostalAddress",this._mapiContactAddress.CompleteAddress);

            this._mapiContactAddress.City = "TestLocality";
            Assert.AreEqual("TestLocality", this._mapiContactAddress.City);
            Assert.AreEqual("TestLocality", this._mapiContact.Locality);

            this._mapiContactAddress.Country = "TestCountry";
            Assert.AreEqual("TestCountry", this._mapiContactAddress.Country);
            Assert.AreEqual("TestCountry", this._mapiContact.Country);

            this._mapiContactAddress.CountryCode = "TestCountryCode";
            Assert.AreEqual("TestCountryCode", this._mapiContactAddress.CountryCode);
            Assert.AreEqual("TestCountryCode", this._mapiContact.AddressCountryCode);

            this._mapiContactAddress.PostalCode = "TestPostalCode";
            Assert.AreEqual("TestPostalCode", this._mapiContactAddress.PostalCode);
            Assert.AreEqual("TestPostalCode", this._mapiContact.PostalCode);

            this._mapiContactAddress.PostOfficeBox = "TestPostOfficeBox";
            Assert.AreEqual("TestPostOfficeBox", this._mapiContactAddress.PostOfficeBox);
            Assert.AreEqual("TestPostOfficeBox", this._mapiContact.PostOfficeBox);

            this._mapiContactAddress.StateOrProvince = "TestStateOrProvince";
            Assert.AreEqual("TestStateOrProvince", this._mapiContactAddress.StateOrProvince);
            Assert.AreEqual("TestStateOrProvince", this._mapiContact.StateOrProvince);

            this._mapiContactAddress.Street = "TestStreet";
            Assert.AreEqual("TestStreet", this._mapiContactAddress.Street);
            Assert.AreEqual("TestStreet", this._mapiContact.StreetAddress);
        }
    }
}
