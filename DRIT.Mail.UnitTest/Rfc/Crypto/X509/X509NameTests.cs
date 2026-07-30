namespace DRIT.Mail.Rfc.Crypto.UnitTest.X509
{
    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.X509;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class X509NameTests
    {
        [TestMethod]
        public void Rfc4514String_CommonNameOnly()
        {
            byte[] name = WriteName("John Doe");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.AreEqual("CN=John Doe", parsed.Rfc4514String);
        }

        [TestMethod]
        public void Rfc4514String_MultipleRdns_Reversed()
        {
            byte[] name = WriteName(cn: "John Doe", org: "Example Inc", country: "US");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.AreEqual("C=US,O=Example Inc,CN=John Doe", parsed.Rfc4514String);
        }

        [TestMethod]
        public void Rdns_PreservesOrder()
        {
            byte[] name = WriteName(cn: "John Doe", org: "Example Inc");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.AreEqual(2, parsed.Rdns.Count);
            Assert.AreEqual(X509NameOids.CommonName, parsed.Rdns[0].Oid);
            Assert.AreEqual("John Doe", parsed.Rdns[0].Value);
            Assert.AreEqual(X509NameOids.Organization, parsed.Rdns[1].Oid);
            Assert.AreEqual("Example Inc", parsed.Rdns[1].Value);
        }

        [TestMethod]
        public void RawData_PreservesEncoding()
        {
            byte[] name = WriteName("John Doe");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            CollectionAssert.AreEqual(name, parsed.RawData);
        }

        [TestMethod]
        public void Rfc4514String_EscapesSpecialChars()
        {
            byte[] name = WriteName("Doe, John");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.AreEqual("CN=Doe\\, John", parsed.Rfc4514String);
        }

        [TestMethod]
        public void Rfc4514String_EscapesLeadingSpace()
        {
            byte[] name = WriteName(" John");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.AreEqual("CN=\\ John", parsed.Rfc4514String);
        }

        [TestMethod]
        public void Rfc4514String_EscapesTrailingSpace()
        {
            byte[] name = WriteName("John ");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.AreEqual("CN=John\\ ", parsed.Rfc4514String);
        }

        [TestMethod]
        public void ToString_ReturnsRfc4514String()
        {
            byte[] name = WriteName("John Doe");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.AreEqual(parsed.Rfc4514String, parsed.ToString());
        }

        [TestMethod]
        public void Rfc4514String_EmailAddress()
        {
            byte[] name = WriteNameWithEmail("John Doe", "john@example.com");
            X509Name parsed = X509CertificateReader.ReadName(new AsnReader(name));
            Assert.IsTrue(parsed.Rfc4514String.Contains("E=john@example.com"));
        }

        private static byte[] WriteName(string cn, string? org = null, string? country = null)
        {
            var writer = new AsnWriter();
            writer.WriteSequence(seq =>
            {
                seq.WriteSet(rdn =>
                {
                    rdn.WriteSequence(atv =>
                    {
                        atv.WriteOid(X509NameOids.CommonName);
                        atv.WriteUtf8String(cn);
                    });
                });

                if (org != null)
                {
                    seq.WriteSet(rdn =>
                    {
                        rdn.WriteSequence(atv =>
                        {
                            atv.WriteOid(X509NameOids.Organization);
                            atv.WriteUtf8String(org);
                        });
                    });
                }

                if (country != null)
                {
                    seq.WriteSet(rdn =>
                    {
                        rdn.WriteSequence(atv =>
                        {
                            atv.WriteOid(X509NameOids.Country);
                            atv.WritePrintableString(country);
                        });
                    });
                }
            });
            return writer.ToArray();
        }

        private static byte[] WriteNameWithEmail(string cn, string email)
        {
            var writer = new AsnWriter();
            writer.WriteSequence(seq =>
            {
                seq.WriteSet(rdn =>
                {
                    rdn.WriteSequence(atv =>
                    {
                        atv.WriteOid(X509NameOids.CommonName);
                        atv.WriteUtf8String(cn);
                    });
                });

                seq.WriteSet(rdn =>
                {
                    rdn.WriteSequence(atv =>
                    {
                        atv.WriteOid(X509NameOids.EmailAddress);
                        atv.WriteIa5String(email);
                    });
                });
            });
            return writer.ToArray();
        }
    }
}