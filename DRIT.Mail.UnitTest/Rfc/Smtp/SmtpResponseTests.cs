namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Collections.Generic;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpResponseTests
    {
        [TestMethod]
        public void IsPositive_True_For2xx()
        {
            var response = new SmtpResponse(250, "OK", new[] { "OK" }, null);
            Assert.IsTrue(response.IsPositive);
        }

        [TestMethod]
        public void IsPositive_False_For4xx()
        {
            var response = new SmtpResponse(450, "Mailbox busy", new[] { "Mailbox busy" }, null);
            Assert.IsFalse(response.IsPositive);
        }

        [TestMethod]
        public void IsPositive_False_For5xx()
        {
            var response = new SmtpResponse(550, "Mailbox unavailable", new[] { "Mailbox unavailable" }, null);
            Assert.IsFalse(response.IsPositive);
        }

        [TestMethod]
        public void IsTransientNegative_True_For4xx()
        {
            var response = new SmtpResponse(421, "Service not available", new[] { "Service not available" }, null);
            Assert.IsTrue(response.IsTransientNegative);
            Assert.IsTrue(response.IsNegative);
        }

        [TestMethod]
        public void IsPermanentNegative_True_For5xx()
        {
            var response = new SmtpResponse(550, "Mailbox unavailable", new[] { "Mailbox unavailable" }, null);
            Assert.IsTrue(response.IsPermanentNegative);
            Assert.IsTrue(response.IsNegative);
        }

        [TestMethod]
        public void IsNegative_False_For2xx()
        {
            var response = new SmtpResponse(250, "OK", new[] { "OK" }, null);
            Assert.IsFalse(response.IsNegative);
        }

        [TestMethod]
        public void IsCode_True_WhenCodeMatches()
        {
            var response = new SmtpResponse(354, "Start mail input", new[] { "Start mail input" }, null);
            Assert.IsTrue(response.IsCode(354));
        }

        [TestMethod]
        public void IsCode_False_WhenCodeDoesNotMatch()
        {
            var response = new SmtpResponse(250, "OK", new[] { "OK" }, null);
            Assert.IsFalse(response.IsCode(354));
        }

        [TestMethod]
        public void EnhancedStatusCode_Parsed_WhenPresent()
        {
            var response = new SmtpResponse(250, "2.1.0 OK", new[] { "2.1.0 OK" }, "2.1.0");
            Assert.AreEqual("2.1.0", response.EnhancedStatusCode);
        }

        [TestMethod]
        public void EnhancedStatusCode_Null_WhenAbsent()
        {
            var response = new SmtpResponse(250, "OK", new[] { "OK" }, null);
            Assert.IsNull(response.EnhancedStatusCode);
        }

        [TestMethod]
        public void Lines_PreservesAllLines()
        {
            var lines = new[] { "mock.example.com", "PIPELINING", "SIZE 10485760" };
            var response = new SmtpResponse(250, string.Join(" ", lines), lines, null);
            CollectionAssert.AreEqual(lines, (System.Collections.ICollection)response.Lines);
        }

        [TestMethod]
        public void ToString_ReturnsCodeAndText()
        {
            var response = new SmtpResponse(250, "OK", new[] { "OK" }, null);
            Assert.AreEqual("250 OK", response.ToString());
        }
    }
}