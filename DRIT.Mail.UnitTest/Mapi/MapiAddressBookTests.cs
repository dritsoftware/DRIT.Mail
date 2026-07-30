namespace DRIT.Mail.Mapi.UnitTest
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiAddressBookTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiAddressBook _mapiAddressBook;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiAddressBook = new MapiAddressBook(this._propertyStorage, this._propertyStorage);
            
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiAddressBook.DisplayName = "TestDisplayName";
            Assert.AreEqual("TestDisplayName", this._mapiAddressBook.DisplayName);

            this._mapiAddressBook.EntryId = new byte[]{1,2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiAddressBook.EntryId);

            this._mapiAddressBook.Templateid = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiAddressBook.Templateid);

            this._mapiAddressBook.RecordKey = new byte[] { 5, 6 };
            CollectionAssert.AreEqual(new byte[] { 5, 6 }, this._mapiAddressBook.RecordKey);

            this._mapiAddressBook.SearchKey = new byte[] { 7, 8 };
            CollectionAssert.AreEqual(new byte[] { 7, 8 }, this._mapiAddressBook.SearchKey);

            this._mapiAddressBook.InstanceKey = new byte[] { 9, 10 };
            CollectionAssert.AreEqual(new byte[] { 9, 10 }, this._mapiAddressBook.InstanceKey);

            this._mapiAddressBook.AddressBookDisplayNamePrintable = "TestAddressBookDisplayNamePrintable";
            Assert.AreEqual("TestAddressBookDisplayNamePrintable", this._mapiAddressBook.AddressBookDisplayNamePrintable);

            this._mapiAddressBook.TransmittableDisplayName = "TestTransmittableDisplayName";
            Assert.AreEqual("TestTransmittableDisplayName", this._mapiAddressBook.TransmittableDisplayName);

            this._mapiAddressBook.AddressBookPhoneticDisplayName = "TestAddressBookPhoneticDisplayName";
            Assert.AreEqual("TestAddressBookPhoneticDisplayName", this._mapiAddressBook.AddressBookPhoneticDisplayName);

            this._mapiAddressBook.ObjectType = 1;
            Assert.AreEqual(1, this._mapiAddressBook.ObjectType);

            this._mapiAddressBook.DisplayType = 2;
            Assert.AreEqual(2, this._mapiAddressBook.DisplayType);

            this._mapiAddressBook.DisplayTypeEx = 3;
            Assert.AreEqual(3, this._mapiAddressBook.DisplayTypeEx);

            this._mapiAddressBook.AddressType = "TestAddressType";
            Assert.AreEqual("TestAddressType", this._mapiAddressBook.AddressType);

            this._mapiAddressBook.EmailAddress = "TestEmailAddress";
            Assert.AreEqual("TestEmailAddress", this._mapiAddressBook.EmailAddress);

            this._mapiAddressBook.AddressBookObjectDistinguishedName = "TestAddressBookObjectDistinguishedName";
            Assert.AreEqual("TestAddressBookObjectDistinguishedName", this._mapiAddressBook.AddressBookObjectDistinguishedName);

            this._mapiAddressBook.SendRichInfo = true;
            Assert.AreEqual(true, this._mapiAddressBook.SendRichInfo);

            this._mapiAddressBook.SendInternetEncoding = 4;
            Assert.AreEqual(4, this._mapiAddressBook.SendInternetEncoding);

            this._mapiAddressBook.Account = "TestAccount";
            Assert.AreEqual("TestAccount", this._mapiAddressBook.Account);

            this._mapiAddressBook.SmtpAddress = "TestSmtpAddress";
            Assert.AreEqual("TestSmtpAddress", this._mapiAddressBook.SmtpAddress);

            this._mapiAddressBook.AddressBookTargetAddress = "TestAddressBookTargetAddress";
            Assert.AreEqual("TestAddressBookTargetAddress", this._mapiAddressBook.AddressBookTargetAddress);

            this._mapiAddressBook.AddressBookProxyAddresses = new string[] { "TestAddressBookProxyAddresses1", "TestAddressBookProxyAddresses2" };
            CollectionAssert.AreEqual(new string[] { "TestAddressBookProxyAddresses1", "TestAddressBookProxyAddresses2" }, this._mapiAddressBook.AddressBookProxyAddresses);

            this._mapiAddressBook.AddressBookSeniorityIndex = 5;
            Assert.AreEqual(5, this._mapiAddressBook.AddressBookSeniorityIndex);

            this._mapiAddressBook.AddressBookObjectGuid = new byte[] { 11, 12 };
            CollectionAssert.AreEqual(new byte[] { 11, 12 }, this._mapiAddressBook.AddressBookObjectGuid);

            this._mapiAddressBook.AddressBookSenderHintTranslations = new string[] { "TestAddressBookSenderHintTranslations1", "TestAddressBookSenderHintTranslations2" };
            CollectionAssert.AreEqual(new string[] { "TestAddressBookSenderHintTranslations1", "TestAddressBookSenderHintTranslations2" }, this._mapiAddressBook.AddressBookSenderHintTranslations);

            this._mapiAddressBook.AddressBookDeliveryContentLength = 6;
            Assert.AreEqual(6, this._mapiAddressBook.AddressBookDeliveryContentLength);

            this._mapiAddressBook.AddressBookModerationEnabled = true;
            Assert.AreEqual(true, this._mapiAddressBook.AddressBookModerationEnabled);

            this._mapiAddressBook.AddressBookDistributionListMemberCount = 7;
            Assert.AreEqual(7, this._mapiAddressBook.AddressBookDistributionListMemberCount);

            this._mapiAddressBook.AddressBookDistributionListExternalMemberCount = 8;
            Assert.AreEqual(8, this._mapiAddressBook.AddressBookDistributionListExternalMemberCount);

            this._mapiAddressBook.Comment = "TestComment";
            Assert.AreEqual("TestComment", this._mapiAddressBook.Comment);

            this._mapiAddressBook.MappingSignature = new byte[] { 13, 14 };
            CollectionAssert.AreEqual(new byte[] { 13, 14 }, this._mapiAddressBook.MappingSignature);

            this._mapiAddressBook.InitialDetailsPane = 9;
            Assert.AreEqual(9, this._mapiAddressBook.InitialDetailsPane);

            this._mapiAddressBook.AddressBookDisplayTypeExtended = 10;
            Assert.AreEqual(10, this._mapiAddressBook.AddressBookDisplayTypeExtended);

            this._mapiAddressBook.Surname = "TestSurname";
            Assert.AreEqual("TestSurname", this._mapiAddressBook.Surname);

            this._mapiAddressBook.GivenName = "TestGivenName";
            Assert.AreEqual("TestGivenName", this._mapiAddressBook.GivenName);

            this._mapiAddressBook.Initials = "TestInitials";
            Assert.AreEqual("TestInitials", this._mapiAddressBook.Initials);

            this._mapiAddressBook.Title = "TestTitle";
            Assert.AreEqual("TestTitle", this._mapiAddressBook.Title);

            this._mapiAddressBook.OfficeLocation = "TestOfficeLocation";
            Assert.AreEqual("TestOfficeLocation", this._mapiAddressBook.OfficeLocation);

            this._mapiAddressBook.DepartmentName = "TestDepartmentName";
            Assert.AreEqual("TestDepartmentName", this._mapiAddressBook.DepartmentName);

            this._mapiAddressBook.CompanyName = "TestCompanyName";
            Assert.AreEqual("TestCompanyName", this._mapiAddressBook.CompanyName);

            this._mapiAddressBook.Assistant = "TestAssistant";
            Assert.AreEqual("TestAssistant", this._mapiAddressBook.Assistant);

            this._mapiAddressBook.AddressBookManagerDistinguishedName = "TestAddressBookManagerDistinguishedName";
            Assert.AreEqual("TestAddressBookManagerDistinguishedName", this._mapiAddressBook.AddressBookManagerDistinguishedName);

            this._mapiAddressBook.AddressBookPhoneticGivenName = "TestAddressBookPhoneticGivenName";
            Assert.AreEqual("TestAddressBookPhoneticGivenName", this._mapiAddressBook.AddressBookPhoneticGivenName);

            this._mapiAddressBook.AddressBookPhoneticSurname = "TestAddressBookPhoneticSurname";
            Assert.AreEqual("TestAddressBookPhoneticSurname", this._mapiAddressBook.AddressBookPhoneticSurname);

            this._mapiAddressBook.AddressBookPhoneticCompanyName = "TestAddressBookPhoneticCompanyName";
            Assert.AreEqual("TestAddressBookPhoneticCompanyName", this._mapiAddressBook.AddressBookPhoneticCompanyName);

            this._mapiAddressBook.AddressBookPhoneticDepartmentName = "TestAddressBookPhoneticDepartmentName";
            Assert.AreEqual("TestAddressBookPhoneticDepartmentName", this._mapiAddressBook.AddressBookPhoneticDepartmentName);

            this._mapiAddressBook.PostOfficeBox = new string[] { "TestPostOfficeBox1", "TestPostOfficeBox2" };
            CollectionAssert.AreEqual(new string[] { "TestPostOfficeBox1", "TestPostOfficeBox2" }, this._mapiAddressBook.PostOfficeBox);

            this._mapiAddressBook.Locality = "TestLocality";
            Assert.AreEqual("TestLocality", this._mapiAddressBook.Locality);

            this._mapiAddressBook.StateOrProvince = "TestStateOrProvince";
            Assert.AreEqual("TestStateOrProvince", this._mapiAddressBook.StateOrProvince);

            this._mapiAddressBook.PostalCode = "TestPostalCode";
            Assert.AreEqual("TestPostalCode", this._mapiAddressBook.PostalCode);

            this._mapiAddressBook.Country = "TestCountry";
            Assert.AreEqual("TestCountry", this._mapiAddressBook.Country);

            this._mapiAddressBook.HomeAddressStreet = "TestHomeAddressStreet";
            Assert.AreEqual("TestHomeAddressStreet", this._mapiAddressBook.HomeAddressStreet);

            this._mapiAddressBook.BusinessTelephoneNumber = "TestBusinessTelephoneNumber";
            Assert.AreEqual("TestBusinessTelephoneNumber", this._mapiAddressBook.BusinessTelephoneNumber);

            this._mapiAddressBook.HomeTelephoneNumber = "TestHomeTelephoneNumber";
            Assert.AreEqual("TestHomeTelephoneNumber", this._mapiAddressBook.HomeTelephoneNumber);

            this._mapiAddressBook.Business2TelephoneNumber = "TestBusiness2TelephoneNumber";
            Assert.AreEqual("TestBusiness2TelephoneNumber", this._mapiAddressBook.Business2TelephoneNumber);

            this._mapiAddressBook.Business2TelephoneNumbers = new string[] { "TestBusiness2TelephoneNumber1", "TestBusiness2TelephoneNumber2" };
            CollectionAssert.AreEqual(new string[] { "TestBusiness2TelephoneNumber1", "TestBusiness2TelephoneNumber2" }, this._mapiAddressBook.Business2TelephoneNumbers);

            this._mapiAddressBook.Home2TelephoneNumber = "TestHome2TelephoneNumber";
            Assert.AreEqual("TestHome2TelephoneNumber", this._mapiAddressBook.Home2TelephoneNumber);

            this._mapiAddressBook.Home2TelephoneNumbers = new string[] { "TestHome2TelephoneNumber1", "TestHome2TelephoneNumber2" };
            CollectionAssert.AreEqual(new string[] { "TestHome2TelephoneNumber1", "TestHome2TelephoneNumber2" }, this._mapiAddressBook.Home2TelephoneNumbers);

            this._mapiAddressBook.MobileTelephoneNumber = "TestMobileTelephoneNumber";
            Assert.AreEqual("TestMobileTelephoneNumber", this._mapiAddressBook.MobileTelephoneNumber);

            this._mapiAddressBook.PagerTelephoneNumber = "TestPagerTelephoneNumber";
            Assert.AreEqual("TestPagerTelephoneNumber", this._mapiAddressBook.PagerTelephoneNumber);

            this._mapiAddressBook.PrimaryFaxNumber = "TestPrimaryFaxNumber";
            Assert.AreEqual("TestPrimaryFaxNumber", this._mapiAddressBook.PrimaryFaxNumber);

            this._mapiAddressBook.TelexNumber = "TestTelexNumber";
            Assert.AreEqual("TestTelexNumber", this._mapiAddressBook.TelexNumber);

            this._mapiAddressBook.AssistantTelephoneNumber = "TestAssistantTelephoneNumber";
            Assert.AreEqual("TestAssistantTelephoneNumber", this._mapiAddressBook.AssistantTelephoneNumber);

            this._mapiAddressBook.Keyword = "TestKeyword";
            Assert.AreEqual("TestKeyword", this._mapiAddressBook.Keyword);

            this._mapiAddressBook.MessageHandlingSystemCommonName = "TestMessageHandlingSystemCommonName";
            Assert.AreEqual("TestMessageHandlingSystemCommonName", this._mapiAddressBook.MessageHandlingSystemCommonName);

            this._mapiAddressBook.UserCertificate = new byte[]{1,2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiAddressBook.UserCertificate);

            var addressBookX509CertificateValue = new byte[2][];
            addressBookX509CertificateValue[0] = new byte[] { 1, 2 };
            addressBookX509CertificateValue[1] = new byte[] { 3, 4 };
            this._mapiAddressBook.AddressBookX509Certificate = addressBookX509CertificateValue;
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiAddressBook.AddressBookX509Certificate[0]);

            var userX509CertificateValue = new byte[2][];
            userX509CertificateValue[0] = new byte[] { 3, 4 };
            userX509CertificateValue[1] = new byte[] { 1, 2 };

            this._mapiAddressBook.UserX509Certificate = userX509CertificateValue;
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiAddressBook.UserX509Certificate[1]);

            this._mapiAddressBook.AddressBookHomeMessageDatabase = "TestAddressBookHomeMessageDatabase";
            Assert.AreEqual("TestAddressBookHomeMessageDatabase", this._mapiAddressBook.AddressBookHomeMessageDatabase);

            this._mapiAddressBook.AddressBookNetworkAddress = new string[] { "TestAddressBookNetworkAddress1", "TestAddressBookNetworkAddress2" };
            CollectionAssert.AreEqual(new string[] { "TestAddressBookNetworkAddress1", "TestAddressBookNetworkAddress2" }, this._mapiAddressBook.AddressBookNetworkAddress);

            this._mapiAddressBook.AddressBookOrganizationalUnitRootDistinguishedName = "TestAddressBookOrganizationalUnitRootDistinguishedName";
            Assert.AreEqual("TestAddressBookOrganizationalUnitRootDistinguishedName", this._mapiAddressBook.AddressBookOrganizationalUnitRootDistinguishedName);

            this._mapiAddressBook.ThumbnailPhoto = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiAddressBook.ThumbnailPhoto);

            this._mapiAddressBook.SpokenName = new byte[] { 5, 6 };
            CollectionAssert.AreEqual(new byte[] { 5, 6 }, this._mapiAddressBook.SpokenName);

            this._mapiAddressBook.OriginalDisplayName = "TestOriginalDisplayName";
            Assert.AreEqual("TestOriginalDisplayName", this._mapiAddressBook.OriginalDisplayName);
        }
    }
}
