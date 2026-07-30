namespace DRIT.Mail.Rfc.VCard.UnitTest
{
    using System;
    using System.IO;
    using System.Text;

    using DRIT.Mail.Rfc.VCard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class VCardWriterTests
    {
        [TestMethod]
        public void WriteSimpleVCard30()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("John Doe")
                .Name("Doe", "John", "Q", "Mr.", "Jr.")
                .Organization("Example Corp")
                .Title("Engineer")
                .PhoneNumber("+1-555-1234", VCardPhoneType.Work)
                .Email("john@example.com", VCardEmailType.Internet)
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.StartsWith("BEGIN:VCARD\r\n"));
            Assert.IsTrue(vcf.Contains("VERSION:3.0"));
            Assert.IsTrue(vcf.Contains("FN:John Doe"));
            Assert.IsTrue(vcf.Contains("N:Doe;John;Q;Mr.;Jr."));
            Assert.IsTrue(vcf.Contains("ORG:Example Corp"));
            Assert.IsTrue(vcf.Contains("TITLE:Engineer"));
            Assert.IsTrue(vcf.Contains("TEL;TYPE=work:+1-555-1234"));
            Assert.IsTrue(vcf.Contains("EMAIL;TYPE=internet:john@example.com"));
            Assert.IsTrue(vcf.TrimEnd().EndsWith("END:VCARD"));
        }

        [TestMethod]
        public void WriteVCard40()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V40)
                .FormattedName("Jane")
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("VERSION:4.0"));
        }

        [TestMethod]
        public void WriteEscapesSpecialCharacters()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Doe, John")
                .Note("Line one\nLine two")
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("FN:Doe\\, John"), "Expected escaped comma: " + vcf);
            Assert.IsTrue(vcf.Contains("NOTE:Line one\\nLine two"), "Expected escaped newline: " + vcf);
        }

        [TestMethod]
        public void WriteAddress()
        {
            var card = new VCardBuilder()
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
                    .Types(VCardAddressType.Work))
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("ADR;TYPE=work:PO Box 1;Suite 2;123 Main St;Springfield;IL;62701;USA"), vcf);
        }

        [TestMethod]
        public void WritePreferredPhone()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .PhoneNumber("+1-555-9876", VCardPhoneType.Cell)
                .Build();

            // Mark preferred via a fresh phone number
            var card2 = new VCard(
                VCardVersion.V30,
                "Test",
                null,
                Array.Empty<string>(),
                null,
                null,
                null,
                Array.Empty<VCardAddress>(),
                new[] { new VCardPhoneNumber("+1-555-9876", new[] { VCardPhoneType.Cell }, true) },
                Array.Empty<VCardEmail>(),
                null,
                null,
                null,
                null,
                null,
                Array.Empty<string>(),
                null,
                null,
                null,
                null,
                null,
                null,
                Array.Empty<VCardProperty>(),
                Array.Empty<VCardProperty>());

            using var ms = new MemoryStream();
            card2.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("TEL;TYPE=pref,cell:+1-555-9876"), vcf);
        }

        [TestMethod]
        public void WriteVCard21BareTypes()
        {
            var card = new VCard(
                VCardVersion.V21,
                "Test",
                null,
                Array.Empty<string>(),
                null,
                null,
                null,
                Array.Empty<VCardAddress>(),
                new[] { new VCardPhoneNumber("+1-555-1111", new[] { VCardPhoneType.Work, VCardPhoneType.Voice }, false) },
                Array.Empty<VCardEmail>(),
                null,
                null,
                null,
                null,
                null,
                Array.Empty<string>(),
                null,
                null,
                null,
                null,
                null,
                null,
                Array.Empty<VCardProperty>(),
                Array.Empty<VCardProperty>());

            using var ms = new MemoryStream();
            card.Write(ms, VCardVersion.V21);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("VERSION:2.1"));
            Assert.IsTrue(vcf.Contains("TEL;work;voice:+1-555-1111"), vcf);
        }

        [TestMethod]
        public void WritePhotoVCard30()
        {
            byte[] photoBytes = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Photo(photoBytes, "image/png")
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("PHOTO;ENCODING=base64;TYPE=PNG:"), vcf);
            Assert.IsTrue(vcf.Contains(Convert.ToBase64String(photoBytes)));
        }

        [TestMethod]
        public void WritePhotoVCard40()
        {
            byte[] photoBytes = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            var card = new VCardBuilder()
                .Version(VCardVersion.V40)
                .FormattedName("Test")
                .Photo(photoBytes, "image/png")
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("PHOTO;MEDIATYPE=image/png:data:image/png;base64,"), vcf);
        }

        [TestMethod]
        public void WriteFoldsLongLinesAt75Octets()
        {
            string longNote = "This is a very long note that definitely exceeds the 75 octet folding limit imposed by the vCard specification.";
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Note(longNote)
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            // The NOTE line should be folded: the first physical line must be at most 75 octets.
            string[] lines = vcf.Split(new[] { "\r\n" }, StringSplitOptions.None);
            int noteIndex = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith("NOTE:"))
                {
                    noteIndex = i;
                    break;
                }
            }

            Assert.IsTrue(noteIndex >= 0, "NOTE line not found");
            byte[] firstLineBytes = Encoding.UTF8.GetBytes(lines[noteIndex]);
            Assert.IsTrue(firstLineBytes.Length <= 75, "First line is " + firstLineBytes.Length + " octets");

            // There must be at least one continuation line starting with a space.
            Assert.IsTrue(noteIndex + 1 < lines.Length, "Expected a continuation line");
            Assert.AreEqual(' ', lines[noteIndex + 1][0]);
        }

        [TestMethod]
        public void WriteFoldsUtf8WithoutSplittingMultibyte()
        {
            // A note with multi-byte UTF-8 characters near the fold boundary.
            string note = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAÄÖÜ";
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Note(note)
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            byte[] bytes = ms.ToArray();

            // Reconstruct the full NOTE value by unfolding and verify it round-trips.
            string vcf = Encoding.UTF8.GetString(bytes);
            using var ms2 = new MemoryStream(bytes);
            var reparsed = VCard.Load(ms2);

            Assert.AreEqual(note, reparsed!.Note);
        }

        [TestMethod]
        public void WriteExtendedProperties()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .ExtendedProperty("X-MS-SPOUSE", "Jane")
                .ExtendedProperty("X-MS-ANNIVERSARY", "2010-09-22")
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("X-MS-SPOUSE:Jane"));
            Assert.IsTrue(vcf.Contains("X-MS-ANNIVERSARY:2010-09-22"));
        }

        [TestMethod]
        public void WriteClassification()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Classification(VCardClassification.Confidential)
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("CLASS:CONFIDENTIAL"));
        }

        [TestMethod]
        public void WriteBirthdayVCard30()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Birthday(new DateTime(1985, 6, 15))
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("BDAY:19850615"));
        }

        [TestMethod]
        public void WriteBirthdayVCard40()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V40)
                .FormattedName("Test")
                .Birthday(new DateTime(1985, 6, 15))
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("BDAY:1985-06-15"));
        }

        [TestMethod]
        public void WriteRevision()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Revision(new DateTimeOffset(2026, 7, 18, 14, 30, 0, TimeSpan.Zero))
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("REV:20260718T143000Z"));
        }

        [TestMethod]
        public void WriteGeo()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Geo(37.386013, -122.082932)
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("GEO:37.386013;-122.082932"));
        }

        [TestMethod]
        public void WriteCategories()
        {
            var card = new VCardBuilder()
                .Version(VCardVersion.V30)
                .FormattedName("Test")
                .Categories("work", "friends")
                .Build();

            using var ms = new MemoryStream();
            card.Write(ms);
            string vcf = Encoding.UTF8.GetString(ms.ToArray());

            Assert.IsTrue(vcf.Contains("CATEGORIES:work,friends"));
        }
    }
}