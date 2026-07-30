namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Text;

    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpLoginAuthenticatorTests
    {
        [TestMethod]
        public void Authenticate_SendsUsernameAndPasswordInSteps()
        {
            var transport = new InMemorySmtpTransport();
            // Server challenges: base64("Username:"), base64("Password:")
            transport.EnqueueResponseLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Username:")));
            transport.EnqueueResponseLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Password:")));
            transport.EnqueueResponseLine("235 2.7.0 OK");

            var creds = new SmtpCredentials("user@example.com", "secret");
            var auth = new SmtpLoginAuthenticator();
            auth.Authenticate(transport, creds);

            string sent = transport.GetWrittenText();
            string[] lines = sent.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            // Line 0: AUTH LOGIN
            Assert.AreEqual("AUTH LOGIN", lines[0]);

            // Line 1: base64(username)
            Assert.AreEqual(Convert.ToBase64String(Encoding.UTF8.GetBytes("user@example.com")), lines[1]);

            // Line 2: base64(password)
            Assert.AreEqual(Convert.ToBase64String(Encoding.UTF8.GetBytes("secret")), lines[2]);
        }

        [TestMethod]
        public void Authenticate_Throws_WhenUsernameChallengeFails()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("535 5.7.8 Authentication failed");

            var auth = new SmtpLoginAuthenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, new SmtpCredentials("u", "p")));
        }

        [TestMethod]
        public void Authenticate_Throws_WhenPasswordChallengeFails()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Username:")));
            transport.EnqueueResponseLine("535 5.7.8 Authentication failed");

            var auth = new SmtpLoginAuthenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, new SmtpCredentials("u", "p")));
        }

        [TestMethod]
        public void Authenticate_Throws_OnFinal535()
        {
            var transport = new InMemorySmtpTransport();
            transport.EnqueueResponseLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Username:")));
            transport.EnqueueResponseLine("334 " + Convert.ToBase64String(Encoding.UTF8.GetBytes("Password:")));
            transport.EnqueueResponseLine("535 5.7.8 Authentication failed");

            var auth = new SmtpLoginAuthenticator();

            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                auth.Authenticate(transport, new SmtpCredentials("u", "p")));
        }

        [TestMethod]
        public void Mechanism_IsLogin()
        {
            Assert.AreEqual("LOGIN", new SmtpLoginAuthenticator().Mechanism);
        }
    }
}