namespace DRIT.Mail.Rfc.VCard.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.VCard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class VCardBuilderTests
    {
        [TestMethod]
        public void BuildSimpleVCard()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("John Doe")
                .Name("Doe", "John")
                .Email("john@example.com")
                .Build();

            Assert.AreEqual(VCardVersion.V30, card.Version);
            Assert.AreEqual("John Doe", card.FormattedName);
            Assert.IsNotNull(card.Name);
            Assert.AreEqual("Doe", card.Name!.FamilyName);
            Assert.AreEqual("John", card.Name.GivenName);
            Assert.AreEqual(1, card.Emails.Count);
            Assert.AreEqual("john@example.com", card.Emails[0].Address);
        }

        [TestMethod]
        public void BuildWithAddress()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Address(a => a
                    .Street("123 Main St")
                    .Locality("Springfield")
                    .Region("IL")
                    .PostalCode("62701")
                    .Types(VCardAddressType.Home)
                    .Preferred())
                .Build();

            Assert.AreEqual(1, card.Addresses.Count);
            var addr = card.Addresses[0];
            Assert.AreEqual("123 Main St", addr.Street);
            Assert.AreEqual("Springfield", addr.Locality);
            Assert.IsTrue(addr.IsPreferred);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(addr.Types), VCardAddressType.Home);
        }

        [TestMethod]
        public void BuildWithMultiplePhoneNumbers()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .PhoneNumber("+1-555-1111", VCardPhoneType.Home)
                .PhoneNumber("+1-555-2222", VCardPhoneType.Work, VCardPhoneType.Voice)
                .PhoneNumber("+1-555-3333", VCardPhoneType.Cell)
                .Build();

            Assert.AreEqual(3, card.PhoneNumbers.Count);
            Assert.AreEqual("+1-555-1111", card.PhoneNumbers[0].Number);
            Assert.AreEqual("+1-555-3333", card.PhoneNumbers[2].Number);
        }

        [TestMethod]
        public void BuildWithExtendedProperties()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .ExtendedProperty("X-MS-SPOUSE", "Jane")
                .ExtendedProperty("X-MS-MANAGER", "Bob Smith")
                .Build();

            Assert.AreEqual(2, card.ExtendedProperties.Count);
            Assert.AreEqual("X-MS-SPOUSE", card.ExtendedProperties[0].Name);
            Assert.AreEqual("Jane", card.ExtendedProperties[0].Value);
            Assert.AreEqual("X-MS-MANAGER", card.ExtendedProperties[1].Name);
            Assert.AreEqual("Bob Smith", card.ExtendedProperties[1].Value);
        }

        [TestMethod]
        public void BuildRoundTripsThroughWriterAndReader()
        {
            var original = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("John Doe")
                .Name("Doe", "John", "Q", "Mr.", "Jr.")
                .Organization("Example Corp")
                .Title("Engineer")
                .PhoneNumber("+1-555-1234", VCardPhoneType.Work)
                .Email("john@example.com", VCardEmailType.Internet)
                .Url("http://example.com")
                .Note("A note\nwith newline")
                .Categories("work", "friends")
                .Birthday(new DateTime(1985, 6, 15))
                .ExtendedProperty("X-MS-SPOUSE", "Jane")
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = VCard.Load(ms);

            Assert.IsNotNull(reparsed);
            Assert.AreEqual(original.Version, reparsed!.Version);
            Assert.AreEqual(original.FormattedName, reparsed.FormattedName);
            Assert.AreEqual(original.Name!.FamilyName, reparsed.Name!.FamilyName);
            Assert.AreEqual(original.Name.GivenName, reparsed.Name.GivenName);
            Assert.AreEqual(original.Name.AdditionalNames, reparsed.Name.AdditionalNames);
            Assert.AreEqual(original.Name.HonorificPrefixes, reparsed.Name.HonorificPrefixes);
            Assert.AreEqual(original.Name.HonorificSuffixes, reparsed.Name.HonorificSuffixes);
            Assert.AreEqual(original.Organization, reparsed.Organization);
            Assert.AreEqual(original.Title, reparsed.Title);
            Assert.AreEqual(1, reparsed.PhoneNumbers.Count);
            Assert.AreEqual("+1-555-1234", reparsed.PhoneNumbers[0].Number);
            Assert.AreEqual(1, reparsed.Emails.Count);
            Assert.AreEqual("john@example.com", reparsed.Emails[0].Address);
            Assert.AreEqual("http://example.com", reparsed.Url);
            Assert.AreEqual("A note\nwith newline", reparsed.Note);
            Assert.AreEqual(2, reparsed.Categories.Count);
            Assert.IsTrue(reparsed.Birthday.HasValue);
            Assert.AreEqual(1985, reparsed.Birthday!.Value.Year);
            Assert.AreEqual(1, reparsed.ExtendedProperties.Count);
            Assert.AreEqual("X-MS-SPOUSE", reparsed.ExtendedProperties[0].Name);
            Assert.AreEqual("Jane", reparsed.ExtendedProperties[0].Value);
        }

        [TestMethod]
        public void BuildRoundTripsAddressWithAllFields()
        {
            var original = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Address(a => a
                    .PostOfficeBox("PO Box 1")
                    .ExtendedAddress("Suite 2")
                    .Street("123 Main St")
                    .Locality("Springfield")
                    .Region("IL")
                    .PostalCode("62701")
                    .Country("USA")
                    .Types(VCardAddressType.Work, VCardAddressType.Postal)
                    .Preferred())
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = VCard.Load(ms);

            Assert.AreEqual(1, reparsed!.Addresses.Count);
            var addr = reparsed.Addresses[0];
            Assert.AreEqual("PO Box 1", addr.PostOfficeBox);
            Assert.AreEqual("Suite 2", addr.ExtendedAddress);
            Assert.AreEqual("123 Main St", addr.Street);
            Assert.AreEqual("Springfield", addr.Locality);
            Assert.AreEqual("IL", addr.Region);
            Assert.AreEqual("62701", addr.PostalCode);
            Assert.AreEqual("USA", addr.Country);
            Assert.IsTrue(addr.IsPreferred);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(addr.Types), VCardAddressType.Work);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(addr.Types), VCardAddressType.Postal);
        }

        [TestMethod]
        public void BuildRoundTripsPhoto()
        {
            byte[] photoBytes = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x01, 0x02, 0x03 };
            var original = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Photo(photoBytes, "image/png")
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = VCard.Load(ms);

            Assert.IsNotNull(reparsed!.Photo);
            CollectionAssert.AreEqual(photoBytes, reparsed.Photo!);
            Assert.AreEqual("image/png", reparsed.PhotoMediaType);
        }

        [TestMethod]
        public void BuildRoundTripsGeo()
        {
            var original = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Geo(37.386013, -122.082932)
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = VCard.Load(ms);

            Assert.IsNotNull(reparsed!.Geo);
            Assert.AreEqual(37.386013, reparsed.Geo!.Latitude, 0.000001);
            Assert.AreEqual(-122.082932, reparsed.Geo.Longitude, 0.000001);
        }

        [TestMethod]
        public void BuildRoundTripsClassification()
        {
            var original = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Classification(VCardClassification.Private)
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = VCard.Load(ms);

            Assert.AreEqual(VCardClassification.Private, reparsed!.Classification);
        }

        [TestMethod]
        public void BuildRoundTripsRevision()
        {
            var original = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Revision(new DateTimeOffset(2026, 7, 18, 14, 30, 0, TimeSpan.Zero))
                .Build();

            using var ms = new MemoryStream();
            original.Write(ms);
            ms.Position = 0;
            var reparsed = VCard.Load(ms);

            Assert.IsTrue(reparsed!.Revision.HasValue);
            Assert.AreEqual(2026, reparsed.Revision!.Value.UtcDateTime.Year);
            Assert.AreEqual(7, reparsed.Revision.Value.UtcDateTime.Month);
            Assert.AreEqual(18, reparsed.Revision.Value.UtcDateTime.Day);
            Assert.AreEqual(14, reparsed.Revision.Value.UtcDateTime.Hour);
            Assert.AreEqual(30, reparsed.Revision.Value.UtcDateTime.Minute);
        }

        [TestMethod]
        public void BuildRoundTripsMultipleVCards()
        {
            var card1 = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("First Contact")
                .Email("first@example.com")
                .Build();

            var card2 = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Second Contact")
                .Email("second@example.com")
                .Build();

            using var ms = new MemoryStream();
            card1.Write(ms);
            card2.Write(ms);
            ms.Position = 0;
            var cards = VCard.LoadAll(ms);

            Assert.AreEqual(2, cards.Count);
            Assert.AreEqual("First Contact", cards[0].FormattedName);
            Assert.AreEqual("Second Contact", cards[1].FormattedName);
            Assert.AreEqual("first@example.com", cards[0].Emails[0].Address);
            Assert.AreEqual("second@example.com", cards[1].Emails[0].Address);
        }
    }
}