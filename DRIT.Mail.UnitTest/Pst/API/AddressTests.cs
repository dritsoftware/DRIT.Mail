namespace DRIT.Mail.Pst.UnitTest.API
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Contacts;

    [TestClass]
    public class AddressTests
    {
        [TestMethod]
        public void Set()
        {
            var address = new Address();
            Assert.IsNull(address.CompleteAddress); //TODO Default Complete Address?

            address.City = "TestCity";
            address.Country = "TestCountry";
            address.CountryCode = "TestCountryCode";
            address.PostalCode = "TestPostalCode";
            address.PostOfficeBox = "TestPostOfficeBox";
            address.StateOrProvince = "TestStateOrProvince";
            address.Street = "TestStreet";

            var setAddress = new Address();
            setAddress.Set(address);

            Assert.AreEqual("TestCity", address.City);
            Assert.AreEqual("TestCountry", address.Country);
            Assert.AreEqual("TestCountryCode", address.CountryCode);
            Assert.AreEqual("TestPostalCode", address.PostalCode);
            Assert.AreEqual("TestPostOfficeBox", address.PostOfficeBox);
            Assert.AreEqual("TestStateOrProvince", address.StateOrProvince);
            Assert.AreEqual("TestStreet", address.Street);
        }
    }
}
