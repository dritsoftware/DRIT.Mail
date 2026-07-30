namespace DRIT.Mail.Rfc.Smtp.UnitTest
{
    using System;
    using System.Linq;

    using DRIT.Mail.Rfc.Smtp.Auth;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SmtpAuthenticatorFactoryTests
    {
        [TestMethod]
        public void Select_Auto_PrefersXOAuth2_WhenAdvertised()
        {
            string mech = SmtpAuthenticatorFactory.Select(
                new[] { "PLAIN", "LOGIN", "XOAUTH2" },
                SmtpAuthenticationMechanism.Auto,
                isEncrypted: true,
                requireEncryption: false);

            Assert.AreEqual("XOAUTH2", mech);
        }

        [TestMethod]
        public void Select_Auto_PrefersCramMd5_OverPlaintext()
        {
            string mech = SmtpAuthenticatorFactory.Select(
                new[] { "PLAIN", "LOGIN", "CRAM-MD5" },
                SmtpAuthenticationMechanism.Auto,
                isEncrypted: false,
                requireEncryption: false);

            Assert.AreEqual("CRAM-MD5", mech);
        }

        [TestMethod]
        public void Select_Auto_PrefersPlain_OverLogin()
        {
            string mech = SmtpAuthenticatorFactory.Select(
                new[] { "PLAIN", "LOGIN" },
                SmtpAuthenticationMechanism.Auto,
                isEncrypted: true,
                requireEncryption: false);

            Assert.AreEqual("PLAIN", mech);
        }

        [TestMethod]
        public void Select_Auto_FallsBackToLogin()
        {
            string mech = SmtpAuthenticatorFactory.Select(
                new[] { "LOGIN" },
                SmtpAuthenticationMechanism.Auto,
                isEncrypted: true,
                requireEncryption: false);

            Assert.AreEqual("LOGIN", mech);
        }

        [TestMethod]
        public void Select_Preferred_UsesPreferredWhenAdvertised()
        {
            string mech = SmtpAuthenticatorFactory.Select(
                new[] { "PLAIN", "LOGIN" },
                SmtpAuthenticationMechanism.Login,
                isEncrypted: true,
                requireEncryption: false);

            Assert.AreEqual("LOGIN", mech);
        }

        [TestMethod]
        public void Select_Preferred_Throws_WhenNotAdvertised()
        {
            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                SmtpAuthenticatorFactory.Select(
                    new[] { "PLAIN" },
                    SmtpAuthenticationMechanism.CramMd5,
                    isEncrypted: true,
                    requireEncryption: false));
        }

        [TestMethod]
        public void Select_Throws_WhenNoCommonMechanism()
        {
            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                SmtpAuthenticatorFactory.Select(
                    new[] { "GSSAPI", "NTLM" },
                    SmtpAuthenticationMechanism.Auto,
                    isEncrypted: true,
                    requireEncryption: false));
        }

        [TestMethod]
        public void Select_Throws_WhenServerHasNoMechanisms()
        {
            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                SmtpAuthenticatorFactory.Select(
                    Array.Empty<string>(),
                    SmtpAuthenticationMechanism.Auto,
                    isEncrypted: true,
                    requireEncryption: false));
        }

        [TestMethod]
        public void Select_Throws_WhenPlaintextOverUnencryptedWithRequireEncryption()
        {
            Assert.ThrowsException<SmtpAuthenticationException>(() =>
                SmtpAuthenticatorFactory.Select(
                    new[] { "PLAIN", "LOGIN" },
                    SmtpAuthenticationMechanism.Auto,
                    isEncrypted: false,
                    requireEncryption: true));
        }

        [TestMethod]
        public void Select_AllowsPlaintext_WhenEncrypted()
        {
            string mech = SmtpAuthenticatorFactory.Select(
                new[] { "PLAIN" },
                SmtpAuthenticationMechanism.Auto,
                isEncrypted: true,
                requireEncryption: true);

            Assert.AreEqual("PLAIN", mech);
        }

        [TestMethod]
        public void Select_AllowsCramMd5_OverUnencrypted_WithRequireEncryption()
        {
            // CRAM-MD5 is challenge-response; not in the plaintext guard list.
            string mech = SmtpAuthenticatorFactory.Select(
                new[] { "CRAM-MD5" },
                SmtpAuthenticationMechanism.Auto,
                isEncrypted: false,
                requireEncryption: true);

            Assert.AreEqual("CRAM-MD5", mech);
        }

        [TestMethod]
        public void Create_Plain_ReturnsPlainAuthenticator()
        {
            var auth = SmtpAuthenticatorFactory.Create("PLAIN");
            Assert.IsNotNull(auth);
            Assert.AreEqual("PLAIN", auth!.Mechanism);
        }

        [TestMethod]
        public void Create_Login_ReturnsLoginAuthenticator()
        {
            var auth = SmtpAuthenticatorFactory.Create("LOGIN");
            Assert.IsNotNull(auth);
            Assert.AreEqual("LOGIN", auth!.Mechanism);
        }

        [TestMethod]
        public void Create_CramMd5_ReturnsCramMd5Authenticator()
        {
            var auth = SmtpAuthenticatorFactory.Create("CRAM-MD5");
            Assert.IsNotNull(auth);
            Assert.AreEqual("CRAM-MD5", auth!.Mechanism);
        }

        [TestMethod]
        public void Create_XOAuth2_ReturnsNull()
        {
            // XOAUTH2 uses SmtpOAuth2Token, not SmtpCredentials.
            var auth = SmtpAuthenticatorFactory.Create("XOAUTH2");
            Assert.IsNull(auth);
        }

        [TestMethod]
        public void Create_Unknown_ReturnsNull()
        {
            var auth = SmtpAuthenticatorFactory.Create("GSSAPI");
            Assert.IsNull(auth);
        }
    }
}