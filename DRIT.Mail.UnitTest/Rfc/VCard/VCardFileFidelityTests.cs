namespace DRIT.Mail.Rfc.VCard.UnitTest
{
    using System.IO;
    using System.Linq;
    using System.Text;

    using DRIT.Mail.Rfc.VCard;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Contact files as other programs write them: byte order mark, group prefixes, vCard 2.1
    ///     quoted-printable, structured values.
    /// </summary>
    [TestClass]
    public class VCardFileFidelityTests
    {
        private static VCard Load(string text, Encoding? encoding = null)
        {
            return VCard.Load(new MemoryStream((encoding ?? new UTF8Encoding(false)).GetBytes(text)));
        }

        [TestMethod]
        public void Load_FileWithUtf8ByteOrderMark_ReadsTheCard()
        {
            byte[] bytes = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(Encoding.UTF8.GetBytes("BEGIN:VCARD\r\nVERSION:3.0\r\nFN:Has Bom\r\nN:Bom;Has;;;\r\nEND:VCARD\r\n")).ToArray();

            VCard card = VCard.Load(new MemoryStream(bytes));

            Assert.AreEqual("Has Bom", card.FormattedName);
        }

        [TestMethod]
        public void Load_PropertiesWithAGroupPrefix_AreTheProperties()
        {
            VCard card = Load("BEGIN:VCARD\r\nVERSION:3.0\r\nFN:A B\r\nN:B;A;;;\r\nitem1.EMAIL;TYPE=INTERNET:a@example.com\r\nitem1.X-ABLabel:Other\r\nitem2.TEL:+36 1 555 0100\r\nitem3.ADR:;;1 Main St;Town;;1000;HU\r\nEND:VCARD\r\n");

            Assert.AreEqual("a@example.com", card.Emails.Single().Address);
            Assert.AreEqual("+36 1 555 0100", card.PhoneNumbers.Single().Number);
            Assert.AreEqual("Town", card.Addresses.Single().Locality);
            Assert.IsTrue(card.ExtendedProperties.Any(p => p.Name == "item1.X-ABLabel"), "the group extension property is kept");
        }

        [TestMethod]
        public void Load_QuotedPrintableValuesOfVCard21_AreDecodedWithTheCharset()
        {
            VCard card = Load(
                "BEGIN:VCARD\r\nVERSION:2.1\r\nN;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:=C3=81rv=C3=ADzt=C5=B1r=C5=91;Gy=C3=B6rgy;;;\r\n" +
                "FN;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:Gy=C3=B6rgy =C3=81rv=C3=ADzt=C5=B1r=C5=91\r\nEND:VCARD\r\n");

            Assert.AreEqual("György Árvíztűrő", card.FormattedName);
            Assert.AreEqual("Árvíztűrő", card.Name!.FamilyName);
            Assert.AreEqual("György", card.Name.GivenName);
        }

        [TestMethod]
        public void Load_QuotedPrintableWithSoftLineBreaksAndOtherCharset_IsJoinedAndDecoded()
        {
            // Latin-2: "ő" is F5; the soft line break is "=" at the end of the line
            VCard card = Load(
                "BEGIN:VCARD\r\nVERSION:2.1\r\nNOTE;CHARSET=ISO-8859-2;ENCODING=QUOTED-PRINTABLE:k=F5 first=0D=0A=\r\nsecond line\r\nEND:VCARD\r\n");

            Assert.AreEqual("kő first\nsecond line", card.Note);
        }

        [TestMethod]
        public void Load_EncodedSemicolonInAQuotedPrintableName_IsNotASeparator()
        {
            VCard card = Load("BEGIN:VCARD\r\nVERSION:2.1\r\nN;ENCODING=QUOTED-PRINTABLE:A=3BB;Given;;;\r\nEND:VCARD\r\n");

            Assert.AreEqual("A;B", card.Name!.FamilyName);
            Assert.AreEqual("Given", card.Name.GivenName);
        }

        [TestMethod]
        public void Load_Organization_KeepsTheUnitsSeparately()
        {
            VCard card = Load("BEGIN:VCARD\r\nVERSION:3.0\r\nFN:A\r\nN:A;;;;\r\nORG:Example\\; Inc.;Research;Lab 2\r\nEND:VCARD\r\n");

            Assert.AreEqual("Example; Inc.", card.Organization);
            CollectionAssert.AreEqual(new[] { "Research", "Lab 2" }, card.OrganizationalUnits.ToArray());
        }

        [TestMethod]
        public void Load_TelephoneUri_GivesTheNumber()
        {
            VCard card = Load("BEGIN:VCARD\r\nVERSION:4.0\r\nFN:A\r\nTEL;VALUE=uri;TYPE=\"work,voice\":tel:+1-555-0200\r\nEND:VCARD\r\n");

            Assert.AreEqual("+1-555-0200", card.PhoneNumbers.Single().Number);
        }

        [TestMethod]
        public void Load_QuotedParameterValueWithComma_IsOneValue()
        {
            VCard card = Load("BEGIN:VCARD\r\nVERSION:3.0\r\nFN:A\r\nN:A;;;;\r\nADR;LABEL=\"1 Main St, Town\";TYPE=home:;;1 Main St;Town;;1000;HU\r\nEND:VCARD\r\n");

            Assert.AreEqual("1 Main St, Town", card.Addresses.Single().Label);
        }

        [TestMethod]
        public void Load_FoldInTheMiddleOfAUtf8Character_GivesTheCharacter()
        {
            string text = "BEGIN:VCARD\r\nVERSION:3.0\r\nN:A;;;;\r\nFN:cafÃ\r\n © owner\r\nEND:VCARD\r\n";

            VCard card = VCard.Load(new MemoryStream(Encoding.GetEncoding(28591).GetBytes(text)));

            Assert.AreEqual("café owner", card.FormattedName);
        }
    }
}
