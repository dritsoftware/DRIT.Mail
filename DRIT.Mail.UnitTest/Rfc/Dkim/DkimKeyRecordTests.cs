namespace DRIT.Mail.Rfc.Dkim.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Dkim;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DkimKeyRecordTests
    {
        [TestMethod]
        public void Parse_FullRecord_ExtractsAllTags()
        {
            string record = "v=DKIM1; k=rsa; p=MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA...; s=email; t=s; h=sha256:sha1; n=notes here";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.AreEqual("DKIM1", key.Version);
            Assert.AreEqual("rsa", key.KeyType);
            Assert.AreEqual("MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA...", key.PublicKey);
            Assert.AreEqual("email", key.ServiceType);
            Assert.AreEqual("notes here", key.Notes);
            CollectionAssert.AreEqual(new[] { "sha256", "sha1" }, (System.Collections.ICollection)key.HashAlgorithms);
            CollectionAssert.AreEqual(new[] { "s" }, (System.Collections.ICollection)key.Flags);
        }

        [TestMethod]
        public void Parse_Defaults_AppliedWhenTagsMissing()
        {
            string record = "p=somekey";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.AreEqual("rsa", key.KeyType);
            Assert.AreEqual("email", key.ServiceType);
            Assert.AreEqual("somekey", key.PublicKey);
        }

        [TestMethod]
        public void Parse_EmptyPublicKey_KeyIsRevoked()
        {
            string record = "v=DKIM1; k=rsa; p=";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.IsTrue(key.IsRevoked);
        }

        [TestMethod]
        public void Parse_MissingPublicKey_KeyIsRevoked()
        {
            string record = "v=DKIM1; k=rsa";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.IsTrue(key.IsRevoked);
        }

        [TestMethod]
        public void Parse_TestingFlag_IsTestingTrue()
        {
            string record = "v=DKIM1; k=rsa; p=key; t=y";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.IsTrue(key.IsTesting);
            Assert.IsFalse(key.NoSubdomains);
        }

        [TestMethod]
        public void Parse_NoSubdomainsFlag_NoSubdomainsTrue()
        {
            string record = "v=DKIM1; k=rsa; p=key; t=s";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.IsFalse(key.IsTesting);
            Assert.IsTrue(key.NoSubdomains);
        }

        [TestMethod]
        public void Parse_MultipleFlags_BothRecognized()
        {
            string record = "v=DKIM1; k=rsa; p=key; t=y:s";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.IsTrue(key.IsTesting);
            Assert.IsTrue(key.NoSubdomains);
        }

        [TestMethod]
        public void Parse_WrongVersion_Throws()
        {
            string record = "v=NOTDKIM; k=rsa; p=key";

            Assert.ThrowsException<DkimException>(() => DkimKeyRecord.Parse(record));
        }

        [TestMethod]
        public void Parse_EmptyRecord_ReturnsDefaults()
        {
            DkimKeyRecord key = DkimKeyRecord.Parse(string.Empty);

            Assert.AreEqual("rsa", key.KeyType);
            Assert.AreEqual("email", key.ServiceType);
            Assert.IsTrue(key.IsRevoked);
        }

        [TestMethod]
        public void Parse_WhitespaceOnlyRecord_ReturnsDefaults()
        {
            DkimKeyRecord key = DkimKeyRecord.Parse("   ");

            Assert.AreEqual("rsa", key.KeyType);
            Assert.IsTrue(key.IsRevoked);
        }

        [TestMethod]
        public void Parse_ToleratesWhitespaceAroundTags()
        {
            string record = " v=DKIM1 ; k=rsa ; p=key ";

            DkimKeyRecord key = DkimKeyRecord.Parse(record);

            Assert.AreEqual("DKIM1", key.Version);
            Assert.AreEqual("rsa", key.KeyType);
            Assert.AreEqual("key", key.PublicKey);
        }
    }
}