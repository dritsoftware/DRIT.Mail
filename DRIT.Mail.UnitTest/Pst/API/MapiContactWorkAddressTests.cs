namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Contacts;

    [TestClass]
    public class MapiContactWorkAddressTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiContact _mapiContact;

        private MapiContactWorkAddress _mapiContactWorkAddress;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiContact = new MapiContact(this._propertyStorage, this._propertyStorage);
            this._mapiContactWorkAddress = new MapiContactWorkAddress(this._mapiContact);
        }

        [TestMethod]
        public void Test()
        {
            this._mapiContact.WorkAddress = "TestWorkAddress";
            Assert.AreEqual("TestWorkAddress", this._mapiContactWorkAddress.CompleteAddress);

            this._mapiContactWorkAddress.City = "TestWorkAddressCity";
            Assert.AreEqual("TestWorkAddressCity", this._mapiContactWorkAddress.City);
            Assert.AreEqual("TestWorkAddressCity", this._mapiContact.WorkAddressCity);

            this._mapiContactWorkAddress.Country = "TestWorkAddressCountry";
            Assert.AreEqual("TestWorkAddressCountry", this._mapiContactWorkAddress.Country);
            Assert.AreEqual("TestWorkAddressCountry", this._mapiContact.WorkAddressCountry);

            this._mapiContactWorkAddress.CountryCode = "TestWorkAddressCountryCode";
            Assert.AreEqual("TestWorkAddressCountryCode", this._mapiContactWorkAddress.CountryCode);
            Assert.AreEqual("TestWorkAddressCountryCode", this._mapiContact.WorkAddressCountryCode);

            this._mapiContactWorkAddress.PostalCode = "TestWorkAddressPostalCode";
            Assert.AreEqual("TestWorkAddressPostalCode", this._mapiContactWorkAddress.PostalCode);
            Assert.AreEqual("TestWorkAddressPostalCode", this._mapiContact.WorkAddressPostalCode);

            this._mapiContactWorkAddress.PostOfficeBox = "TestWorkAddressPostOfficeBox";
            Assert.AreEqual("TestWorkAddressPostOfficeBox", this._mapiContactWorkAddress.PostOfficeBox);
            Assert.AreEqual("TestWorkAddressPostOfficeBox", this._mapiContact.WorkAddressPostOfficeBox);

            this._mapiContactWorkAddress.StateOrProvince = "TestWorkAddressStateOrProvince";
            Assert.AreEqual("TestWorkAddressStateOrProvince", this._mapiContactWorkAddress.StateOrProvince);
            Assert.AreEqual("TestWorkAddressStateOrProvince", this._mapiContact.WorkAddressState);

            this._mapiContactWorkAddress.Street = "TestWorkAddressStreet";
            Assert.AreEqual("TestWorkAddressStreet", this._mapiContactWorkAddress.Street);
            Assert.AreEqual("TestWorkAddressStreet", this._mapiContact.WorkAddressStreet);
        }
    }
}
