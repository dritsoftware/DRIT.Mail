namespace DRIT.Mail.Pst.UnitTest.NamePropertyLookup
{
    using System.IO;

    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.NamePropertyLookup;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodePstNamePropertyLookupMapTests
    {
        [TestMethod]
        public void Write_Read()
        {
            using (var fileStream = new MemoryStream())
            {
                var expectedFile = PstFile.CreateBlank(fileStream);
                expectedFile.Build();
                this.AddTestPropertyIdentifiers(expectedFile.NamePropertyLookupMap);

                expectedFile.NamePropertyLookupMap.Write(fileStream);

                fileStream.Position = 0;

                var actualNamePropertyLookupMap = PstNamePropertyLookupMap.CreateForExistingNode(expectedFile.NodeDatabase);

                actualNamePropertyLookupMap.Read(expectedFile.GetDataBlockStream());

                Assert.AreEqual(
                    (ushort)0x8002U,
                    actualNamePropertyLookupMap.GetPropertyIdentifier(
                        Constants.PidLidHomeAddressCountryCode,
                        PropertySetIdentifier.Address));

                Assert.AreEqual(
                    (ushort)0x8003U,
                    actualNamePropertyLookupMap.GetPropertyIdentifier(Constants.PidNameKeywords));

                Assert.AreEqual(
                    (ushort)0x8004U,
                    actualNamePropertyLookupMap.GetPropertyIdentifier(
                        Constants.PidLidAppointmentColor,
                        PropertySetIdentifier.Appointment));
            }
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
