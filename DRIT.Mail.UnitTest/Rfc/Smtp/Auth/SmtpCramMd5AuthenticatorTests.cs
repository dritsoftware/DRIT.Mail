namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpCramMd5AuthenticatorTests
    {
        [TestMethod]
        public void Authenticate_ComputesCorrectHmacResponse()
        {
            string challenge = "<test-challenge-12345@example.com>";
            string challengeB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(challenge));

            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("334 " + challengeB64);
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var creds = new SmtpCredentials("user@example.com", "secret");
            var auth = new SmtpCramMd5Authenticator();
            auth.Authenticate(transport, creds);

            string sent = transport.GetWrittenText();
            string[] lines = sent.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            // Line 0: AUTH CRAM-MD5
            Assert.AreEqual("AUTH CRAM-MD5", lines[0]);

            // Line 1: base64("user hexdigest")
            string responseB64 = lines[1];
            string responseText = Encoding.UTF8.GetString(Convert.FromBase64String(responseB64));

            // Compute expected HMAC-MD5
            using (var hmac = new HMACMD5(Encoding.UTF8.GetBytes("secret")))
            {
                byte[] expectedHmac = hmac.ComputeHash(Encoding.UTF8.GetBytes(challenge));
                string expectedHex = BytesToHex(expectedHmac);
                string expectedResponse = "user@example.com " + expectedHex;

                Assert.AreEqual(expectedResponse, responseText);
            }
        }

        [TestMethod]
        public void Authenticate_Throws_OnChallengeFailure()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("535 5.7.8 Authentication failed");

            var auth = new SmtpCramMd5Authenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, new SmtpCredentials("u", "p")));
        }

        [TestMethod]
        public void Authenticate_Throws_OnFinal535()
        {
            string challengeB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("<test>"));
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("334 " + challengeB64);
            transport.EnqueueResponseLine("535 5.7.8 Authentication failed");

            var auth = new SmtpCramMd5Authenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, new SmtpCredentials("u", "p")));
        }

        [TestMethod]
        public void Authenticate_Throws_OnInvalidBase64Challenge()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("334 !!!not-base64!!!");
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var auth = new SmtpCramMd5Authenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, new SmtpCredentials("u", "p")));
        }

        [TestMethod]
        public void Mechanism_IsCramMd5()
        {
            Assert.AreEqual("CRAM-MD5", new SmtpCramMd5Authenticator().Mechanism);
        }

        private static string BytesToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }
    }
}