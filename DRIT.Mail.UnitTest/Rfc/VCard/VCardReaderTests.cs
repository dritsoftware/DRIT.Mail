namespace DRIT.Mail.Rfc.VCard.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.VCard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class VCardReaderTests
    {
        [TestMethod]
        public void ParseSimpleVCard30()
        {
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:3.0\r\n" +
                         "FN:John Doe\r\n" +
                         "N:Doe;John;Quincy;Mr.;Jr.\r\n" +
                         "ORG:Example Corp\r\n" +
                         "TITLE:Engineer\r\n" +
                         "TEL;TYPE=work:+1-555-1234\r\n" +
                         "EMAIL;TYPE=internet:john@example.com\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.IsNotNull(card);
            Assert.AreEqual(VCardVersion.V30, card!.Version);
            Assert.AreEqual("John Doe", card.FormattedName);
            Assert.IsNotNull(card.Name);
            Assert.AreEqual("Doe", card.Name!.FamilyName);
            Assert.AreEqual("John", card.Name.GivenName);
            Assert.AreEqual("Quincy", card.Name.AdditionalNames);
            Assert.AreEqual("Mr.", card.Name.HonorificPrefixes);
            Assert.AreEqual("Jr.", card.Name.HonorificSuffixes);
            Assert.AreEqual("Example Corp", card.Organization);
            Assert.AreEqual("Engineer", card.Title);
            Assert.AreEqual(1, card.PhoneNumbers.Count);
            Assert.AreEqual("+1-555-1234", card.PhoneNumbers[0].Number);
            Assert.AreEqual(1, card.PhoneNumbers[0].Types.Count);
            Assert.AreEqual(VCardPhoneType.Work, card.PhoneNumbers[0].Types[0]);
            Assert.AreEqual(1, card.Emails.Count);
            Assert.AreEqual("john@example.com", card.Emails[0].Address);
        }

        [TestMethod]
        public void ParseVCard40()
        {
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:4.0\r\n" +
                         "FN:Jane Smith\r\n" +
                         "TEL;TYPE=cell,pref:+1-555-9876\r\n" +
                         "EMAIL;TYPE=work:jane@example.com\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual(VCardVersion.V40, card!.Version);
            Assert.AreEqual("Jane Smith", card.FormattedName);
            Assert.AreEqual(1, card.PhoneNumbers.Count);
            Assert.IsTrue(card.PhoneNumbers[0].IsPreferred);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(card.PhoneNumbers[0].Types), VCardPhoneType.Cell);
        }

        [TestMethod]
        public void ParseVCard21BareTypes()
        {
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:2.1\r\n" +
                         "FN:Bob\r\n" +
                         "TEL;WORK;VOICE:+1-555-1111\r\n" +
                         "EMAIL;INTERNET:bob@example.com\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual(VCardVersion.V21, card!.Version);
            Assert.AreEqual(1, card.PhoneNumbers.Count);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(card.PhoneNumbers[0].Types), VCardPhoneType.Work);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(card.PhoneNumbers[0].Types), VCardPhoneType.Voice);
            Assert.AreEqual(1, card.Emails.Count);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(card.Emails[0].Types), VCardEmailType.Internet);
        }

        [TestMethod]
        public void ParseAddress()
        {
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:3.0\r\n" +
                         "FN:Test\r\n" +
                         "ADR;TYPE=work:PO Box 1;Suite 2;123 Main St;Springfield;IL;62701;USA\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual(1, card!.Addresses.Count);
            var addr = card.Addresses[0];
            Assert.AreEqual("PO Box 1", addr.PostOfficeBox);
            Assert.AreEqual("Suite 2", addr.ExtendedAddress);
            Assert.AreEqual("123 Main St", addr.Street);
            Assert.AreEqual("Springfield", addr.Locality);
            Assert.AreEqual("IL", addr.Region);
            Assert.AreEqual("62701", addr.PostalCode);
            Assert.AreEqual("USA", addr.Country);
            CollectionAssert.Contains(System.Linq.Enumerable.ToList(addr.Types), VCardAddressType.Work);
        }

        [TestMethod]
        public void ParseEscapedText()
        {
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:3.0\r\n" +
                         "FN:John\\, Jr.\r\n" +
                         "NOTE:Line one\\nLine two\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual("John, Jr.", card!.FormattedName);
            Assert.AreEqual("Line one\nLine two", card.Note);
        }

        [TestMethod]
        public void ParseMultipleVCards()
        {
            string vcf = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:First\r\nEND:VCARD\r\n" +
                         "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Second\r\nEND:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var cards = VCard.LoadAll(ms);

            Assert.AreEqual(2, cards.Count);
            Assert.AreEqual("First", cards[0].FormattedName);
            Assert.AreEqual("Second", cards[1].FormattedName);
        }

        [TestMethod]
        public void ParseFoldedLongLine()
        {
            string longNote = "This is a very long note that exceeds the 75 octet folding limit and must be unfolded on read.";
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:3.0\r\n" +
                         "FN:Test\r\n" +
                         "NOTE:" + longNote.Substring(0, 60) + "\r\n " + longNote.Substring(60) + "\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual(longNote, card!.Note);
        }

        [TestMethod]
        public void ParsePhotoBase64VCard30()
        {
            byte[] photoBytes = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            string base64 = Convert.ToBase64String(photoBytes);
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:3.0\r\n" +
                         "FN:Test\r\n" +
                         "PHOTO;ENCODING=base64;TYPE=JPEG:" + base64 + "\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.IsNotNull(card!.Photo);
            CollectionAssert.AreEqual(photoBytes, card.Photo!);
            Assert.AreEqual("image/jpeg", card.PhotoMediaType);
        }

        [TestMethod]
        public void ParsePhotoDataUriVCard40()
        {
            byte[] photoBytes = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            string base64 = Convert.ToBase64String(photoBytes);
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:4.0\r\n" +
                         "FN:Test\r\n" +
                         "PHOTO;MEDIATYPE=image/png:data:image/png;base64," + base64 + "\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.IsNotNull(card!.Photo);
            CollectionAssert.AreEqual(photoBytes, card.Photo!);
            Assert.AreEqual("image/png", card.PhotoMediaType);
        }

        [TestMethod]
        public void ParseBirthday()
        {
            string vcf = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Test\r\nBDAY:1985-06-15\r\nEND:VCARD\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.IsTrue(card!.Birthday.HasValue);
            Assert.AreEqual(1985, card.Birthday!.Value.Year);
            Assert.AreEqual(6, card.Birthday.Value.Month);
            Assert.AreEqual(15, card.Birthday.Value.Day);
        }

        [TestMethod]
        public void ParseExtendedProperties()
        {
            string vcf = "BEGIN:VCARD\r\n" +
                         "VERSION:3.0\r\n" +
                         "FN:Test\r\n" +
                         "X-MS-SPOUSE:Jane\r\n" +
                         "X-MS-ANNIVERSARY:2010-09-22\r\n" +
                         "END:VCARD\r\n";

            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual(2, card!.ExtendedProperties.Count);
            Assert.AreEqual("X-MS-SPOUSE", card.ExtendedProperties[0].Name);
            Assert.AreEqual("Jane", card.ExtendedProperties[0].Value);
            Assert.AreEqual("X-MS-ANNIVERSARY", card.ExtendedProperties[1].Name);
        }

        [TestMethod]
        public void ParseGeo()
        {
            string vcf = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Test\r\nGEO:37.386013;-122.082932\r\nEND:VCARD\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.IsNotNull(card!.Geo);
            Assert.AreEqual(37.386013, card.Geo!.Latitude, 0.000001);
            Assert.AreEqual(-122.082932, card.Geo.Longitude, 0.000001);
        }

        [TestMethod]
        public void ParseClassification()
        {
            string vcf = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Test\r\nCLASS:PRIVATE\r\nEND:VCARD\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual(VCardClassification.Private, card!.Classification);
        }

        [TestMethod]
        public void ParseRevision()
        {
            string vcf = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Test\r\nREV:20260718T143000Z\r\nEND:VCARD\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.IsTrue(card!.Revision.HasValue);
            Assert.AreEqual(2026, card.Revision!.Value.UtcDateTime.Year);
            Assert.AreEqual(7, card.Revision.Value.UtcDateTime.Month);
            Assert.AreEqual(18, card.Revision.Value.UtcDateTime.Day);
        }

        [TestMethod]
        public void ParseCategories()
        {
            string vcf = "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Test\r\nCATEGORIES:work,friends\r\nEND:VCARD\r\n";
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(vcf));
            var card = VCard.Load(ms);

            Assert.AreEqual(2, card!.Categories.Count);
            Assert.AreEqual("work", card.Categories[0]);
            Assert.AreEqual("friends", card.Categories[1]);
        }

        [TestMethod]
        public void ParseEmptyStreamReturnsEmptyList()
        {
            using var ms = new MemoryStream();
            var cards = VCard.LoadAll(ms);
            Assert.AreEqual(0, cards.Count);
        }
    }
}