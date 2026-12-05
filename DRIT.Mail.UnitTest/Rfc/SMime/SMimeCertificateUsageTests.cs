namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;
    using System.Security.Cryptography.X509Certificates;

    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The check that the signer certificate may sign mail (SMimeVerifierOptions.CheckCertificateUsage, RFC 8550 §4.4):
    ///     its key usage and extended key usage, and with the chain check those of the certificates above it.
    /// </summary>
    [TestClass]
    public class SMimeCertificateUsageTests
    {
        private const string EmailProtection = "1.3.6.1.5.5.7.3.4";

        private const string ServerAuthentication = "1.3.6.1.5.5.7.3.1";

        private const string AnyPurpose = "2.5.29.37.0";

        private static SMimeCertificateChainTests.Pki CreatePki(
            X509KeyUsageFlags leafKeyUsage,
            string[] leafExtendedKeyUsages,
            string[] intermediateExtendedKeyUsages = null)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            var pki = new SMimeCertificateChainTests.Pki();
            pki.Root = SMimeCertificateChainTests.Issue("Usage Root", null, true, now.AddDays(-30), now.AddDays(30));
            pki.Intermediate = SMimeCertificateChainTests.Issue(
                "Usage Intermediate",
                pki.Root,
                true,
                now.AddDays(-20),
                now.AddDays(20),
                X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign,
                intermediateExtendedKeyUsages);
            pki.Leaf = SMimeCertificateChainTests.Issue(
                "Usage Signer", pki.Intermediate, false, now.AddDays(-10), now.AddDays(10), leafKeyUsage, leafExtendedKeyUsages);
            return pki;
        }

        private static SMimeSignatureStatus Verify(SMimeCertificateChainTests.Pki pki, SMimeVerifierOptions options = null)
        {
            MimeMessage signed = SMimeCertificateChainTests.Sign(pki, true);
            var verifier = options == null ? new SMimeVerifier() : new SMimeVerifier(options);
            var result = verifier.Verify(signed);
            Assert.AreEqual(1, result.Signatures.Count);
            return result.Signatures[0].Status;
        }

        [TestMethod]
        public void SignerWithoutUsageExtensions_IsValid()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.None, null))
            {
                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki));
            }
        }

        [TestMethod]
        public void KeyUsageNonRepudiationOnly_IsValid()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.NonRepudiation, null))
            {
                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki));
            }
        }

        [TestMethod]
        public void KeyUsageKeyEnciphermentOnly_IsNotAllowed()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.KeyEncipherment, null))
            {
                Assert.AreEqual(SMimeSignatureStatus.CertificateUsageNotAllowed, Verify(pki));
            }
        }

        [TestMethod]
        public void ExtendedKeyUsageEmailProtection_IsValid()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.DigitalSignature, new[] { ServerAuthentication, EmailProtection }))
            {
                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki));
            }
        }

        [TestMethod]
        public void ExtendedKeyUsageAnyPurpose_IsValid()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.DigitalSignature, new[] { AnyPurpose }))
            {
                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki));
            }
        }

        [TestMethod]
        public void ExtendedKeyUsageServerAuthenticationOnly_IsNotAllowed()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.DigitalSignature, new[] { ServerAuthentication }))
            {
                Assert.AreEqual(SMimeSignatureStatus.CertificateUsageNotAllowed, Verify(pki));
            }
        }

        [TestMethod]
        public void ServerCertificate_IsValidWhenTheUsageCheckIsOff()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.KeyEncipherment, new[] { ServerAuthentication }))
            {
                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki, new SMimeVerifierOptions { CheckCertificateUsage = false }));
            }
        }

        [TestMethod]
        public void IntermediateLimitedToServerAuthentication_IsNotAllowedOnlyWithTheChainCheck()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.DigitalSignature, new[] { EmailProtection }, new[] { ServerAuthentication }))
            {
                // the signer certificate alone may sign mail
                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki));

                var chain = new SMimeVerifierOptions { CheckCertificateChain = true, TrustedRoots = new[] { pki.Root.RawData } };
                Assert.AreEqual(SMimeSignatureStatus.CertificateUsageNotAllowed, Verify(pki, chain));

                chain.CheckCertificateUsage = false;
                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki, chain));
            }
        }

        [TestMethod]
        public void IntermediateWithEmailProtection_IsValidWithTheChainCheck()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.DigitalSignature, new[] { EmailProtection }, new[] { EmailProtection, ServerAuthentication }))
            {
                var chain = new SMimeVerifierOptions { CheckCertificateChain = true, TrustedRoots = new[] { pki.Root.RawData } };

                Assert.AreEqual(SMimeSignatureStatus.Valid, Verify(pki, chain));
            }
        }

        [TestMethod]
        public void BadSignature_IsReportedAsBadAlsoWhenTheCertificateMayNotSign()
        {
            using (var pki = CreatePki(X509KeyUsageFlags.KeyEncipherment, new[] { ServerAuthentication }))
            {
                MimeMessage signed = SMimeCertificateChainTests.Sign(pki, true);
                var tampered = MimeMessage.Load(new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(
                    SMimeCertificateChainTests.ToText(signed).Replace(SMimeTestMessages.CreateSimpleMessage().TextBody!, "changed text"))));

                var result = new SMimeVerifier().Verify(tampered);

                Assert.AreNotEqual(SMimeSignatureStatus.CertificateUsageNotAllowed, result.Signatures[0].Status);
                Assert.AreNotEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status);
            }
        }
    }
}
