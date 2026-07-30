namespace DRIT.Mail.Rfc.Pop3.UnitTest
{
    using System.Collections.Generic;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Pop3ServerCapabilitiesTests
    {
        [TestMethod]
        public void Parse_EmptyBody_ReturnsEmptyCapabilities()
        {
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(new List<string>());
            Assert.AreSame(Pop3ServerCapabilities.Empty, caps);
        }

        [TestMethod]
        public void Parse_Stls_ReturnsSupportsStls()
        {
            var lines = new List<string> { "STLS" };
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(lines);

            Assert.IsTrue(caps.SupportsStls);
        }

        [TestMethod]
        public void Parse_Uidl_ReturnsSupportsUidl()
        {
            var lines = new List<string> { "UIDL" };
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(lines);

            Assert.IsTrue(caps.SupportsUidl);
        }

        [TestMethod]
        public void Parse_Top_ReturnsSupportsTop()
        {
            var lines = new List<string> { "TOP" };
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(lines);

            Assert.IsTrue(caps.SupportsTop);
        }

        [TestMethod]
        public void Parse_Sasl_ReturnsMechanisms()
        {
            var lines = new List<string> { "SASL PLAIN LOGIN CRAM-MD5" };
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(lines);

            Assert.IsTrue(caps.SupportsSasl);
            Assert.AreEqual(3, caps.SaslMechanisms.Count);
            CollectionAssert.Contains(new List<string>(caps.SaslMechanisms), "PLAIN");
            CollectionAssert.Contains(new List<string>(caps.SaslMechanisms), "LOGIN");
            CollectionAssert.Contains(new List<string>(caps.SaslMechanisms), "CRAM-MD5");
        }

        [TestMethod]
        public void Parse_Implementation_ReturnsImplementationString()
        {
            var lines = new List<string> { "IMPLEMENTATION mock-pop3-1.0" };
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(lines);

            Assert.AreEqual("mock-pop3-1.0", caps.Implementation);
        }

        [TestMethod]
        public void Parse_MultipleCapabilities_ReturnsAll()
        {
            var lines = new List<string>
            {
                "STLS",
                "UIDL",
                "TOP",
                "SASL PLAIN LOGIN",
                "IMPLEMENTATION test-server",
            };
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(lines);

            Assert.IsTrue(caps.SupportsStls);
            Assert.IsTrue(caps.SupportsUidl);
            Assert.IsTrue(caps.SupportsTop);
            Assert.IsTrue(caps.SupportsSasl);
            Assert.AreEqual(2, caps.SaslMechanisms.Count);
            Assert.AreEqual("test-server", caps.Implementation);
        }

        [TestMethod]
        public void Parse_LowerCaseCapabilityNames_AreHandledCaseInsensitive()
        {
            var lines = new List<string> { "stls", "uidl", "top" };
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Parse(lines);

            Assert.IsTrue(caps.SupportsStls);
            Assert.IsTrue(caps.SupportsUidl);
            Assert.IsTrue(caps.SupportsTop);
        }

        [TestMethod]
        public void Empty_HasNoCapabilities()
        {
            Pop3ServerCapabilities caps = Pop3ServerCapabilities.Empty;

            Assert.IsFalse(caps.SupportsStls);
            Assert.IsFalse(caps.SupportsUidl);
            Assert.IsFalse(caps.SupportsTop);
            Assert.IsFalse(caps.SupportsSasl);
            Assert.AreEqual(0, caps.SaslMechanisms.Count);
            Assert.IsNull(caps.Implementation);
        }
    }
}