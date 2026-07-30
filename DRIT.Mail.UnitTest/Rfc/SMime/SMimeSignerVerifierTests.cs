namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;
    using System.Linq;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SMimeSignerVerifierTests
    {
        [TestMethod]
        public void SignDetached_Then_Verify_RoundTrip_Sha256()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
                DigestAlgorithm = SMimeDigestAlgorithm.Sha256,
            });

            MimeMessage signed = signer.SignDetached(message);

            var verifier = new SMimeVerifier();
            SMimeVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.IsSigned);
            Assert.IsTrue(result.HasValidSignature);
            Assert.AreEqual(1, result.Signatures.Count);
            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status);
            Assert.IsNotNull(result.Content);
            Assert.AreEqual(message.TextBody, result.Content!.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void SignOpaque_Then_Verify_RoundTrip_Sha256()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
                DigestAlgorithm = SMimeDigestAlgorithm.Sha256,
            });

            MimeMessage signed = signer.SignOpaque(message);

            var verifier = new SMimeVerifier();
            SMimeVerificationResult result = verifier.Verify(signed);

            Assert.IsTrue(result.IsSigned);
            Assert.IsTrue(result.HasValidSignature);
            Assert.AreEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status);
            Assert.IsNotNull(result.Content);
            Assert.AreEqual(message.TextBody, result.Content!.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void SignDetached_Then_Verify_Sha384()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
                DigestAlgorithm = SMimeDigestAlgorithm.Sha384,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.AreEqual(SMimeDigestAlgorithm.Sha384, result.Signatures[0].DigestAlgorithm);
        }

        [TestMethod]
        public void SignDetached_Then_Verify_Sha512()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
                DigestAlgorithm = SMimeDigestAlgorithm.Sha512,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.AreEqual(SMimeDigestAlgorithm.Sha512, result.Signatures[0].DigestAlgorithm);
        }

        [TestMethod]
        public void SignDetached_ProducesMultipartSigned()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
            });

            MimeMessage signed = signer.SignDetached(message);

            Assert.AreEqual("multipart", signed.Body.ContentType.MediaType);
            Assert.AreEqual("signed", signed.Body.ContentType.MediaSubtype);
            var multipart = (Multipart)signed.Body;
            Assert.AreEqual(2, multipart.Parts.Count);
            Assert.AreEqual("application/pkcs7-signature", multipart.Parts[1].ContentType.MimeType);
        }

        [TestMethod]
        public void SignOpaque_ProducesApplicationPkcs7Mime()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
            });

            MimeMessage signed = signer.SignOpaque(message);

            Assert.AreEqual("application", signed.Body.ContentType.MediaType);
            Assert.AreEqual("pkcs7-mime", signed.Body.ContentType.MediaSubtype);
            Assert.AreEqual("signed-data", signed.Body.ContentType.Parameters["smime-type"]);
        }

        [TestMethod]
        public void Verify_NonSignedMessage_ReturnsNotSigned()
        {
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            SMimeVerificationResult result = new SMimeVerifier().Verify(message);

            Assert.IsFalse(result.IsSigned);
            Assert.IsFalse(result.HasValidSignature);
            Assert.AreEqual(0, result.Signatures.Count);
        }

        [TestMethod]
        public void Verify_TamperedContent_Fails()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage(body: "Original content");

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
            });

            MimeMessage signed = signer.SignDetached(message);

            // Tamper with the first part (content) by replacing it with a different message.
            var multipart = (Multipart)signed.Body;
            var tamperedContent = SMimeTestMessages.CreateSimpleMessage(body: "Tampered content");
            var newParts = new[] { tamperedContent.Body, multipart.Parts[1] };

            // Rebuild the multipart with tampered content. We need to construct a new message.
            var tamperedSigned = RebuildMultipartSigned(signed, newParts);

            SMimeVerificationResult result = new SMimeVerifier().Verify(tamperedSigned);

            Assert.IsTrue(result.IsSigned);
            Assert.IsFalse(result.HasValidSignature);
            Assert.AreNotEqual(SMimeSignatureStatus.Valid, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Verify_ExpiredCertificate_Fails()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create(
                notBefore: DateTime.UtcNow.AddDays(-10),
                notAfter: DateTime.UtcNow.AddDays(-1));

            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsFalse(result.HasValidSignature);
            Assert.AreEqual(SMimeSignatureStatus.CertificateExpired, result.Signatures[0].Status);
        }

        [TestMethod]
        public void Verify_NotYetValidCertificate_Fails()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create(
                notBefore: DateTime.UtcNow.AddDays(1),
                notAfter: DateTime.UtcNow.AddDays(10));

            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsFalse(result.HasValidSignature);
            Assert.AreEqual(SMimeSignatureStatus.CertificateNotYetValid, result.Signatures[0].Status);
        }

        [TestMethod]
        public void SignDetached_IncludesSigningTime()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
                IncludeSigningTime = true,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.IsNotNull(result.Signatures[0].SigningTime);
        }

        [TestMethod]
        public void SignDetached_WithoutSigningTime()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
                IncludeSigningTime = false,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.IsNull(result.Signatures[0].SigningTime);
        }

        [TestMethod]
        public void SignDetached_SignerSubjectInResult()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create(subjectCn: "Alice Signer");
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.IsNotNull(result.Signatures[0].SignerSubject);
            Assert.IsTrue(result.Signatures[0].SignerSubject!.Contains("Alice Signer"));
        }

        [TestMethod]
        public void SignDetached_Then_Verify_PreservesMessageBody()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage(body: "Body content to preserve.");

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = cert,
                PrivateKey = key,
            });

            MimeMessage signed = signer.SignDetached(message);
            SMimeVerificationResult result = new SMimeVerifier().Verify(signed);

            Assert.IsTrue(result.HasValidSignature);
            Assert.IsNotNull(result.Content);
            Assert.AreEqual("Body content to preserve.", result.Content!.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void Signer_MissingCertificate_Throws()
        {
            Assert.ThrowsException<SMimeException>(() =>
                new SMimeSigner(new SMimeSignerOptions
                {
                    SignerCertificate = null,
                    PrivateKey = System.Security.Cryptography.RSA.Create(2048),
                }));
        }

        [TestMethod]
        public void Signer_MissingPrivateKey_Throws()
        {
            (X509CertificateInfo cert, _) = SMimeTestCertificates.Create();

            Assert.ThrowsException<SMimeException>(() =>
                new SMimeSigner(new SMimeSignerOptions
                {
                    SignerCertificate = cert,
                    PrivateKey = null,
                }));
        }

        private static MimeMessage RebuildMultipartSigned(MimeMessage original, MimeEntity[] newParts)
        {
            var multipart = (Multipart)original.Body;
            var newMultipart = new Multipart(
                multipart.Headers,
                multipart.ContentType,
                multipart.ContentDisposition,
                multipart.ContentId,
                multipart.TransferEncoding,
                multipart.Boundary,
                newParts);

            return new MimeMessage(
                original.Headers,
                newMultipart,
                original.Subject,
                original.From,
                original.To,
                original.Cc,
                original.Bcc,
                original.ReplyTo,
                original.MessageId,
                original.Date,
                original.InReplyTo,
                original.References,
                original.TextBody,
                original.HtmlBody,
                original.Attachments);
        }
    }
}