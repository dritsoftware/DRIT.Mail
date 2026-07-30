namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;

    using DRIT.Mail.Rfc.Crypto.X509;
    using DRIT.Mail.Rfc.Mime;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class SMimeEncryptorDecryptorTests
    {
        [TestMethod]
        public void Encrypt_Then_Decrypt_RoundTrip_Aes256()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions
            {
                Algorithm = SMimeEncryptionAlgorithm.Aes256Cbc,
            });

            MimeMessage encrypted = encryptor.Encrypt(message, cert);

            var decryptor = new SMimeDecryptor();
            MimeMessage decrypted = decryptor.Decrypt(encrypted, key, cert);

            Assert.AreEqual(message.Subject, decrypted.Subject);
            Assert.AreEqual(message.TextBody, decrypted.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void Encrypt_Then_Decrypt_RoundTrip_Aes128()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions
            {
                Algorithm = SMimeEncryptionAlgorithm.Aes128Cbc,
            });

            MimeMessage encrypted = encryptor.Encrypt(message, cert);
            MimeMessage decrypted = new SMimeDecryptor().Decrypt(encrypted, key, cert);

            Assert.AreEqual(message.Subject, decrypted.Subject);
            Assert.AreEqual(message.TextBody, decrypted.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void Encrypt_Then_Decrypt_RoundTrip_Aes192()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions
            {
                Algorithm = SMimeEncryptionAlgorithm.Aes192Cbc,
            });

            MimeMessage encrypted = encryptor.Encrypt(message, cert);
            MimeMessage decrypted = new SMimeDecryptor().Decrypt(encrypted, key, cert);

            Assert.AreEqual(message.TextBody, decrypted.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void Encrypt_ProducesApplicationPkcs7Mime()
        {
            (X509CertificateInfo cert, _) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());
            MimeMessage encrypted = encryptor.Encrypt(message, cert);

            Assert.AreEqual("application", encrypted.Body.ContentType.MediaType);
            Assert.AreEqual("pkcs7-mime", encrypted.Body.ContentType.MediaSubtype);
            Assert.AreEqual("enveloped-data", encrypted.Body.ContentType.Parameters["smime-type"]);
        }

        [TestMethod]
        public void Encrypt_Then_Decrypt_MultipleRecipients()
        {
            (X509CertificateInfo cert1, var key1) = SMimeTestCertificates.Create(subjectCn: "Recipient 1");
            (X509CertificateInfo cert2, var key2) = SMimeTestCertificates.Create(subjectCn: "Recipient 2");
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());
            MimeMessage encrypted = encryptor.Encrypt(message, cert1, cert2);

            // Both recipients should be able to decrypt.
            MimeMessage decrypted1 = new SMimeDecryptor().Decrypt(encrypted, key1, cert1);
            MimeMessage decrypted2 = new SMimeDecryptor().Decrypt(encrypted, key2, cert2);

            Assert.AreEqual(message.TextBody, decrypted1.TextBody!.TrimEnd());
            Assert.AreEqual(message.TextBody, decrypted2.TextBody!.TrimEnd());
        }

        [TestMethod]
        public void Decrypt_WithWrongKey_Throws()
        {
            (X509CertificateInfo cert1, _) = SMimeTestCertificates.Create(subjectCn: "Recipient 1");
            (X509CertificateInfo cert2, var key2) = SMimeTestCertificates.Create(subjectCn: "Recipient 2");
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());
            MimeMessage encrypted = encryptor.Encrypt(message, cert1);

            // Decrypting with a key that does not match any recipient should fail.
            Assert.ThrowsException<SMimeException>(() =>
                new SMimeDecryptor().Decrypt(encrypted, key2, cert2));
        }

        [TestMethod]
        public void Decrypt_NonEncryptedMessage_Throws()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();

            Assert.ThrowsException<SMimeException>(() =>
                new SMimeDecryptor().Decrypt(message, key, cert));
        }

        [TestMethod]
        public void Encrypt_NoRecipients_Throws()
        {
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage();
            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());

            Assert.ThrowsException<ArgumentException>(() => encryptor.Encrypt(message));
        }

        [TestMethod]
        public void Encrypt_Then_Decrypt_PreservesBody()
        {
            (X509CertificateInfo cert, var key) = SMimeTestCertificates.Create();
            MimeMessage message = SMimeTestMessages.CreateSimpleMessage(
                body: "Multi-line\r\nencrypted body\r\nwith ASCII content.");

            var encryptor = new SMimeEncryptor(new SMimeEncryptionOptions());
            MimeMessage encrypted = encryptor.Encrypt(message, cert);
            MimeMessage decrypted = new SMimeDecryptor().Decrypt(encrypted, key, cert);

            Assert.AreEqual(message.TextBody, decrypted.TextBody!.TrimEnd());
        }
    }
}