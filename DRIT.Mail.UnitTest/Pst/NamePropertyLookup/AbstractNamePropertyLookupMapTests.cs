namespace DRIT.Mail.Pst.UnitTest.NamePropertyLookup
{
    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NamePropertyLookup;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AbstractNamePropertyLookupMapTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var namePropertyLookupMap = new StubNamePropertyLookupMap();
            this.AddTestPropertyIdentifiers(namePropertyLookupMap);

            namePropertyLookupMap.Write();

            var actualNamePropertyLookupMap = new StubNamePropertyLookupMap();
            actualNamePropertyLookupMap.EntryStreamValue = namePropertyLookupMap.EntryStreamValue;
            actualNamePropertyLookupMap.GuidStreamValue = namePropertyLookupMap.GuidStreamValue;
            actualNamePropertyLookupMap.StringStreamValue = namePropertyLookupMap.StringStreamValue;

            actualNamePropertyLookupMap.ReadValues();

            Assert.AreEqual((ushort)0x8000U, actualNamePropertyLookupMap.GetPropertyIdentifier(Constants.PidLidHomeAddressCountryCode,
                PropertySetIdentifier.Address));

            Assert.AreEqual((ushort)0x8001U, actualNamePropertyLookupMap.GetPropertyIdentifier(Constants.PidNameKeywords));

            Assert.AreEqual((ushort)0x8002U, actualNamePropertyLookupMap.GetPropertyIdentifier(Constants.PidLidAppointmentColor,
                PropertySetIdentifier.Appointment));
        }

        private void AddTestPropertyIdentifiers(AbstractNamePropertyLookupMap propertyLookupMap)
        {
            propertyLookupMap.CreateOrGetPropertyIdentifier(Constants.PidLidHomeAddressCountryCode,
                PropertySetIdentifier.Address);

            propertyLookupMap.CreateOrGetPropertyIdentifier(Constants.PidNameKeywords);

            propertyLookupMap.CreateOrGetPropertyIdentifier(Constants.PidLidAppointmentColor,
                PropertySetIdentifier.Appointment);
        }
    }
}
