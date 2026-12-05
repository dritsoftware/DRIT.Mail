namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Cryptography;
    using System.Security.Cryptography.Pkcs;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     S/MIME against other implementations: messages made by OpenSSL (files in TestFiles, made with
    ///     a throw-away test key) are read by the library, and what the library signs is checked with the
    ///     <see cref="SignedCms"/> class of the framework.
    /// </summary>
    [TestClass]
    public class SMimeInteroperabilityTests
    {
        [TestMethod]
        public void Verify_DetachedSha256SignatureMadeByOpenSsl_IsValid()
        {
            SMimeVerificationResult result = new SMimeVerifier().Verify(LoadMessage("openssl-detached-sha256.eml"));

            Assert.IsTrue(result.IsSigned);
            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        [TestMethod]
        public void Verify_DetachedSignatureOverAMultipartMadeByOpenSsl_IsValid()
        {
            SMimeVerificationResult result = new SMimeVerifier().Verify(LoadMessage("openssl-detached-multipart.eml"));

            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        [TestMethod]
        public void Verify_Sha1SignatureMadeByOpenSsl_IsValid()
        {
            SMimeVerificationResult result = new SMimeVerifier().Verify(LoadMessage("openssl-detached-sha1.eml"));

            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status, result.Signatures[0].FailureReason);
            Assert.AreEqual(SMimeDigestAlgorithm.Sha1, result.Signatures[0].DigestAlgorithm);
        }

        [TestMethod]
        public void Verify_OpaqueSignatureWithXPkcs7MimeType_IsValid()
        {
            MimeMessage message = LoadMessage("openssl-opaque-sha256.eml");
            Assert.AreEqual("x-pkcs7-mime", message.Body.ContentType.MediaSubtype);

            SMimeVerificationResult result = new SMimeVerifier().Verify(message);

            Assert.IsTrue(result.IsSigned);
            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status, result.Signatures[0].FailureReason);
            Assert.IsNotNull(result.Content);
        }

        [TestMethod]
        public void Verify_DetachedSignatureOfAFileStoredWithBareLineFeeds_IsValid()
        {
            // The signature covers the part with CRLF line ends, the file may have been saved with LF.
            string text = Encoding.ASCII.GetString(LoadResource("openssl-detached-sha256.eml")).Replace("\r\n", "\n");
            MimeMessage message = MimeMessage.Load(new MemoryStream(Encoding.ASCII.GetBytes(text)));

            SMimeVerificationResult result = new SMimeVerifier().Verify(message);

            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        [TestMethod]
        public void Verify_DetachedSignatureWhenThePartWasChanged_IsInvalidDigest()
        {
            string text = Encoding.ASCII.GetString(LoadResource("openssl-detached-sha256.eml")).Replace("Hello world.", "Hello w0rld.");
            MimeMessage message = MimeMessage.Load(new MemoryStream(Encoding.ASCII.GetBytes(text)));

            SMimeVerificationResult result = new SMimeVerifier().Verify(message);

            Assert.AreEqual(SMimeSignatureStatus.InvalidDigest, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Decrypt_Aes256MessageMadeByOpenSsl_GivesTheOriginal()
        {
            MimeMessage decrypted = Decrypt("openssl-encrypted-aes256.eml");

            Assert.IsTrue(decrypted.TextBody!.StartsWith("Hello world."));
        }

        [TestMethod]
        public void Decrypt_TripleDesMessageMadeByOpenSsl_GivesTheOriginal()
        {
            MimeMessage decrypted = Decrypt("openssl-encrypted-des3.eml");

            Assert.IsTrue(decrypted.TextBody!.StartsWith("Hello world."));
        }

        [TestMethod]
        public void Encrypt_Then_Decrypt_RoundTrip_TripleDes()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            MimeMessage encrypted = new SMimeEncryptor(new SMimeEncryptionOptions { Algorithm = SMimeEncryptionAlgorithm.TripleDesCbc }).Encrypt(message, cert);
            MimeMessage decrypted = new SMimeDecryptor().Decrypt(encrypted, key, cert);

            Assert.AreEqual(message.TextBody, decrypted.TextBody!.TrimEnd());
        }

        [DataTestMethod]
        [DataRow(SMimeDigestAlgorithm.Sha1)]
        [DataRow(SMimeDigestAlgorithm.Sha256)]
        [DataRow(SMimeDigestAlgorithm.Sha384)]
        [DataRow(SMimeDigestAlgorithm.Sha512)]
        public void SignDetached_SignatureIsAcceptedByTheFrameworkImplementation(SMimeDigestAlgorithm digest)
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            var signer = new SMimeSigner(new SMimeSignerOptions { SignerCertificate = cert, PrivateKey = key, DigestAlgorithm = digest });

            MimeMessage signed = Reload(signer.SignDetached(SMimeTestMessages.CreateSimpleMessage()));
            var multipart = (Multipart)signed.Body;
            byte[] content = multipart.Parts[0].RawBytes!;
            byte[] signature = ((MimePart)multipart.Parts[1]).GetContent();

            var cms = new SignedCms(new ContentInfo(content), true);
            cms.Decode(signature);
            cms.CheckSignature(true);
        }

        [DataTestMethod]
        [DataRow(SMimeDigestAlgorithm.Sha1)]
        [DataRow(SMimeDigestAlgorithm.Sha256)]
        public void SignOpaque_SignatureIsAcceptedByTheFrameworkImplementation(SMimeDigestAlgorithm digest)
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            var signer = new SMimeSigner(new SMimeSignerOptions { SignerCertificate = cert, PrivateKey = key, DigestAlgorithm = digest });

            MimeMessage signed = Reload(signer.SignOpaque(SMimeTestMessages.CreateSimpleMessage()));
            byte[] der = ((MimePart)signed.Body).GetContent();

            var cms = new SignedCms();
            cms.Decode(der);
            cms.CheckSignature(true);
        }

        [TestMethod]
        public void Verify_DetachedMessageSignedByTheLibraryAndReadAgain_IsValid()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            var signer = new SMimeSigner(new SMimeSignerOptions { SignerCertificate = cert, PrivateKey = key });

            MimeMessage reloaded = Reload(signer.SignDetached(SMimeTestMessages.CreateSimpleMessage()));

            SMimeVerificationResult result = new SMimeVerifier().Verify(reloaded);

            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status, result.Signatures[0].FailureReason);
        }

        private static MimeMessage Reload(MimeMessage message)
        {
            using (var memory = new MemoryStream())
            {
                message.Write(memory);
                memory.Position = 0;
                return MimeMessage.Load(memory);
            }
        }

        private static MimeMessage Decrypt(string resource)
        {
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(Encoding.UTF8.GetString(LoadResource("openssl-test-key.xml")));
            X509CertificateInfo cert = X509CertificateReader.Read(LoadResource("openssl-test-cert.der"));

            return new SMimeDecryptor().Decrypt(LoadMessage(resource), rsa, cert);
        }

        private static MimeMessage LoadMessage(string resource)
        {
            return MimeMessage.Load(new MemoryStream(LoadResource(resource)));
        }

        private static byte[] LoadResource(string name)
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("DRIT.Mail.Rfc.SMime.UnitTest.TestFiles." + name))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException("Embedded resource not found: " + name);
                }

                using (var memory = new MemoryStream())
                {
                    stream.CopyTo(memory);
                    return memory.ToArray();
                }
            }
        }
    }
}
