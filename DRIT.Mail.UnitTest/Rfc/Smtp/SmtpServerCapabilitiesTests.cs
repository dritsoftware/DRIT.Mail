namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Linq;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpServerCapabilitiesTests
    {
        [TestMethod]
        public void Parse_EhloWithMultipleExtensions_ParsesAll()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com PIPELINING SIZE 10485760 8BITMIME",
                new[] { "mock.example.com", "PIPELINING", "SIZE 10485760", "8BITMIME" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.IsTrue(caps.SupportsPipelining);
            Assert.IsFalse(caps.SupportsStartTls);
            Assert.IsTrue(caps.SupportsEightBitMime);
            Assert.IsFalse(caps.SupportsSmtpUtf8);
            Assert.AreEqual(10485760L, caps.MaxMessageSize);
            Assert.AreEqual("mock.example.com", caps.ServerName);
        }

        [TestMethod]
        public void Parse_EhloWithAuthMechanisms_ParsesMechanisms()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com AUTH PLAIN LOGIN CRAM-MD5",
                new[] { "mock.example.com", "AUTH PLAIN LOGIN CRAM-MD5" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.AreEqual(3, caps.AuthMechanisms.Count);
            Assert.IsTrue(caps.AuthMechanisms.Contains("PLAIN"));
            Assert.IsTrue(caps.AuthMechanisms.Contains("LOGIN"));
            Assert.IsTrue(caps.AuthMechanisms.Contains("CRAM-MD5"));
        }

        [TestMethod]
        public void Parse_EhloWithStartTls_Detected()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com STARTTLS",
                new[] { "mock.example.com", "STARTTLS" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.IsTrue(caps.SupportsStartTls);
        }

        [TestMethod]
        public void Parse_EhloWithSmtpUtf8_Detected()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com SMTPUTF8",
                new[] { "mock.example.com", "SMTPUTF8" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.IsTrue(caps.SupportsSmtpUtf8);
        }

        [TestMethod]
        public void Parse_EhloWithEnhancedStatusCodes_Detected()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com ENHANCEDSTATUSCODES",
                new[] { "mock.example.com", "ENHANCEDSTATUSCODES" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.IsTrue(caps.SupportsEnhancedStatusCodes);
        }

        [TestMethod]
        public void Parse_SizeWithoutValue_MaxMessageSizeIsNull()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com SIZE",
                new[] { "mock.example.com", "SIZE" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.IsNull(caps.MaxMessageSize);
        }

        [TestMethod]
        public void Parse_AuthWithoutMechanisms_EmptyMechanisms()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com AUTH",
                new[] { "mock.example.com", "AUTH" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.AreEqual(0, caps.AuthMechanisms.Count);
        }

        [TestMethod]
        public void Parse_GreetingOnly_NoExtensions()
        {
            var response = new SmtpResponse(
                250,
                "mock.example.com",
                new[] { "mock.example.com" },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.IsFalse(caps.SupportsPipelining);
            Assert.IsFalse(caps.SupportsStartTls);
            Assert.IsFalse(caps.SupportsEightBitMime);
            Assert.IsFalse(caps.SupportsSmtpUtf8);
            Assert.IsNull(caps.MaxMessageSize);
            Assert.AreEqual(0, caps.AuthMechanisms.Count);
            Assert.AreEqual("mock.example.com", caps.ServerName);
        }

        [TestMethod]
        public void Empty_ReturnsDefaultCapabilities()
        {
            SmtpServerCapabilities caps = SmtpServerCapabilities.Empty;

            Assert.IsFalse(caps.SupportsPipelining);
            Assert.IsFalse(caps.SupportsStartTls);
            Assert.IsFalse(caps.SupportsEightBitMime);
            Assert.IsFalse(caps.SupportsSmtpUtf8);
            Assert.IsNull(caps.MaxMessageSize);
            Assert.AreEqual(0, caps.AuthMechanisms.Count);
            Assert.AreEqual(string.Empty, caps.ServerName);
        }

        [TestMethod]
        public void Parse_NullResponse_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                SmtpServerCapabilities.Parse(null!));
        }

        [TestMethod]
        public void Parse_FullGmailStyleEhlo()
        {
            var response = new SmtpResponse(
                250,
                "gmail-smtp-in.l.google.com at your service PIPELINING SIZE 35882577 8BITMIME STARTTLS ENHANCEDSTATUSCODES SMTPUTF8",
                new[]
                {
                    "gmail-smtp-in.l.google.com at your service",
                    "PIPELINING",
                    "SIZE 35882577",
                    "8BITMIME",
                    "STARTTLS",
                    "ENHANCEDSTATUSCODES",
                    "SMTPUTF8",
                },
                null);

            SmtpServerCapabilities caps = SmtpServerCapabilities.Parse(response);

            Assert.IsTrue(caps.SupportsPipelining);
            Assert.IsTrue(caps.SupportsStartTls);
            Assert.IsTrue(caps.SupportsEightBitMime);
            Assert.IsTrue(caps.SupportsSmtpUtf8);
            Assert.IsTrue(caps.SupportsEnhancedStatusCodes);
            Assert.AreEqual(35882577L, caps.MaxMessageSize);
            Assert.AreEqual("gmail-smtp-in.l.google.com", caps.ServerName);
        }
    }
}