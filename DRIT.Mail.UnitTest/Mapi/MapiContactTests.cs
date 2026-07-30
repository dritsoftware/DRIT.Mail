namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiContactTests
    {
        private MapiContact _mapiContact;

        [TestInitialize]
        public void TestInitialize()
        {
            
            this._mapiContact = new MapiContact();
        }

        [TestMethod]
        public void ContactNameProperties()
        {
            this._mapiContact.Nickname = "Sam";
            Assert.AreEqual("Sam", this._mapiContact.Nickname);

            this._mapiContact.Generation = "Jr.";
            Assert.AreEqual("Jr.", this._mapiContact.Generation);

            this._mapiContact.DisplayNamePrefix = "Mrs.";
            Assert.AreEqual("Mrs.", this._mapiContact.DisplayNamePrefix);

            this._mapiContact.Surname = "Smith";
            Assert.AreEqual("Smith", this._mapiContact.Surname);

            this._mapiContact.MiddleName = "TestMiddleName";
            Assert.AreEqual("TestMiddleName", this._mapiContact.MiddleName);

            this._mapiContact.GivenName = "TestGivenName";
            Assert.AreEqual("TestGivenName", this._mapiContact.GivenName);

            this._mapiContact.Initials = "TestInitials";
            Assert.AreEqual("TestInitials", this._mapiContact.Initials);

            this._mapiContact.DisplayName = "TestDisplayName";
            Assert.AreEqual("TestDisplayName", this._mapiContact.DisplayName);

            this._mapiContact.YomiFirstName = "TestYomiFirstName";
            Assert.AreEqual("TestYomiFirstName", this._mapiContact.YomiFirstName);

            this._mapiContact.YomiLastName = "TestYomiFirstName";
            Assert.AreEqual("TestYomiFirstName", this._mapiContact.YomiLastName);

            this._mapiContact.FileUnder = "TestFileUnder";
            Assert.AreEqual("TestFileUnder", this._mapiContact.FileUnder);

            this._mapiContact.FileUnderId = 1;
            Assert.AreEqual(1, this._mapiContact.FileUnderId);

            this._mapiContact.FileUnderList = new int[] { 1, 2 };
            Assert.AreEqual(1, this._mapiContact.FileUnderId);

        }

        [TestMethod]
        public void ElectronicAddressProperties()
        {
            this._mapiContact.Email1DisplayName = "TestEmail1DisplayName";
            Assert.AreEqual("TestEmail1DisplayName", this._mapiContact.Email1DisplayName);
            this._mapiContact.Email1AddressType = "TestEmail1AddressType";
            Assert.AreEqual("TestEmail1AddressType", this._mapiContact.Email1AddressType);
            this._mapiContact.Email1EmailAddress = "TestEmail1EmailAddress";
            Assert.AreEqual("TestEmail1EmailAddress", this._mapiContact.Email1EmailAddress);
            this._mapiContact.Email1OriginalDisplayName = "TestEmail1OriginalDisplayName";
            Assert.AreEqual("TestEmail1OriginalDisplayName", this._mapiContact.Email1OriginalDisplayName);
            this._mapiContact.Email1OriginalEntryId = new byte[]{1,2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiContact.Email1OriginalEntryId);

            this._mapiContact.Email2DisplayName = "TestEmail2DisplayName";
            Assert.AreEqual("TestEmail2DisplayName", this._mapiContact.Email2DisplayName);
            this._mapiContact.Email2AddressType = "TestEmail2AddressType";
            Assert.AreEqual("TestEmail2AddressType", this._mapiContact.Email2AddressType);
            this._mapiContact.Email2EmailAddress = "TestEmail2EmailAddress";
            Assert.AreEqual("TestEmail2EmailAddress", this._mapiContact.Email2EmailAddress);
            this._mapiContact.Email2OriginalDisplayName = "TestEmail2OriginalDisplayName";
            Assert.AreEqual("TestEmail2OriginalDisplayName", this._mapiContact.Email2OriginalDisplayName);
            this._mapiContact.Email2OriginalEntryId = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiContact.Email2OriginalEntryId);

            this._mapiContact.Email3DisplayName = "TestEmail3DisplayName";
            Assert.AreEqual("TestEmail3DisplayName", this._mapiContact.Email3DisplayName);
            this._mapiContact.Email3AddressType = "TestEmail3AddressType";
            Assert.AreEqual("TestEmail3AddressType", this._mapiContact.Email3AddressType);
            this._mapiContact.Email3EmailAddress = "TestEmail3EmailAddress";
            Assert.AreEqual("TestEmail3EmailAddress", this._mapiContact.Email3EmailAddress);
            this._mapiContact.Email3OriginalDisplayName = "TestEmail3OriginalDisplayName";
            Assert.AreEqual("TestEmail3OriginalDisplayName", this._mapiContact.Email3OriginalDisplayName);
            this._mapiContact.Email3OriginalEntryId = new byte[] { 5, 6 };
            CollectionAssert.AreEqual(new byte[] { 5, 6 }, this._mapiContact.Email3OriginalEntryId);

            this._mapiContact.PrimaryFaxNumber = "TestPrimaryFaxNumber";
            Assert.AreEqual("TestPrimaryFaxNumber", this._mapiContact.PrimaryFaxNumber);
            this._mapiContact.BusinessFaxNumber = "TestBusinessFaxNumber";
            Assert.AreEqual("TestBusinessFaxNumber", this._mapiContact.BusinessFaxNumber);
            this._mapiContact.HomeFaxNumber = "TestOtherFaxNumber";
            Assert.AreEqual("TestOtherFaxNumber", this._mapiContact.HomeFaxNumber);
            this._mapiContact.Fax1AddressType = "TestFax1AddressType";
            Assert.AreEqual("TestFax1AddressType", this._mapiContact.Fax1AddressType);
            this._mapiContact.Fax2AddressType = "TestFax2AddressType";
            Assert.AreEqual("TestFax2AddressType", this._mapiContact.Fax2AddressType);
            this._mapiContact.Fax3AddressType = "TestFax3AddressType";
            Assert.AreEqual("TestFax3AddressType", this._mapiContact.Fax3AddressType);
            this._mapiContact.Fax1EmailAddress = "TestFax1EmailAddress";
            Assert.AreEqual("TestFax1EmailAddress", this._mapiContact.Fax1EmailAddress);
            this._mapiContact.Fax2EmailAddress = "TestFax2EmailAddress";
            Assert.AreEqual("TestFax2EmailAddress", this._mapiContact.Fax2EmailAddress);
            this._mapiContact.Fax3EmailAddress = "TestFax3EmailAddress";
            Assert.AreEqual("TestFax3EmailAddress", this._mapiContact.Fax3EmailAddress);
            this._mapiContact.Fax1OriginalDisplayName = "TestFax1OriginalDisplayName";
            Assert.AreEqual("TestFax1OriginalDisplayName", this._mapiContact.Fax1OriginalDisplayName);
            this._mapiContact.Fax2OriginalDisplayName = "TestFax2OriginalDisplayName";
            Assert.AreEqual("TestFax2OriginalDisplayName", this._mapiContact.Fax2OriginalDisplayName);
            this._mapiContact.Fax3OriginalDisplayName = "TestFax3OriginalDisplayName";
            Assert.AreEqual("TestFax3OriginalDisplayName", this._mapiContact.Fax3OriginalDisplayName);

            this._mapiContact.Fax1OriginalEntryId = new byte[] { 7, 8 };
            CollectionAssert.AreEqual(new byte[] { 7, 8 }, this._mapiContact.Fax1OriginalEntryId);

            this._mapiContact.Fax2OriginalEntryId = new byte[] { 9, 10 };
            CollectionAssert.AreEqual(new byte[] { 9, 10 }, this._mapiContact.Fax2OriginalEntryId);

            this._mapiContact.Fax3OriginalEntryId = new byte[] { 11, 12 };
            CollectionAssert.AreEqual(new byte[] { 11, 12 }, this._mapiContact.Fax3OriginalEntryId);

            this._mapiContact.AddressBookProviderEmailList = new int[] { 13, 14 };
            CollectionAssert.AreEqual(new int[] { 13, 14 }, this._mapiContact.AddressBookProviderEmailList);

            this._mapiContact.AddressBookProviderArrayType = 3;
            Assert.AreEqual(3, this._mapiContact.AddressBookProviderArrayType);
        }

        [TestMethod]
        public void PhysicalAddressProperties()
        {
            this._mapiContact.HomeAddressStreet = "TestHomeAddressStreet";
            Assert.AreEqual("TestHomeAddressStreet", this._mapiContact.HomeAddressStreet);

            this._mapiContact.HomeAddressCity = "TestHomeAddressCity";
            Assert.AreEqual("TestHomeAddressCity", this._mapiContact.HomeAddressCity);

            this._mapiContact.HomeAddressStateOrProvince = "TestHomeAddressStateOrProvince";
            Assert.AreEqual("TestHomeAddressStateOrProvince", this._mapiContact.HomeAddressStateOrProvince);

            this._mapiContact.HomeAddressPostalCode = "TestHomeAddressPostalCode";
            Assert.AreEqual("TestHomeAddressPostalCode", this._mapiContact.HomeAddressPostalCode);

            this._mapiContact.HomeAddressCountry = "TestHomeAddressCountry";
            Assert.AreEqual("TestHomeAddressCountry", this._mapiContact.HomeAddressCountry);

            this._mapiContact.HomeAddressCountryCode = "TestHomeAddressCountryCode";
            Assert.AreEqual("TestHomeAddressCountryCode", this._mapiContact.HomeAddressCountryCode);

            this._mapiContact.HomeAddressPostOfficeBox = "TestHomeAddressPostOfficeBox";
            Assert.AreEqual("TestHomeAddressPostOfficeBox", this._mapiContact.HomeAddressPostOfficeBox);

            this._mapiContact.HomeAddress = "TestHomeAddress";
            Assert.AreEqual("TestHomeAddress", this._mapiContact.HomeAddress);


            this._mapiContact.WorkAddressStreet = "TestWorkAddressStreet";
            Assert.AreEqual("TestWorkAddressStreet", this._mapiContact.WorkAddressStreet);

            this._mapiContact.WorkAddressCity = "TestWorkAddressCity";
            Assert.AreEqual("TestWorkAddressCity", this._mapiContact.WorkAddressCity);

            this._mapiContact.WorkAddressState = "TestWorkAddressState";
            Assert.AreEqual("TestWorkAddressState", this._mapiContact.WorkAddressState);

            this._mapiContact.WorkAddressPostalCode = "TestWorkAddressPostalCode";
            Assert.AreEqual("TestWorkAddressPostalCode", this._mapiContact.WorkAddressPostalCode);

            this._mapiContact.WorkAddressCountry = "TestWorkAddressCountry";
            Assert.AreEqual("TestWorkAddressCountry", this._mapiContact.WorkAddressCountry);

            this._mapiContact.WorkAddressCountryCode = "TestWorkAddressCountryCode";
            Assert.AreEqual("TestWorkAddressCountryCode", this._mapiContact.WorkAddressCountryCode);

            this._mapiContact.WorkAddressPostOfficeBox = "TestWorkAddressPostOfficeBox";
            Assert.AreEqual("TestWorkAddressPostOfficeBox", this._mapiContact.WorkAddressPostOfficeBox);

            this._mapiContact.WorkAddress = "TestWorkAddress";
            Assert.AreEqual("TestWorkAddress", this._mapiContact.WorkAddress);

            this._mapiContact.OtherAddressStreet = "TestOtherAddressStreet";
            Assert.AreEqual("TestOtherAddressStreet", this._mapiContact.OtherAddressStreet);

            this._mapiContact.OtherAddressCity = "TestOtherAddressCity";
            Assert.AreEqual("TestOtherAddressCity", this._mapiContact.OtherAddressCity);

            this._mapiContact.OtherAddressStateOrProvince = "TestOtherAddressStateOrProvince";
            Assert.AreEqual("TestOtherAddressStateOrProvince", this._mapiContact.OtherAddressStateOrProvince);

            this._mapiContact.OtherAddressPostalCode = "TestOtherAddressPostalCode";
            Assert.AreEqual("TestOtherAddressPostalCode", this._mapiContact.OtherAddressPostalCode);

            this._mapiContact.OtherAddressCountry = "TestOtherAddressCountry";
            Assert.AreEqual("TestOtherAddressCountry", this._mapiContact.OtherAddressCountry);

            this._mapiContact.OtherAddressCountryCode = "TestOtherAddressCountryCode";
            Assert.AreEqual("TestOtherAddressCountryCode", this._mapiContact.OtherAddressCountryCode);

            this._mapiContact.OtherAddressPostOfficeBox = "TestOtherAddressPostOfficeBox";
            Assert.AreEqual("TestOtherAddressPostOfficeBox", this._mapiContact.OtherAddressPostOfficeBox);

            this._mapiContact.OtherAddress = "TestOtherAddress";
            Assert.AreEqual("TestOtherAddress", this._mapiContact.OtherAddress);


            this._mapiContact.StreetAddress = "TestStreetAddress";
            Assert.AreEqual("TestStreetAddress", this._mapiContact.StreetAddress);

            this._mapiContact.Locality = "TestLocality";
            Assert.AreEqual("TestLocality", this._mapiContact.Locality);

            this._mapiContact.StateOrProvince = "TestStateOrProvince";
            Assert.AreEqual("TestStateOrProvince", this._mapiContact.StateOrProvince);

            this._mapiContact.PostalCode = "TestPostalCode";
            Assert.AreEqual("TestPostalCode", this._mapiContact.PostalCode);

            this._mapiContact.Country = "TestCountry";
            Assert.AreEqual("TestCountry", this._mapiContact.Country);

            this._mapiContact.AddressCountryCode = "TestAddressCountryCode";
            Assert.AreEqual("TestAddressCountryCode", this._mapiContact.AddressCountryCode);

            this._mapiContact.PostOfficeBox = "TestPostOfficeBox";
            Assert.AreEqual("TestPostOfficeBox", this._mapiContact.PostOfficeBox);

            this._mapiContact.PostalAddress = "TestPostalAddress";
            Assert.AreEqual("TestPostalAddress", this._mapiContact.PostalAddress);

            this._mapiContact.PostalAddressId = 3;
            Assert.AreEqual(3, this._mapiContact.PostalAddressId);
        }

        [TestMethod]
        public void TelephoneProperties()
        {
            this._mapiContact.PagerTelephoneNumber = "TestPagerTelephoneNumber";
            Assert.AreEqual("TestPagerTelephoneNumber", this._mapiContact.PagerTelephoneNumber);

            this._mapiContact.CallbackTelephoneNumber = "TestCallbackTelephoneNumber";
            Assert.AreEqual("TestCallbackTelephoneNumber", this._mapiContact.CallbackTelephoneNumber);

            this._mapiContact.BusinessTelephoneNumber = "TestBusinessTelephoneNumber";
            Assert.AreEqual("TestBusinessTelephoneNumber", this._mapiContact.BusinessTelephoneNumber);

            this._mapiContact.HomeTelephoneNumber = "TestHomeTelephoneNumber";
            Assert.AreEqual("TestHomeTelephoneNumber", this._mapiContact.HomeTelephoneNumber);

            this._mapiContact.PrimaryTelephoneNumber = "TestPrimaryTelephoneNumber";
            Assert.AreEqual("TestPrimaryTelephoneNumber", this._mapiContact.PrimaryTelephoneNumber);

            this._mapiContact.Business2TelephoneNumber = "TestBusiness2TelephoneNumber";
            Assert.AreEqual("TestBusiness2TelephoneNumber", this._mapiContact.Business2TelephoneNumber);

            this._mapiContact.MobileTelephoneNumber = "TestMobileTelephoneNumber";
            Assert.AreEqual("TestMobileTelephoneNumber", this._mapiContact.MobileTelephoneNumber);

            this._mapiContact.RadioTelephoneNumber = "TestRadioTelephoneNumber";
            Assert.AreEqual("TestRadioTelephoneNumber", this._mapiContact.RadioTelephoneNumber);

            this._mapiContact.CarTelephoneNumber = "TestCarTelephoneNumber";
            Assert.AreEqual("TestCarTelephoneNumber", this._mapiContact.CarTelephoneNumber);

            this._mapiContact.OtherTelephoneNumber = "TestOtherTelephoneNumber";
            Assert.AreEqual("TestOtherTelephoneNumber", this._mapiContact.OtherTelephoneNumber);

            this._mapiContact.AssistantTelephoneNumber = "TestAssistantTelephoneNumber";
            Assert.AreEqual("TestAssistantTelephoneNumber", this._mapiContact.AssistantTelephoneNumber);

            this._mapiContact.Home2TelephoneNumber = "TestHome2TelephoneNumber";
            Assert.AreEqual("TestHome2TelephoneNumber", this._mapiContact.Home2TelephoneNumber);

            this._mapiContact.TelecommunicationsDeviceForDeafTelephoneNumber = "TestTelecommunicationsDeviceForDeafTelephoneNumber";
            Assert.AreEqual("TestTelecommunicationsDeviceForDeafTelephoneNumber", this._mapiContact.TelecommunicationsDeviceForDeafTelephoneNumber);

            this._mapiContact.CompanyMainTelephoneNumber = "TestCompanyMainTelephoneNumber";
            Assert.AreEqual("TestCompanyMainTelephoneNumber", this._mapiContact.CompanyMainTelephoneNumber);

            this._mapiContact.TelexNumber = "TestTelexNumber";
            Assert.AreEqual("TestTelexNumber", this._mapiContact.TelexNumber);

            this._mapiContact.IsdnNumber = "TestIsdnNumber";
            Assert.AreEqual("TestIsdnNumber", this._mapiContact.IsdnNumber);
        }

        [TestMethod]
        public void EventProperties()
        {
            this._mapiContact.Birthday = new DateTime(2010,1,2);
            Assert.AreEqual(new DateTime(2010, 1, 2),this._mapiContact.Birthday);

            this._mapiContact.BirthdayLocal = new DateTime(2010, 1, 3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiContact.BirthdayLocal);

            this._mapiContact.BirthdayEventEntryId = new byte[]{1,2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiContact.BirthdayEventEntryId);

            this._mapiContact.WeddingAnniversary = new DateTime(2010, 1, 4);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._mapiContact.WeddingAnniversary);

            this._mapiContact.WeddingAnniversaryLocal = new DateTime(2010, 1, 5);
            Assert.AreEqual(new DateTime(2010, 1, 5), this._mapiContact.WeddingAnniversaryLocal);

            this._mapiContact.AnniversaryEventEntryId = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiContact.AnniversaryEventEntryId);
        }

        [TestMethod]
        public void ProfessionalProperties()
        {
            this._mapiContact.Title = "TestTitle";
            Assert.AreEqual("TestTitle",this._mapiContact.Title);

            this._mapiContact.CompanyName = "TestCompanyName";
            Assert.AreEqual("TestCompanyName", this._mapiContact.CompanyName);

            this._mapiContact.DepartmentName = "TestDepartmentName";
            Assert.AreEqual("TestDepartmentName", this._mapiContact.DepartmentName);

            this._mapiContact.Department = "TestDepartment";
            Assert.AreEqual("TestDepartment", this._mapiContact.Department);

            this._mapiContact.OfficeLocation = "TestOfficeLocation";
            Assert.AreEqual("TestOfficeLocation", this._mapiContact.OfficeLocation);

            this._mapiContact.ManagerName = "TestManagerName";
            Assert.AreEqual("TestManagerName", this._mapiContact.ManagerName);

            this._mapiContact.Assistant = "TestAssistant";
            Assert.AreEqual("TestAssistant", this._mapiContact.Assistant);

            this._mapiContact.YomiCompanyName = "TestYomiCompanyName";
            Assert.AreEqual("TestYomiCompanyName", this._mapiContact.YomiCompanyName);

            this._mapiContact.Profession = "TestProfession";
            Assert.AreEqual("TestProfession", this._mapiContact.Profession);
        }

        [TestMethod]
        public void OtherContactProperties()
        {
            this._mapiContact.ReferenceEntryId = new byte[] { 1, 2 };
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiContact.ReferenceEntryId);

            this._mapiContact.Hobbies = "TestHobbies";
            Assert.AreEqual("TestHobbies", this._mapiContact.Hobbies);

            this._mapiContact.SpouseName = "TestSpouseName";
            Assert.AreEqual("TestSpouseName", this._mapiContact.SpouseName);

            this._mapiContact.Language = "TestLanguage";
            Assert.AreEqual("TestLanguage", this._mapiContact.Language);

            this._mapiContact.Location = "TestLocation";
            Assert.AreEqual("TestLocation", this._mapiContact.Location);

            this._mapiContact.InstantMessagingAddress = "TestInstantMessagingAddress";
            Assert.AreEqual("TestInstantMessagingAddress", this._mapiContact.InstantMessagingAddress);

            this._mapiContact.OrganizationalIdNumber = "TestOrganizationalIdNumber";
            Assert.AreEqual("TestOrganizationalIdNumber", this._mapiContact.OrganizationalIdNumber);

            this._mapiContact.CustomerId = "TestCustomerId";
            Assert.AreEqual("TestCustomerId", this._mapiContact.CustomerId);

            this._mapiContact.GovernmentIdNumber = "TestGovernmentIdNumber";
            Assert.AreEqual("TestGovernmentIdNumber", this._mapiContact.GovernmentIdNumber);

            this._mapiContact.FreeBusyLocation = "TestFreeBusyLocation";
            Assert.AreEqual("TestFreeBusyLocation", this._mapiContact.FreeBusyLocation);

            this._mapiContact.Account = "TestAccount";
            Assert.AreEqual("TestAccount", this._mapiContact.Account);

            this._mapiContact.Html = "TestHtml";
            Assert.AreEqual("TestHtml", this._mapiContact.Html);

            this._mapiContact.PersonalHomePage = "TestPersonalHomePage";
            Assert.AreEqual("TestPersonalHomePage", this._mapiContact.PersonalHomePage);

            this._mapiContact.BusinessHomePage = "TestBusinessHomePage";
            Assert.AreEqual("TestBusinessHomePage", this._mapiContact.BusinessHomePage);

            this._mapiContact.FtpSite = "TestFtpSite";
            Assert.AreEqual("TestFtpSite", this._mapiContact.FtpSite);

            this._mapiContact.ComputerNetworkName = "TestComputerNetworkName";
            Assert.AreEqual("TestComputerNetworkName", this._mapiContact.ComputerNetworkName);

            this._mapiContact.ChildrensNames = new string[]{"TestChild1","TestChild2"};
            CollectionAssert.AreEqual(new string[] { "TestChild1", "TestChild2" }, this._mapiContact.ChildrensNames);

            this._mapiContact.ContactCharacterSet = 3;
            Assert.AreEqual(3, this._mapiContact.ContactCharacterSet);

            this._mapiContact.AutoLog = true;
            Assert.IsTrue(this._mapiContact.AutoLog.Value);

            this._mapiContact.Gender = 1;
            Assert.AreEqual(1, this._mapiContact.Gender.Value);

            this._mapiContact.ReferredByName = "TestReferredByName";
            Assert.AreEqual("TestReferredByName", this._mapiContact.ReferredByName);

            this._mapiContact.ContactItemData = new int[] { 3, 4 };
            CollectionAssert.AreEqual(new int[] { 3, 4 }, this._mapiContact.ContactItemData);

            var userX509CertificateValue = new byte[2][];
            userX509CertificateValue[0] = new byte[] { 3, 4 };
            userX509CertificateValue[1] = new byte[] { 1, 2 };

            this._mapiContact.UserX509Certificate = userX509CertificateValue;
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiContact.UserX509Certificate[1]);

            this._mapiContact.Billing = "TestBilling";
            Assert.AreEqual("TestBilling", this._mapiContact.Billing);
        }

        [TestMethod]
        public void BusinessCardProperties()
        {
            this._mapiContact.BusinessCardDisplayDefinition = new byte[] { 1, 2 };
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiContact.BusinessCardDisplayDefinition);

            this._mapiContact.BusinessCardCardPicture = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiContact.BusinessCardCardPicture);

            this._mapiContact.ContactUserField1 = "TestContactUserField1";
            Assert.AreEqual("TestContactUserField1", this._mapiContact.ContactUserField1);

            this._mapiContact.ContactUserField2 = "TestContactUserField2";
            Assert.AreEqual("TestContactUserField2", this._mapiContact.ContactUserField2);

            this._mapiContact.ContactUserField3 = "TestContactUserField3";
            Assert.AreEqual("TestContactUserField3", this._mapiContact.ContactUserField3);

            this._mapiContact.ContactUserField4 = "TestContactUserField4";
            Assert.AreEqual("TestContactUserField4", this._mapiContact.ContactUserField4);
        }
    }
}
