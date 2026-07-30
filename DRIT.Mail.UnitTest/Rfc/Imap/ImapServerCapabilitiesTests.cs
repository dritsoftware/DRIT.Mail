namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapServerCapabilitiesTests
    {
        [TestMethod]
        public void Parse_Imap4Rev1_Detected()
        {
            var caps = ImapServerCapabilities.Parse("IMAP4rev1 STARTTLS");
            Assert.IsTrue(caps.SupportsImap4Rev1);
            Assert.IsFalse(caps.SupportsImap4Rev2);
            Assert.IsTrue(caps.SupportsStartTls);
        }

        [TestMethod]
        public void Parse_Imap4Rev2_Detected()
        {
            var caps = ImapServerCapabilities.Parse("IMAP4rev2 IDLE MOVE");
            Assert.IsTrue(caps.SupportsImap4Rev2);
            Assert.IsTrue(caps.SupportsIdle);
            Assert.IsTrue(caps.SupportsMove);
        }

        [TestMethod]
        public void Parse_AuthMechanisms_Extracted()
        {
            var caps = ImapServerCapabilities.Parse("IMAP4rev1 AUTH=PLAIN AUTH=CRAM-MD5 AUTH=XOAUTH2");
            CollectionAssert.Contains(
                (System.Collections.ICollection)caps.SaslMechanisms, "PLAIN");
            CollectionAssert.Contains(
                (System.Collections.ICollection)caps.SaslMechanisms, "CRAM-MD5");
            CollectionAssert.Contains(
                (System.Collections.ICollection)caps.SaslMechanisms, "XOAUTH2");
        }

        [TestMethod]
        public void Parse_Children_Namespace_UidPlus()
        {
            var caps = ImapServerCapabilities.Parse("IMAP4rev1 CHILDREN NAMESPACE UIDPLUS");
            Assert.IsTrue(caps.SupportsChildren);
            Assert.IsTrue(caps.SupportsNamespace);
            Assert.IsTrue(caps.SupportsUidPlus);
        }

        [TestMethod]
        public void Parse_EmptyString_ReturnsEmpty()
        {
            var caps = ImapServerCapabilities.Parse(string.Empty);
            Assert.IsFalse(caps.SupportsImap4Rev1);
            Assert.IsFalse(caps.SupportsImap4Rev2);
            Assert.AreEqual(0, caps.SaslMechanisms.Count);
        }

        [TestMethod]
        public void Parse_AllTokens_Captured()
        {
            var caps = ImapServerCapabilities.Parse("IMAP4rev1 STARTTLS IDLE");
            Assert.AreEqual(3, caps.All.Count);
        }

        [TestMethod]
        public void Empty_HasNoCapabilities()
        {
            var caps = ImapServerCapabilities.Empty;
            Assert.IsFalse(caps.SupportsImap4Rev1);
            Assert.IsFalse(caps.SupportsStartTls);
            Assert.AreEqual(0, caps.SaslMechanisms.Count);
        }
    }
}