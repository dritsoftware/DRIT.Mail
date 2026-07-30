namespace DRIT.Mail.Rfc.Crypto.UnitTest.Asn1
{
    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class OidEncodingTests
    {
        [TestMethod]
        public void Encode_Sha256WithRsa()
        {
            byte[] result = OidEncoder.Encode("1.2.840.113549.1.1.11");
            CollectionAssert.AreEqual(
                new byte[] { 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x0B },
                result);
        }

        [TestMethod]
        public void Encode_RsaEncryption()
        {
            byte[] result = OidEncoder.Encode("1.2.840.113549.1.1.1");
            CollectionAssert.AreEqual(
                new byte[] { 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01 },
                result);
        }

        [TestMethod]
        public void Encode_CommonName()
        {
            byte[] result = OidEncoder.Encode("2.5.4.3");
            CollectionAssert.AreEqual(new byte[] { 0x55, 0x04, 0x03 }, result);
        }

        [TestMethod]
        public void Encode_Sha256()
        {
            byte[] result = OidEncoder.Encode("2.16.840.1.101.3.4.2.1");
            CollectionAssert.AreEqual(
                new byte[] { 0x60, 0x86, 0x48, 0x01, 0x65, 0x03, 0x04, 0x02, 0x01 },
                result);
        }

        [TestMethod]
        public void Encode_Aes128Cbc()
        {
            byte[] result = OidEncoder.Encode("2.16.840.1.101.3.4.1.2");
            CollectionAssert.AreEqual(
                new byte[] { 0x60, 0x86, 0x48, 0x01, 0x65, 0x03, 0x04, 0x01, 0x02 },
                result);
        }

        [TestMethod]
        public void Decode_Sha256WithRsa()
        {
            byte[] data = { 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x0B };
            string result = OidEncoder.Decode(data);
            Assert.AreEqual("1.2.840.113549.1.1.11", result);
        }

        [TestMethod]
        public void Decode_CommonName()
        {
            byte[] data = { 0x55, 0x04, 0x03 };
            string result = OidEncoder.Decode(data);
            Assert.AreEqual("2.5.4.3", result);
        }

        [TestMethod]
        public void RoundTrip_MultipleOids()
        {
            string[] oids =
            {
                "1.2.840.113549.1.1.1",
                "1.2.840.113549.1.1.11",
                "1.2.840.113549.1.1.12",
                "1.2.840.113549.1.1.13",
                "1.2.840.113549.1.7.1",
                "1.2.840.113549.1.7.2",
                "1.2.840.113549.1.7.3",
                "2.5.4.3",
                "2.5.4.6",
                "2.5.4.10",
                "2.5.4.11",
                "2.16.840.1.101.3.4.1.2",
                "2.16.840.1.101.3.4.1.22",
                "2.16.840.1.101.3.4.1.42",
                "2.16.840.1.101.3.4.2.1",
                "2.16.840.1.101.3.4.2.2",
                "2.16.840.1.101.3.4.2.3",
                "1.2.840.113549.1.9.1",
                "1.2.840.113549.1.9.3",
                "1.2.840.113549.1.9.4",
                "1.2.840.113549.1.9.5",
            };

            foreach (string oid in oids)
            {
                byte[] encoded = OidEncoder.Encode(oid);
                string decoded = OidEncoder.Decode(encoded);
                Assert.AreEqual(oid, decoded, $"Round-trip failed for OID {oid}");
            }
        }
    }
}