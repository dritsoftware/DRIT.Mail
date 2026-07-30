namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpPlainAuthenticatorTests
    {
        [TestMethod]
        public void Authenticate_SendsCorrectPayload()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var creds = new SmtpCredentials("user@example.com", "secret");
            var auth = new SmtpPlainAuthenticator();
            auth.Authenticate(transport, creds);

            string sent = transport.GetWrittenText();

            // AUTH PLAIN <base64>
            Assert.IsTrue(sent.StartsWith("AUTH PLAIN "), "Expected AUTH PLAIN command.");

            // Extract the base64 payload and verify it.
            string base64 = sent.Substring("AUTH PLAIN ".Length).TrimEnd('\r', '\n');
            byte[] decoded = Convert.FromBase64String(base64);
            string payload = Encoding.UTF8.GetString(decoded);

            // PLAIN payload: \0user\0pass
            Assert.AreEqual("\0user@example.com\0secret", payload);
        }

        [TestMethod]
        public void Authenticate_Throws_On535()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("535 5.7.8 Authentication credentials invalid");

            var creds = new SmtpCredentials("user", "bad");
            var auth = new SmtpPlainAuthenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, creds));
        }

        [TestMethod]
        public void Authenticate_Throws_OnTransportNull()
        {
            var auth = new SmtpPlainAuthenticator();
            Assert.ThrowsException<ArgumentNullException>(() =>
                auth.Authenticate(null!, new SmtpCredentials("u", "p")));
        }

        [TestMethod]
        public void Authenticate_Throws_OnCredentialsNull()
        {
            var transport = new InMemorySmtpTransport();
            var auth = new SmtpPlainAuthenticator();
            Assert.ThrowsException<ArgumentNullException>(() =>
                auth.Authenticate(transport, null!));
        }

        [TestMethod]
        public void Mechanism_IsPlain()
        {
            Assert.AreEqual("PLAIN", new SmtpPlainAuthenticator().Mechanism);
        }
    }
}