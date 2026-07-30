namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ContactTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiContact _mapiContact;

        private Contact _contact;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiContact = new MapiContact(this._propertyStorage, this._propertyStorage);
            this._contact = new Contact(this._mapiContact);
        }

        [TestMethod]
        public void FileUnder()
        {
            this._mapiContact.DisplayName = "TestDisplayName";
            this._mapiContact.Generation = "TestGeneration";
            this._mapiContact.GivenName = "TestGivenName";
            this._mapiContact.MiddleName = "TestMiddleName";
            this._mapiContact.Surname = "TestSurname";
            this._mapiContact.CompanyName = "TestCompanyName";

            this._mapiContact.FileUnderId = 0x00000000;
            Assert.AreEqual(string.Empty, this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00003001;
            Assert.AreEqual("TestDisplayName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00003A06;
            Assert.AreEqual("TestGivenName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00003A11;
            Assert.AreEqual("TestSurname", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00003A16;
            Assert.AreEqual("TestCompanyName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008017;
            Assert.AreEqual("TestSurname, TestGivenName TestMiddleName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008018;
            Assert.AreEqual("TestCompanyName\r\nTestSurname, TestGivenName TestMiddleName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008019;
            Assert.AreEqual("TestSurname, TestGivenName TestMiddleName\r\nTestCompanyName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008030;
            Assert.AreEqual("TestSurnameTestGivenName TestMiddleName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008031;
            Assert.AreEqual("TestSurname TestGivenName TestMiddleName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008032;
            Assert.AreEqual("TestCompanyName\r\nTestSurnameTestGivenName TestMiddleName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008033;
            Assert.AreEqual("TestCompanyName\r\nTestSurname TestGivenName TestMiddleName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008034;
            Assert.AreEqual("TestSurnameTestGivenName TestMiddleName\r\nTestCompanyName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008035;
            Assert.AreEqual("TestSurname TestGivenName TestMiddleName\r\nTestCompanyName", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008036;
            Assert.AreEqual("TestSurname TestGivenName TestMiddleName TestGeneration", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008037;
            Assert.AreEqual("TestGivenName TestMiddleName TestSurname TestGeneration", this._contact.FileUnder);

            this._mapiContact.FileUnderId = 0x00008038;
            Assert.AreEqual("TestSurnameTestGivenName TestMiddleName TestGeneration", this._contact.FileUnder);
        }

        [TestMethod]
        public void HomeAddress_Get_ReturnsNonNull()
        {
            Assert.IsNotNull(this._contact.HomeAddress);
        }

        [TestMethod]
        public void HomeAddress_City_Set_Get_RoundTrip()
        {
            this._contact.HomeAddress.City = "Budapest";

            Assert.AreEqual("Budapest", this._contact.HomeAddress.City);
        }

        [TestMethod]
        public void HomeAddress_Country_Set_Get_RoundTrip()
        {
            this._contact.HomeAddress.Country = "Hungary";

            Assert.AreEqual("Hungary", this._contact.HomeAddress.Country);
        }

        [TestMethod]
        public void WorkAddress_Get_ReturnsNonNull()
        {
            Assert.IsNotNull(this._contact.WorkAddress);
        }

        [TestMethod]
        public void WorkAddress_City_Set_Get_RoundTrip()
        {
            this._contact.WorkAddress.City = "London";

            Assert.AreEqual("London", this._contact.WorkAddress.City);
        }

        [TestMethod]
        public void OtherAddress_Get_ReturnsNonNull()
        {
            Assert.IsNotNull(this._contact.OtherAddress);
        }

        [TestMethod]
        public void OtherAddress_City_Set_Get_RoundTrip()
        {
            this._contact.OtherAddress.City = "Paris";

            Assert.AreEqual("Paris", this._contact.OtherAddress.City);
        }

        [TestMethod]
        public void BillingInformation_Set_Get_RoundTrip()
        {
            this._contact.BillingInformation = "Project-001";

            Assert.AreEqual("Project-001", this._contact.BillingInformation);
        }
    }
}
