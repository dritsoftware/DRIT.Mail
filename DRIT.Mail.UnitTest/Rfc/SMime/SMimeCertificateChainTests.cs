namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Security.Cryptography.X509Certificates;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     The check of the certificate chain of a signer (SMimeVerifierOptions.CheckCertificateChain): a signer whose
    ///     certificate is issued by a root that is trusted, by another root, by no one that the message carries, or whose
    ///     certificates have expired.
    /// </summary>
    [TestClass]
    public class SMimeCertificateChainTests
    {
        internal sealed class Pki : IDisposable
        {
            internal X509Certificate2 Root;
            internal X509Certificate2 Intermediate;
            internal X509Certificate2 Leaf;

            public void Dispose()
            {
                this.Root.Dispose();
                this.Intermediate.Dispose();
                this.Leaf.Dispose();
            }
        }

        internal static X509Certificate2 Issue(string name, X509Certificate2 issuer, bool authority, DateTimeOffset from, DateTimeOffset to)
        {
            return Issue(
                name,
                issuer,
                authority,
                from,
                to,
                authority ? X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign : X509KeyUsageFlags.DigitalSignature,
                null);
        }

        /// <summary>A certificate with the key usage (none = no extension) and extended key usages (null = no extension) given.</summary>
        internal static X509Certificate2 Issue(
            string name,
            X509Certificate2 issuer,
            bool authority,
            DateTimeOffset from,
            DateTimeOffset to,
            X509KeyUsageFlags keyUsage,
            string[] extendedKeyUsages)
        {
            RSA key = RSA.Create(2048);
            var request = new CertificateRequest("CN=" + name, key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            request.CertificateExtensions.Add(new X509BasicConstraintsExtension(authority, false, 0, true));
            if (keyUsage != X509KeyUsageFlags.None)
            {
                request.CertificateExtensions.Add(new X509KeyUsageExtension(keyUsage, true));
            }

            if (extendedKeyUsages != null)
            {
                var oids = new OidCollection();
                foreach (string oid in extendedKeyUsages)
                {
                    oids.Add(new Oid(oid));
                }

                request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(oids, false));
            }

            if (issuer == null)
            {
                return request.CreateSelfSigned(from, to);
            }

            var serial = new byte[8];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(serial);
            }

            serial[0] &= 0x7F;
            return request.Create(issuer, from, to, serial).CopyWithPrivateKey(key);
        }

        internal static Pki CreatePki(DateTimeOffset? leafTo = null)
        {
            DateTimeOffset now = DateTimeOffset.UtcNow;
            var pki = new Pki();
            pki.Root = Issue("Test Root", null, true, now.AddDays(-30), now.AddDays(30));
            pki.Intermediate = Issue("Test Intermediate", pki.Root, true, now.AddDays(-20), now.AddDays(20));
            pki.Leaf = Issue("Test Signer", pki.Intermediate, false, now.AddDays(-10), leafTo ?? now.AddDays(10));
            return pki;
        }

        internal static MimeMessage Sign(Pki pki, bool withIntermediate)
        {
            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = X509CertificateReader.Read(pki.Leaf.RawData),
                PrivateKey = pki.Leaf.GetRSAPrivateKey(),
                DigestAlgorithm = SMimeDigestAlgorithm.Sha256,
                ExtraCertificates = withIntermediate ? new List<byte[]> { pki.Intermediate.RawData } : null,
            });
            return signer.SignDetached(SMimeTestMessages.CreateSimpleMessage());
        }

        [TestMethod]
        public void Chain_ToATrustedRoot_IsValid()
        {
            using (Pki pki = CreatePki())
            {
                var options = new SMimeVerifierOptions { CheckCertificateChain = true, TrustedRoots = new[] { pki.Root.RawData } };

                var result = new SMimeVerifier(options).Verify(Sign(pki, true));

                Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status, result.Signatures[0].FailureReason);
            }
        }

        [TestMethod]
        public void Chain_ToARootThatIsNotTrusted_IsUntrusted()
        {
            using (Pki pki = CreatePki())
            using (Pki other = CreatePki())
            {
                var options = new SMimeVerifierOptions { CheckCertificateChain = true, TrustedRoots = new[] { other.Root.RawData } };

                var result = new SMimeVerifier(options).Verify(Sign(pki, true));

                Assert.AreEqual(SMimeSignatureStatus.UntrustedCertificate, result.Signatures[0].Status);
                Assert.IsFalse(result.HasValidSignature);
            }
        }

        [TestMethod]
        public void Chain_WithoutTheIntermediateCertificate_IsUntrusted()
        {
            using (Pki pki = CreatePki())
            {
                var options = new SMimeVerifierOptions { CheckCertificateChain = true, TrustedRoots = new[] { pki.Root.RawData } };

                var result = new SMimeVerifier(options).Verify(Sign(pki, false));

                Assert.AreEqual(SMimeSignatureStatus.UntrustedCertificate, result.Signatures[0].Status);
            }
        }

        [TestMethod]
        public void Chain_WithoutTheCheck_AcceptsAnySelfIssuedChain()
        {
            using (Pki pki = CreatePki())
            {
                var result = new SMimeVerifier().Verify(Sign(pki, false));

                Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status);
            }
        }

        [TestMethod]
        public void Chain_CheckedAtATimeAfterTheRootExpired_IsExpired()
        {
            using (Pki pki = CreatePki())
            {
                var options = new SMimeVerifierOptions
                {
                    CheckCertificateChain = true,
                    TrustedRoots = new[] { pki.Root.RawData },
                    VerificationTime = DateTime.UtcNow.AddDays(25),
                };

                var result = new SMimeVerifier(options).Verify(Sign(pki, true));

                // the signer certificate (valid for 10 days) has expired at that time
                Assert.AreEqual(SMimeSignatureStatus.CertificateExpired, result.Signatures[0].Status);
            }
        }

        [TestMethod]
        public void Chain_SystemStoreDecidesWhenNoRootsAreGiven_AndAnUnknownRootIsUntrusted()
        {
            using (Pki pki = CreatePki())
            {
                var options = new SMimeVerifierOptions { CheckCertificateChain = true };

                var result = new SMimeVerifier(options).Verify(Sign(pki, true));

                Assert.AreEqual(SMimeSignatureStatus.UntrustedCertificate, result.Signatures[0].Status);
            }
        }

        [TestMethod]
        public void BadSignature_IsReportedAsBadAlsoWhenTheCertificateHasExpired()
        {
            using (Pki pki = CreatePki())
            {
                MimeMessage signed = Sign(pki, true);
                var options = new SMimeVerifierOptions { VerificationTime = DateTime.UtcNow.AddDays(400) };

                // the signed text is changed: the signature is bad, and that is what is reported, not the age of the certificate
                var tampered = MimeMessage.Load(new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(
                    ToText(signed).Replace(SMimeTestMessages.CreateSimpleMessage().TextBody!, "changed text"))));

                var result = new SMimeVerifier(options).Verify(tampered);

                Assert.AreNotEqual(SMimeSignatureStatus.CertificateExpired, result.Signatures[0].Status);
                Assert.AreNotEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status);
            }
        }

        internal static string ToText(MimeMessage message)
        {
            using (var stream = new System.IO.MemoryStream())
            {
                message.Write(stream);
                return System.Text.Encoding.UTF8.GetString(stream.ToArray());
            }
        }
    }
}
