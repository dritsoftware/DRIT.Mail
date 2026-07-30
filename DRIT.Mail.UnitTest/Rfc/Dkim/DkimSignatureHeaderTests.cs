namespace DRIT.Mail.Rfc.Dkim.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Dkim;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DkimSignatureHeaderTests
    {
        [TestMethod]
        public void Parse_MinimalHeader_ExtractsRequiredTags()
        {
            string value = "v=1; a=rsa-sha256; c=relaxed/relaxed; d=example.com; s=selector1; h=from:to:subject; bh=abc123=; b=sign==";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);

            Assert.AreEqual(1, header.Version);
            Assert.AreEqual(DkimSigningAlgorithm.RsaSha256, header.Algorithm);
            Assert.AreEqual(DkimCanonicalizationMode.Relaxed, header.HeaderCanonicalization);
            Assert.AreEqual(DkimCanonicalizationMode.Relaxed, header.BodyCanonicalization);
            Assert.AreEqual("example.com", header.Domain);
            Assert.AreEqual("selector1", header.Selector);
            CollectionAssert.AreEqual(new[] { "from", "to", "subject" }, (System.Collections.ICollection)header.SignedHeaders);
            Assert.AreEqual("abc123=", header.BodyHash);
            Assert.AreEqual("sign==", header.Signature);
        }

        [TestMethod]
        public void Parse_RsaSha1_Algorithm()
        {
            string value = "v=1; a=rsa-sha1; d=example.com; s=sel; h=from; bh=; b=";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);

            Assert.AreEqual(DkimSigningAlgorithm.RsaSha1, header.Algorithm);
        }

        [TestMethod]
        public void Parse_DefaultCanonicalization_IsSimpleSimple()
        {
            string value = "v=1; a=rsa-sha256; d=example.com; s=sel; h=from; bh=; b=";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);

            Assert.AreEqual(DkimCanonicalizationMode.Simple, header.HeaderCanonicalization);
            Assert.AreEqual(DkimCanonicalizationMode.Simple, header.BodyCanonicalization);
        }

        [TestMethod]
        public void Parse_HeaderOnlyCanonicalization_BodyDefaultsToSimple()
        {
            string value = "v=1; a=rsa-sha256; c=relaxed; d=example.com; s=sel; h=from; bh=; b=";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);

            Assert.AreEqual(DkimCanonicalizationMode.Relaxed, header.HeaderCanonicalization);
            Assert.AreEqual(DkimCanonicalizationMode.Simple, header.BodyCanonicalization);
        }

        [TestMethod]
        public void Parse_OptionalTags_Extracted()
        {
            string value = "v=1; a=rsa-sha256; c=simple/simple; d=example.com; s=sel; i=@example.com; l=123; q=dns/txt; t=1700000000; x=1700003600; h=from:to; z=From:foo|To:bar; bh=hash=; b=sig=";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);

            Assert.AreEqual("@example.com", header.Identity);
            Assert.AreEqual(123L, header.BodyLength);
            Assert.AreEqual("dns/txt", header.QueryMethod);
            Assert.AreEqual(DateTimeOffset.FromUnixTimeSeconds(1700000000), header.Timestamp);
            Assert.AreEqual(DateTimeOffset.FromUnixTimeSeconds(1700003600), header.Expiration);
            CollectionAssert.AreEqual(new[] { "From:foo", "To:bar" }, (System.Collections.ICollection)header.CopiedHeaders);
        }

        [TestMethod]
        public void Parse_FoldedHeader_UnfoldsCorrectly()
        {
            string value = "v=1; a=rsa-sha256; c=relaxed/relaxed;\r\n d=example.com;\r\n s=sel; h=from; bh=; b=";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);

            Assert.AreEqual("example.com", header.Domain);
            Assert.AreEqual("sel", header.Selector);
        }

        [TestMethod]
        public void Parse_WhitespaceAroundTags_Tolerated()
        {
            string value = "v = 1 ; a = rsa-sha256 ; d = example.com ; s = sel ; h = from ; bh = ; b = ";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);

            Assert.AreEqual(1, header.Version);
            Assert.AreEqual("example.com", header.Domain);
        }

        [TestMethod]
        public void Parse_MissingVersion_Throws()
        {
            string value = "a=rsa-sha256; d=example.com; s=sel; h=from; bh=; b=";

            Assert.ThrowsException<DkimException>(() => DkimSignatureHeader.Parse(value));
        }

        [TestMethod]
        public void Parse_WrongVersion_Throws()
        {
            string value = "v=2; a=rsa-sha256; d=example.com; s=sel; h=from; bh=; b=";

            Assert.ThrowsException<DkimException>(() => DkimSignatureHeader.Parse(value));
        }

        [TestMethod]
        public void Parse_MissingDomain_Throws()
        {
            string value = "v=1; a=rsa-sha256; s=sel; h=from; bh=; b=";

            Assert.ThrowsException<DkimException>(() => DkimSignatureHeader.Parse(value));
        }

        [TestMethod]
        public void Parse_UnsupportedAlgorithm_Throws()
        {
            string value = "v=1; a=ed25519-sha256; d=example.com; s=sel; h=from; bh=; b=";

            Assert.ThrowsException<DkimException>(() => DkimSignatureHeader.Parse(value));
        }

        [TestMethod]
        public void Parse_UnsupportedCanonicalization_Throws()
        {
            string value = "v=1; a=rsa-sha256; c=weird/relaxed; d=example.com; s=sel; h=from; bh=; b=";

            Assert.ThrowsException<DkimException>(() => DkimSignatureHeader.Parse(value));
        }

        [TestMethod]
        public void Parse_InvalidTimestamp_Throws()
        {
            string value = "v=1; a=rsa-sha256; d=example.com; s=sel; h=from; t=notanumber; bh=; b=";

            Assert.ThrowsException<DkimException>(() => DkimSignatureHeader.Parse(value));
        }

        [TestMethod]
        public void ToString_RoundTrip_PreservesTags()
        {
            string value = "v=1; a=rsa-sha256; c=relaxed/relaxed; d=example.com; s=selector1; q=dns/txt; h=from:to:subject; bh=abc123=; b=sign==";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);
            string serialized = header.ToString();

            DkimSignatureHeader reparsed = DkimSignatureHeader.Parse(serialized);
            Assert.AreEqual(header.Version, reparsed.Version);
            Assert.AreEqual(header.Algorithm, reparsed.Algorithm);
            Assert.AreEqual(header.HeaderCanonicalization, reparsed.HeaderCanonicalization);
            Assert.AreEqual(header.BodyCanonicalization, reparsed.BodyCanonicalization);
            Assert.AreEqual(header.Domain, reparsed.Domain);
            Assert.AreEqual(header.Selector, reparsed.Selector);
            Assert.AreEqual(header.BodyHash, reparsed.BodyHash);
            Assert.AreEqual(header.Signature, reparsed.Signature);
        }

        [TestMethod]
        public void ToString_WithoutSignature_EmitsEmptyB()
        {
            string value = "v=1; a=rsa-sha256; c=relaxed/relaxed; d=example.com; s=selector1; h=from:to; bh=abc=; b=sign=";

            DkimSignatureHeader header = DkimSignatureHeader.Parse(value);
            string serialized = header.ToString(includeSignature: false);

            Assert.IsTrue(serialized.Contains("b="), "Serialized header should contain b=");
            Assert.IsFalse(serialized.Contains("b=sign="), "Serialized header should not contain the signature value");
        }
    }
}