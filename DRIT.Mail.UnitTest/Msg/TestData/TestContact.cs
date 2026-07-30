namespace DRIT.Mail.Msg.UnitTest.TestData
{
    using System;

    using DRIT.Mail.Mapi;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    public class TestContact
    {
        public static void AssertTestContact(MapiContact contact)
        {
            Assert.AreEqual("TestAccount", contact.Account);

            Assert.AreEqual("TestAssistantName", contact.Assistant);

            Assert.AreEqual(new DateTime(2010, 1, 1, 23, 00, 00), contact.Birthday);


            Assert.AreEqual("TestHomeAddressStreet\r\nTestHomeAddressPostalCode  TestHomeAddressCity  TestHomeAddressState\r\nTestHomeAddressCountry", contact.HomeAddress);
            Assert.AreEqual("TestHomeAddressCity", contact.HomeAddressCity);
            Assert.AreEqual("TestHomeAddressCountry", contact.HomeAddressCountry);
            Assert.AreEqual("TestHomeAddressPostalCode", contact.HomeAddressPostalCode);
            Assert.AreEqual("TestHomeAddressPOBox", contact.HomeAddressPostOfficeBox);
            Assert.AreEqual("TestHomeAddressState", contact.HomeAddressStateOrProvince);
            Assert.AreEqual("TestHomeAddressStreet", contact.HomeAddressStreet);

            Assert.AreEqual("TestBusinessAddressCity", contact.WorkAddressCity);
            Assert.AreEqual("TestBusinessAddressCountry", contact.WorkAddressCountry);
            Assert.AreEqual("TestBusinessAddressState", contact.WorkAddressState);
            Assert.AreEqual("TestBusinessAddressStreet", contact.WorkAddressStreet);
            Assert.AreEqual("TestBusinessAddressPOBox", contact.WorkAddressPostOfficeBox);
            Assert.AreEqual("TestBusinessAddressPostalCode", contact.WorkAddressPostalCode);

            Assert.AreEqual("TestOtherAddressStreet\r\nTestHomeAddressPostalCode  TestHomeAddressCity  TestHomeAddressState\r\nTestHomeAddressCountry", contact.OtherAddress);
            Assert.AreEqual("TestHomeAddressCity", contact.OtherAddressCity);
            Assert.AreEqual("TestHomeAddressCountry", contact.OtherAddressCountry);
            Assert.AreEqual("TestHomeAddressPostalCode", contact.OtherAddressPostalCode);
            Assert.AreEqual("TestHomeAddressPOBox", contact.OtherAddressPostOfficeBox);
            Assert.AreEqual("TestHomeAddressState", contact.OtherAddressStateOrProvince);
            Assert.AreEqual("TestOtherAddressStreet", contact.OtherAddressStreet);

            Assert.AreEqual("11-111-111", contact.AssistantTelephoneNumber);
            Assert.AreEqual("11-111-112", contact.BusinessTelephoneNumber);
            Assert.AreEqual("11-111-113", contact.Business2TelephoneNumber);
            Assert.AreEqual("11-111-114", contact.CallbackTelephoneNumber);
            Assert.AreEqual("11-111-115", contact.CarTelephoneNumber);
            Assert.AreEqual("11-111-116", contact.CompanyMainTelephoneNumber);
            Assert.AreEqual("11-111-117", contact.HomeTelephoneNumber);
            Assert.AreEqual("11-111-118", contact.Home2TelephoneNumber);
            Assert.AreEqual("11-111-119", contact.MobileTelephoneNumber);
            Assert.AreEqual("11-111-120", contact.OtherTelephoneNumber);
            Assert.AreEqual("11-111-121", contact.PagerTelephoneNumber);
            Assert.AreEqual("11-111-122", contact.PrimaryTelephoneNumber);
            Assert.AreEqual("11-111-123", contact.RadioTelephoneNumber);
            Assert.AreEqual("11-111-124", contact.TelecommunicationsDeviceForDeafTelephoneNumber);
            Assert.AreEqual("22-222-222", contact.BusinessFaxNumber);
            Assert.AreEqual("22-222-223", contact.HomeFaxNumber);
            Assert.AreEqual("22-222-224", contact.PrimaryFaxNumber);

            Assert.AreEqual("33-333-333", contact.IsdnNumber);

            Assert.AreEqual("44444", contact.TelexNumber);

            Assert.AreEqual(2, contact.ChildrensNames.Length);
            Assert.AreEqual("Child1", contact.ChildrensNames[0]);
            Assert.AreEqual("Child2", contact.ChildrensNames[1]);


            Assert.AreEqual("TestCompany", contact.CompanyName);
            Assert.AreEqual("TestComputerNetowrkName", contact.ComputerNetworkName);
            Assert.AreEqual("TestCustomerID", contact.CustomerId);
            Assert.AreEqual("TestDepartment", contact.DepartmentName);
            Assert.AreEqual("Mr.", contact.DisplayNamePrefix);

            Assert.AreEqual("SMTP", contact.Email1AddressType);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr. (email@email.com)", contact.Email1DisplayName);
            Assert.AreEqual("email@email.com", contact.Email1EmailAddress);
            Assert.AreEqual("email@email.com", contact.Email1OriginalDisplayName);

            Assert.AreEqual("SMTP", contact.Email2AddressType);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr. (email2@email.com)", contact.Email2DisplayName);
            Assert.AreEqual("email2@email.com", contact.Email2EmailAddress);
            Assert.AreEqual("email2@email.com", contact.Email2OriginalDisplayName);

            Assert.AreEqual("SMTP", contact.Email3AddressType);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr. (email3@email.com)", contact.Email3DisplayName);
            Assert.AreEqual("email3@email.com", contact.Email3EmailAddress);
            Assert.AreEqual("email3@email.com", contact.Email3OriginalDisplayName);

            Assert.AreEqual("FAX", contact.Fax1AddressType);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@22-222-224", contact.Fax1EmailAddress);
            //Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@+1 22-222-224", contact.Fax1EmailAddress);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr.", contact.Fax1OriginalDisplayName);

            Assert.AreEqual("FAX", contact.Fax2AddressType);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@22-222-222", contact.Fax2EmailAddress);
            //Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@+1 22-222-222", contact.Fax2EmailAddress);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr.", contact.Fax2OriginalDisplayName);

            Assert.AreEqual("FAX", contact.Fax3AddressType);
            //Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@+1 22-222-223", contact.Fax3EmailAddress);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@22-222-223", contact.Fax3EmailAddress);
            Assert.AreEqual("TestFirst TestMiddle TestLast Jr.", contact.Fax3OriginalDisplayName);

            Assert.AreEqual("TestLast, TestFirst TestMiddle", contact.FileUnder);
            Assert.AreEqual("http://TestInternetFreeBusyAddress", contact.FreeBusyLocation);
            Assert.AreEqual("TestFTPSite", contact.FtpSite);
            Assert.AreEqual("Jr.", contact.Generation);
            Assert.AreEqual("TestFirst", contact.GivenName);
            Assert.AreEqual("TestGovernmentIDNumber", contact.GovernmentIdNumber);
            Assert.AreEqual("TestHobby", contact.Hobbies);

            Assert.AreEqual("TestPersonalHomePage", contact.PersonalHomePage);
            Assert.AreEqual("TestWebPage", contact.BusinessHomePage);
            Assert.AreEqual("TestWebPage", contact.Html);

            Assert.AreEqual("T.T.T.", contact.Initials);
            Assert.AreEqual("TestIMAddress", contact.InstantMessagingAddress);

            Assert.IsNull(contact.Keywords);
            Assert.AreEqual("TestLanguage", contact.Language);
            Assert.AreEqual("TestLocation", contact.Location);
            Assert.AreEqual("TestManagersName", contact.ManagerName);
            Assert.AreEqual("TestMiddle", contact.MiddleName);

            Assert.AreEqual("TestNickname", contact.Nickname);

            Assert.AreEqual("TestOfficeLocation", contact.OfficeLocation);
            Assert.AreEqual("TestOrganizationalIDNumber", contact.OrganizationalIdNumber);

            Assert.AreEqual("TestReferredBy", contact.ReferredByName);
            Assert.AreEqual("TestProfession", contact.Profession);

            Assert.AreEqual("TestSpouse", contact.SpouseName);
            Assert.AreEqual("TestLast", contact.Surname);

            Assert.AreEqual("TestJobTitle", contact.Title);
        }

        public static void SetTestProperties(MapiContact contact)
        {
            contact.Account = "TestAccount";
            contact.Assistant = "TestAssistantName";

            contact.Birthday = new DateTime(2010, 1, 1, 23, 00, 00);

            contact.HomeAddress =
                "TestHomeAddressStreet\r\nTestHomeAddressPostalCode  TestHomeAddressCity  TestHomeAddressState\r\nTestHomeAddressCountry";
            contact.HomeAddressCity = "TestHomeAddressCity";
            contact.HomeAddressCountry = "TestHomeAddressCountry";
            contact.HomeAddressPostalCode = "TestHomeAddressPostalCode";
            contact.HomeAddressPostOfficeBox = "TestHomeAddressPOBox";
            contact.HomeAddressStateOrProvince = "TestHomeAddressState";
            contact.HomeAddressStreet = "TestHomeAddressStreet";

            contact.WorkAddressCity = "TestBusinessAddressCity";
            contact.WorkAddressCountry = "TestBusinessAddressCountry";
            contact.WorkAddressState = "TestBusinessAddressState";
            contact.WorkAddressStreet = "TestBusinessAddressStreet";
            contact.WorkAddressPostOfficeBox = "TestBusinessAddressPOBox";
            contact.WorkAddressPostalCode = "TestBusinessAddressPostalCode";

            contact.OtherAddress =
                "TestOtherAddressStreet\r\nTestHomeAddressPostalCode  TestHomeAddressCity  TestHomeAddressState\r\nTestHomeAddressCountry";
            contact.OtherAddressCity = "TestHomeAddressCity";
            contact.OtherAddressCountry = "TestHomeAddressCountry";
            contact.OtherAddressPostalCode = "TestHomeAddressPostalCode";
            contact.OtherAddressPostOfficeBox = "TestHomeAddressPOBox";
            contact.OtherAddressStateOrProvince = "TestHomeAddressState";
            contact.OtherAddressStreet = "TestOtherAddressStreet";

            contact.AssistantTelephoneNumber = "11-111-111";
            contact.BusinessTelephoneNumber = "11-111-112";
            contact.Business2TelephoneNumber = "11-111-113";
            contact.CallbackTelephoneNumber = "11-111-114";
            contact.CarTelephoneNumber = "11-111-115";
            contact.CompanyMainTelephoneNumber = "11-111-116";
            contact.HomeTelephoneNumber = "11-111-117";
            contact.Home2TelephoneNumber = "11-111-118";
            contact.MobileTelephoneNumber = "11-111-119";
            contact.OtherTelephoneNumber = "11-111-120";
            contact.PagerTelephoneNumber = "11-111-121";
            contact.PrimaryTelephoneNumber = "11-111-122";
            contact.RadioTelephoneNumber = "11-111-123";
            contact.TelecommunicationsDeviceForDeafTelephoneNumber = "11-111-124";
            contact.BusinessFaxNumber = "22-222-222";
            contact.HomeFaxNumber = "22-222-223";
            contact.PrimaryFaxNumber = "22-222-224";

            contact.IsdnNumber = "33-333-333";
            contact.TelexNumber = "44444";

            contact.ChildrensNames = new string[]{"Child1","Child2"};
            contact.CompanyName = "TestCompany";
            contact.ComputerNetworkName = "TestComputerNetowrkName";
            contact.CustomerId = "TestCustomerID";
            contact.DepartmentName = "TestDepartment";
            contact.DisplayNamePrefix = "Mr.";

            contact.Email1AddressType = "SMTP";
            contact.Email1DisplayName = "TestFirst TestMiddle TestLast Jr. (email@email.com)";
            contact.Email1EmailAddress = "email@email.com";
            contact.Email1OriginalDisplayName = "email@email.com";


            contact.Email2AddressType = "SMTP";
            contact.Email2DisplayName = "TestFirst TestMiddle TestLast Jr. (email2@email.com)";
            contact.Email2EmailAddress = "email2@email.com";
            contact.Email2OriginalDisplayName = "email2@email.com";

            contact.Email3AddressType = "SMTP";
            contact.Email3DisplayName = "TestFirst TestMiddle TestLast Jr. (email3@email.com)";
            contact.Email3EmailAddress = "email3@email.com";
            contact.Email3OriginalDisplayName = "email3@email.com";

            contact.Fax1AddressType = "FAX";
            contact.Fax1EmailAddress = "TestFirst TestMiddle TestLast Jr.@22-222-224";
            //Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@+1 22-222-224", contact.Fax1EmailAddress);
            contact.Fax1OriginalDisplayName = "TestFirst TestMiddle TestLast Jr.";

            contact.Fax2AddressType = "FAX";
            contact.Fax2EmailAddress = "TestFirst TestMiddle TestLast Jr.@22-222-222";
            //Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@+1 22-222-222", contact.Fax2EmailAddress);
            contact.Fax2OriginalDisplayName = "TestFirst TestMiddle TestLast Jr.";

            contact.Fax3AddressType = "FAX";
            //Assert.AreEqual("TestFirst TestMiddle TestLast Jr.@+1 22-222-223", contact.Fax3EmailAddress);
            contact.Fax3EmailAddress = "TestFirst TestMiddle TestLast Jr.@22-222-223";
            contact.Fax3OriginalDisplayName = "TestFirst TestMiddle TestLast Jr.";

            contact.FileUnder = "TestLast, TestFirst TestMiddle";
            contact.FreeBusyLocation = "http://TestInternetFreeBusyAddress";
            contact.FtpSite = "TestFTPSite";
            contact.Generation = "Jr.";
            contact.GivenName = "TestFirst";
            contact.GovernmentIdNumber = "TestGovernmentIDNumber";
            contact.Hobbies = "TestHobby";

            contact.PersonalHomePage = "TestPersonalHomePage";
            contact.BusinessHomePage = "TestWebPage";
            contact.Html = "TestWebPage";

            contact.Initials = "T.T.T.";
            contact.InstantMessagingAddress = "TestIMAddress";

            //Assert.IsTrue(string.IsNullOrEmpty(contact.Keyword));
            contact.Language = "TestLanguage";
            contact.Location = "TestLocation";
            contact.ManagerName = "TestManagersName";
            contact.MiddleName = "TestMiddle";

            contact.Nickname = "TestNickname";

            contact.OfficeLocation = "TestOfficeLocation";
            contact.OrganizationalIdNumber = "TestOrganizationalIDNumber";

            contact.ReferredByName = "TestReferredBy";
            contact.Profession = "TestProfession";

            contact.SpouseName = "TestSpouse";
            contact.Surname = "TestLast";

            contact.Title = "TestJobTitle";
        }
    }
}
