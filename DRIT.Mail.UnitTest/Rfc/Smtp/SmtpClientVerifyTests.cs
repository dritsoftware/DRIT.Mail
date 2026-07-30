namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpClientVerifyTests
    {
        [TestMethod]
        public void Verify_ReturnsPositiveResponse_WhenAddressVerified()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            transport.EnqueueResponseLine("250 2.1.5 user@example.com");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            SmtpResponse response = client.Verify("user@example.com");

            Assert.IsTrue(response.IsPositive);
            Assert.AreEqual(250, response.Code);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.Contains("VRFY user@example.com\r\n"), "Expected VRFY command.");
        }

        [TestMethod]
        public void Verify_Returns252_WhenServerCannotVerify()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            transport.EnqueueResponseLine("252 Cannot verify, but will accept");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            SmtpResponse response = client.Verify("user@example.com");

            Assert.AreEqual(252, response.Code);
            Assert.IsTrue(response.IsPositive, "252 is a 2xx (positive) response.");
        }

        [TestMethod]
        public void Verify_Returns502_WhenNotImplemented()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            transport.EnqueueResponseLine("502 Command not implemented");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            SmtpResponse response = client.Verify("user@example.com");

            Assert.AreEqual(502, response.Code);
            Assert.IsTrue(response.IsPermanentNegative);
        }

        [TestMethod]
        public void Verify_Returns550_WhenAddressInvalid()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");
            transport.EnqueueResponseLine("550 5.1.1 No such user");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            SmtpResponse response = client.Verify("bad@example.com");

            Assert.AreEqual(550, response.Code);
            Assert.AreEqual("5.1.1", response.EnhancedStatusCode);
        }

        [TestMethod]
        public void Verify_Throws_WhenAddressNull()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("220 mock ESMTP");
            transport.EnqueueResponseLines("250-mock.example.com", "250 PIPELINING");

            var options = new SmtpClientOptions("mock.example.com", 25)
            {
                AutoConnect = false,
                ClientDomain = "client.test",
            };
            using var client = new SmtpClient(options, transport);
            client.Connect();

            Assert.ThrowsException<ArgumentNullException>(() => client.Verify(null!));
        }

        [TestMethod]
        public void Verify_Throws_WhenDisposed()
        {
            var transport = new InMemorySmtpTransport();
            var options = new SmtpClientOptions("mock.example.com", 25) { AutoConnect = false };
            var client = new SmtpClient(options, transport);
            client.Dispose();

            Assert.ThrowsException<ObjectDisposedException>(() => client.Verify("user@example.com"));
        }
    }
}