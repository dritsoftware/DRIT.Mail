namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Contacts;

    [TestClass]
    public class MapiContactHomeAddressTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiContact _mapiContact;

        private MapiContactHomeAddress _mapiContactHomeAddress;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiContact = new MapiContact(this._propertyStorage, this._propertyStorage);
            this._mapiContactHomeAddress = new MapiContactHomeAddress(this._mapiContact);
        }

        [TestMethod]
        public void Test()
        {
            this._mapiContact.HomeAddress = "TestHomeAddress";
            Assert.AreEqual("TestHomeAddress", this._mapiContactHomeAddress.CompleteAddress);

            this._mapiContactHomeAddress.City = "TestHomeAddressCity";
            Assert.AreEqual("TestHomeAddressCity", this._mapiContactHomeAddress.City);
            Assert.AreEqual("TestHomeAddressCity", this._mapiContact.HomeAddressCity);

            this._mapiContactHomeAddress.Country = "TestHomeAddressCountry";
            Assert.AreEqual("TestHomeAddressCountry", this._mapiContactHomeAddress.Country);
            Assert.AreEqual("TestHomeAddressCountry", this._mapiContact.HomeAddressCountry);

            this._mapiContactHomeAddress.CountryCode = "TestHomeAddressCountryCode";
            Assert.AreEqual("TestHomeAddressCountryCode", this._mapiContactHomeAddress.CountryCode);
            Assert.AreEqual("TestHomeAddressCountryCode", this._mapiContact.HomeAddressCountryCode);

            this._mapiContactHomeAddress.PostalCode = "TestHomeAddressPostalCode";
            Assert.AreEqual("TestHomeAddressPostalCode", this._mapiContactHomeAddress.PostalCode);
            Assert.AreEqual("TestHomeAddressPostalCode", this._mapiContact.HomeAddressPostalCode);

            this._mapiContactHomeAddress.PostOfficeBox = "TestHomeAddressPostOfficeBox";
            Assert.AreEqual("TestHomeAddressPostOfficeBox", this._mapiContactHomeAddress.PostOfficeBox);
            Assert.AreEqual("TestHomeAddressPostOfficeBox", this._mapiContact.HomeAddressPostOfficeBox);

            this._mapiContactHomeAddress.StateOrProvince = "TestHomeAddressStateOrProvince";
            Assert.AreEqual("TestHomeAddressStateOrProvince", this._mapiContactHomeAddress.StateOrProvince);
            Assert.AreEqual("TestHomeAddressStateOrProvince", this._mapiContact.HomeAddressStateOrProvince);

            this._mapiContactHomeAddress.Street = "TestHomeAddressStreet";
            Assert.AreEqual("TestHomeAddressStreet", this._mapiContactHomeAddress.Street);
            Assert.AreEqual("TestHomeAddressStreet", this._mapiContact.HomeAddressStreet);
        }
    }
}
