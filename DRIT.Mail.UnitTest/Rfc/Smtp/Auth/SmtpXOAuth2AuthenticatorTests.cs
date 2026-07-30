namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpXOAuth2AuthenticatorTests
    {
        [TestMethod]
        public void Authenticate_SendsCorrectPayload()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var token = new SmtpOAuth2Token("user@gmail.com", "ya29.test-token");
            var auth = new SmtpXOAuth2Authenticator();
            auth.Authenticate(transport, token);

            string sent = transport.GetWrittenText();
            Assert.IsTrue(sent.StartsWith("AUTH XOAUTH2 "), "Expected AUTH XOAUTH2 command.");

            // Extract and decode the base64 payload.
            string base64 = sent.Substring("AUTH XOAUTH2 ".Length).TrimEnd('\r', '\n');
            byte[] decoded = Convert.FromBase64String(base64);
            string payload = Encoding.UTF8.GetString(decoded);

            // Expected: "user=user@gmail.com\x01auth=Bearer ya29.test-token\x01\x01"
            string expected = "user=user@gmail.com" +
                (char)0x01 +
                "auth=Bearer ya29.test-token" +
                (char)0x01 +
                (char)0x01;

            Assert.AreEqual(expected, payload);
        }

        [TestMethod]
        public void Authenticate_Throws_On535()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("535 5.7.8 Authentication failed");

            var token = new SmtpOAuth2Token("user@gmail.com", "invalid-token");
            var auth = new SmtpXOAuth2Authenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, token));
        }

        [TestMethod]
        public void Authenticate_Throws_OnTransportNull()
        {
            var auth = new SmtpXOAuth2Authenticator();
            Assert.ThrowsException<ArgumentNullException>(() =>
                auth.Authenticate(null!, new SmtpOAuth2Token("u", "t")));
        }

        [TestMethod]
        public void Authenticate_Throws_OnTokenNull()
        {
            var transport = new InMemorySmtpTransport();
            var auth = new SmtpXOAuth2Authenticator();
            Assert.ThrowsException<ArgumentNullException>(() =>
                auth.Authenticate(transport, null!));
        }

        [TestMethod]
        public void Mechanism_IsXOAuth2()
        {
            Assert.AreEqual("XOAUTH2", new SmtpXOAuth2Authenticator().Mechanism);
        }
    }
}