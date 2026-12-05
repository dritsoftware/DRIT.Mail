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

        private StubNamePropertyLookupMap WrittenMap()
        {
            var written = new StubNamePropertyLookupMap();
            this.AddTestPropertyIdentifiers(written);
            written.Write();
            return written;
        }

        [TestMethod]
        public void ReadValues_WithEveryEntryStoredTwice_ReadsThemOnce()
        {
            var written = this.WrittenMap();
            var doubled = new byte[written.EntryStreamValue.Length * 2];
            written.EntryStreamValue.CopyTo(doubled, 0);
            written.EntryStreamValue.CopyTo(doubled, written.EntryStreamValue.Length);

            var map = new StubNamePropertyLookupMap
            {
                EntryStreamValue = doubled,
                GuidStreamValue = written.GuidStreamValue,
                StringStreamValue = written.StringStreamValue
            };
            map.ReadValues();

            Assert.AreEqual((ushort)0x8001U, map.GetPropertyIdentifier(Constants.PidNameKeywords));
            Assert.AreEqual((ushort)0x8002U, map.GetPropertyIdentifier(Constants.PidLidAppointmentColor, PropertySetIdentifier.Appointment));
            Assert.AreEqual((ushort)0x8003U, map.CreateOrGetPropertyIdentifier("a new name"), "the next identifier follows the existing ones");
        }

        [TestMethod]
        public void ReadValues_WithAnEntryOfAnUnknownPropertySet_SkipsIt()
        {
            var written = this.WrittenMap();
            var entries = (byte[])written.EntryStreamValue.Clone();
            // The first entry is a numeric one of the property set with the first stored GUID; point it behind the list.
            entries[4] = 0xC0;
            entries[5] = 0x00;

            var map = new StubNamePropertyLookupMap
            {
                EntryStreamValue = entries,
                GuidStreamValue = written.GuidStreamValue,
                StringStreamValue = written.StringStreamValue
            };
            map.ReadValues();

            Assert.AreEqual((ushort)0x8001U, map.GetPropertyIdentifier(Constants.PidNameKeywords));
        }

        [TestMethod]
        public void ReadValues_WithAStringStreamThatIsTooShort_SkipsTheNames()
        {
            var written = this.WrittenMap();
            var truncated = new byte[written.StringStreamValue.Length / 2];
            System.Array.Copy(written.StringStreamValue, truncated, truncated.Length);

            var map = new StubNamePropertyLookupMap
            {
                EntryStreamValue = written.EntryStreamValue,
                GuidStreamValue = written.GuidStreamValue,
                StringStreamValue = truncated
            };
            map.ReadValues();

            Assert.IsNull(map.GetPropertyIdentifier(Constants.PidNameKeywords));
            Assert.AreEqual((ushort)0x8002U, map.GetPropertyIdentifier(Constants.PidLidAppointmentColor, PropertySetIdentifier.Appointment));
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
