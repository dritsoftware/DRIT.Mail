namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SMimeCombinedTests
    {
        [TestMethod]
        public void SignThenEncrypt_Then_DecryptThenVerify()
        {
            (X509CertificateInfo signerCert, var signerKey) = SMimeTestCertificates.Create(subjectCn: "Signer");
            (X509CertificateInfo recipientCert, var recipientKey) = SMimeTestCertificates.Create(subjectCn: "Recipient");
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage(body: "Sign then encrypt content.");

            // Step 1: Sign the message (detached).
            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = signerCert,
                PrivateKey = signerKey,
            });
            MimeMessage signed = signer.SignDetached(message);

            // Step 2: Encrypt the signed message for the recipient.
            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());
            MimeMessage encrypted = encryptor.Encrypt(signed, recipientCert);

            // Verify the outer message is encrypted, not signed.
            Assert.AreEqual("application", encrypted.Body.ContentType.MediaType);
            Assert.AreEqual("pkcs7-mime", encrypted.Body.ContentType.MediaSubtype);

            // Step 3: Decrypt the encrypted message.
            var decryptor = new SMimeDecryptor();
            MimeMessage decrypted = decryptor.Decrypt(encrypted, recipientKey, recipientCert);

            // The decrypted message should be the signed message.
            // Step 4: Verify the signature on the decrypted message.
            var verifier = new SMimeVerifier();
            SMimeVerificationResult result = verifier.Verify(decrypted);

            Assert.IsTrue(result.IsSigned);
            Assert.IsTrue(result.HasValidSignature);
            Assert.IsNotNull(result.Content);
            Assert.AreEqual(message.TextBody, result.Content!.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void SignOpaqueThenEncrypt_Then_DecryptThenVerify()
        {
            (X509CertificateInfo signerCert, var signerKey) = SMimeTestCertificates.Create(subjectCn: "Signer");
            (X509CertificateInfo recipientCert, var recipientKey) = SMimeTestCertificates.Create(subjectCn: "Recipient");
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage(body: "Opaque sign then encrypt.");

            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = signerCert,
                PrivateKey = signerKey,
            });
            MimeMessage signed = signer.SignOpaque(message);

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());
            MimeMessage encrypted = encryptor.Encrypt(signed, recipientCert);

            MimeMessage decrypted = new SMimeDecryptor().Decrypt(encrypted, recipientKey, recipientCert);
            SMimeVerificationResult result = new SMimeVerifier().Verify(decrypted);

            Assert.IsTrue(result.HasValidSignature);
            Assert.IsNotNull(result.Content);
            Assert.AreEqual(message.TextBody, result.Content!.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void EncryptThenSign_Then_VerifyThenDecrypt()
        {
            (X509CertificateInfo signerCert, var signerKey) = SMimeTestCertificates.Create(subjectCn: "Signer");
            (X509CertificateInfo recipientCert, var recipientKey) = SMimeTestCertificates.Create(subjectCn: "Recipient");
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage(body: "Encrypt then sign content.");

            // Step 1: Encrypt the message.
            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());
            MimeMessage encrypted = encryptor.Encrypt(message, recipientCert);

            // Step 2: Sign the encrypted message (detached).
            var signer = new SMimeSigner(new SMimeSignerOptions
            {
                SignerCertificate = signerCert,
                PrivateKey = signerKey,
            });
            MimeMessage signed = signer.SignDetached(encrypted);

            // Step 3: Verify the signature.
            var verifier = new SMimeVerifier();
            SMimeVerificationResult verifyResult = verifier.Verify(signed);
            Assert.IsTrue(verifyResult.HasValidSignature);
            Assert.IsNotNull(verifyResult.Content);

            // Step 4: Decrypt the verified content.
            MimeMessage decrypted = new SMimeDecryptor().Decrypt(verifyResult.Content!, recipientKey, recipientCert);
            Assert.AreEqual(message.TextBody, decrypted.TextBody!.TrimEnd());
        }
    }
}