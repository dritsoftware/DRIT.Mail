namespace DRIT.Mail.Rfc.Crypto.UnitTest.Cms
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Crypto.UnitTest.X509;
    using DRIT.Mail.Rfc.Crypto.X509;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class CmsRoundTripTests
    {
        [TestMethod]
        public void SignedData_Detached_RoundTrip()
        {
            var signedData = CreateTestSignedData(detached: true);
            byte[] der = CmsWriter.WriteSignedData(signedData);
            SignedData read = CmsReader.ReadSignedData(der);

            Assert.AreEqual(signedData.Version, read.Version);
            Assert.AreEqual(signedData.DigestAlgorithms.Count, read.DigestAlgorithms.Count);
            Assert.AreEqual(CmsOids.Sha256, read.DigestAlgorithms[0].Oid);
            Assert.IsFalse(read.EncapContentInfo.HasContent);
            Assert.AreEqual(signedData.Certificates.Count, read.Certificates.Count);
            Assert.AreEqual(signedData.SignerInfos.Count, read.SignerInfos.Count);
        }

        [TestMethod]
        public void SignedData_Opaque_RoundTrip()
        {
            byte[] content = Encoding.UTF8.GetBytes("Hello, signed world!");
            var signedData = CreateTestSignedData(detached: false, content: content);
            byte[] der = CmsWriter.WriteSignedData(signedData);
            SignedData read = CmsReader.ReadSignedData(der);

            Assert.IsTrue(read.EncapContentInfo.HasContent);
            CollectionAssert.AreEqual(content, read.EncapContentInfo.Content);
        }

        [TestMethod]
        public void SignedData_SignerInfo_RoundTrip()
        {
            var signedData = CreateTestSignedData(detached: true);
            byte[] der = CmsWriter.WriteSignedData(signedData);
            SignedData read = CmsReader.ReadSignedData(der);

            SignerInfo original = signedData.SignerInfos[0];
            SignerInfo readSigner = read.SignerInfos[0];

            Assert.AreEqual(original.Version, readSigner.Version);
            Assert.AreEqual(original.Sid.Type, readSigner.Sid.Type);
            Assert.AreEqual(original.DigestAlgorithm.Oid, readSigner.DigestAlgorithm.Oid);
            Assert.AreEqual(original.SignatureAlgorithm.Oid, readSigner.SignatureAlgorithm.Oid);
            CollectionAssert.AreEqual(original.Signature, readSigner.Signature);
        }

        [TestMethod]
        public void SignedData_SignedAttributes_RoundTrip()
        {
            var signedData = CreateTestSignedData(detached: true, includeSignedAttrs: true);
            byte[] der = CmsWriter.WriteSignedData(signedData);
            SignedData read = CmsReader.ReadSignedData(der);

            SignerInfo readSigner = read.SignerInfos[0];
            Assert.IsNotNull(readSigner.SignedAttributes);
            Assert.IsTrue(readSigner.SignedAttributes!.Count > 0);
        }

        [TestMethod]
        public void SignedData_SignerIdentifier_IssuerAndSerial_RoundTrip()
        {
            var signedData = CreateTestSignedData(detached: true);
            byte[] der = CmsWriter.WriteSignedData(signedData);
            SignedData read = CmsReader.ReadSignedData(der);

            SignerInfo readSigner = read.SignerInfos[0];
            Assert.AreEqual(SignerIdentifierType.IssuerAndSerialNumber, readSigner.Sid.Type);
            Assert.IsNotNull(readSigner.Sid.IssuerName);
            Assert.IsNotNull(readSigner.Sid.SerialNumber);
        }

        [TestMethod]
        public void SignedData_Certificates_RoundTrip()
        {
            var signedData = CreateTestSignedData(detached: true);
            byte[] der = CmsWriter.WriteSignedData(signedData);
            SignedData read = CmsReader.ReadSignedData(der);

            Assert.AreEqual(1, read.Certificates.Count);
            X509CertificateInfo cert = X509CertificateReader.Read(read.Certificates[0]);
            Assert.IsTrue(cert.Subject.Rfc4514String.Contains("Test Subject"));
        }

        [TestMethod]
        public void EnvelopedData_RoundTrip()
        {
            var envelopedData = CreateTestEnvelopedData();
            byte[] der = CmsWriter.WriteEnvelopedData(envelopedData);
            EnvelopedData read = CmsReader.ReadEnvelopedData(der);

            Assert.AreEqual(envelopedData.Version, read.Version);
            Assert.AreEqual(envelopedData.RecipientInfos.Count, read.RecipientInfos.Count);
            Assert.AreEqual(envelopedData.EncryptedContentInfo.ContentType, read.EncryptedContentInfo.ContentType);
        }

        [TestMethod]
        public void EnvelopedData_RecipientInfo_RoundTrip()
        {
            var envelopedData = CreateTestEnvelopedData();
            byte[] der = CmsWriter.WriteEnvelopedData(envelopedData);
            EnvelopedData read = CmsReader.ReadEnvelopedData(der);

            RecipientInfo original = envelopedData.RecipientInfos[0];
            RecipientInfo readRecipient = read.RecipientInfos[0];

            Assert.AreEqual(original.Version, readRecipient.Version);
            Assert.AreEqual(original.Rid.Type, readRecipient.Rid.Type);
            Assert.AreEqual(original.KeyEncryptionAlgorithm.Oid, readRecipient.KeyEncryptionAlgorithm.Oid);
            CollectionAssert.AreEqual(original.EncryptedKey, readRecipient.EncryptedKey);
        }

        [TestMethod]
        public void EnvelopedData_EncryptedContent_RoundTrip()
        {
            var envelopedData = CreateTestEnvelopedData();
            byte[] der = CmsWriter.WriteEnvelopedData(envelopedData);
            EnvelopedData read = CmsReader.ReadEnvelopedData(der);

            CollectionAssert.AreEqual(
                envelopedData.EncryptedContentInfo.EncryptedContent,
                read.EncryptedContentInfo.EncryptedContent);
        }

        [TestMethod]
        public void ContentInfo_SignedData_RoundTrip()
        {
            var signedData = CreateTestSignedData(detached: true);
            byte[] signedDataDer = CmsWriter.WriteSignedData(signedData);
            byte[] contentInfoDer = CmsWriter.WriteContentInfo(CmsOids.SignedData, signedDataDer);

            ContentInfo contentInfo = CmsReader.ReadContentInfo(contentInfoDer);
            Assert.AreEqual(CmsOids.SignedData, contentInfo.ContentType);
            Assert.IsNotNull(contentInfo.Content);

            SignedData read = CmsReader.ReadSignedData(contentInfo.Content!);
            Assert.AreEqual(signedData.Version, read.Version);
        }

        [TestMethod]
        public void ContentInfo_EnvelopedData_RoundTrip()
        {
            var envelopedData = CreateTestEnvelopedData();
            byte[] envelopedDataDer = CmsWriter.WriteEnvelopedData(envelopedData);
            byte[] contentInfoDer = CmsWriter.WriteContentInfo(CmsOids.EnvelopedData, envelopedDataDer);

            ContentInfo contentInfo = CmsReader.ReadContentInfo(contentInfoDer);
            Assert.AreEqual(CmsOids.EnvelopedData, contentInfo.ContentType);

            EnvelopedData read = CmsReader.ReadEnvelopedData(contentInfo.Content!);
            Assert.AreEqual(envelopedData.Version, read.Version);
        }

        [TestMethod]
        public void SignedData_MultipleSigners_RoundTrip()
        {
            var signedData = CreateTestSignedDataWithMultipleSigners();
            byte[] der = CmsWriter.WriteSignedData(signedData);
            SignedData read = CmsReader.ReadSignedData(der);

            Assert.AreEqual(2, read.SignerInfos.Count);
        }

        [TestMethod]
        public void EnvelopedData_MultipleRecipients_RoundTrip()
        {
            var envelopedData = CreateTestEnvelopedDataWithMultipleRecipients();
            byte[] der = CmsWriter.WriteEnvelopedData(envelopedData);
            EnvelopedData read = CmsReader.ReadEnvelopedData(der);

            Assert.AreEqual(2, read.RecipientInfos.Count);
        }

        internal static SignedData CreateTestSignedData(bool detached, byte[]? content = null, bool includeSignedAttrs = false)
        {
            RSAParameters keyParams = GenerateKey();
            byte[] certDer = X509CertificateReaderTests.CreateTestCertificate(keyParams: keyParams);
            X509CertificateInfo cert = X509CertificateReader.Read(certDer);

            byte[]? encapContent = detached ? null : (content ?? Encoding.UTF8.GetBytes("test content"));
            var encapContentInfo = new EncapsulatedContentInfo(CmsOids.Data, encapContent);

            var digestAlgs = new List<AlgorithmIdentifier>
            {
                new AlgorithmIdentifier(CmsOids.Sha256, WriteNull()),
            };

            byte[] signature;
            using (RSA rsa = RSA.Create())
            {
                rsa.ImportParameters(keyParams);
                byte[] toSign = Encoding.UTF8.GetBytes("dummy signature data");
                signature = rsa.SignData(toSign, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }

            var signerIdentifier = new SignerIdentifier(cert.Issuer.RawData, cert.SerialNumber);

            List<CmsAttribute>? signedAttrs = null;
            if (includeSignedAttrs)
            {
                signedAttrs = new List<CmsAttribute>
                {
                    new CmsAttribute(CmsOids.ContentTypeAttr, new[] { WriteOidValue(CmsOids.Data) }),
                    new CmsAttribute(CmsOids.MessageDigestAttr, new[] { WriteOctetStringValue(new byte[] { 0x01, 0x02, 0x03 }) }),
                };
            }

            var signerInfo = new SignerInfo(
                version: 1,
                sid: signerIdentifier,
                digestAlgorithm: new AlgorithmIdentifier(CmsOids.Sha256, WriteNull()),
                signedAttributes: signedAttrs,
                signatureAlgorithm: new AlgorithmIdentifier(CmsOids.Sha256WithRsa, WriteNull()),
                signature: signature,
                unsignedAttributes: null);

            return new SignedData(
                version: 1,
                digestAlgorithms: digestAlgs,
                encapContentInfo: encapContentInfo,
                certificates: new List<byte[]> { certDer },
                signerInfos: new List<SignerInfo> { signerInfo });
        }

        internal static SignedData CreateTestSignedDataWithMultipleSigners()
        {
            RSAParameters key1 = GenerateKey();
            RSAParameters key2 = GenerateKey();
            byte[] cert1Der = X509CertificateReaderTests.CreateTestCertificate(keyParams: key1, subjectCn: "Signer 1");
            byte[] cert2Der = X509CertificateReaderTests.CreateTestCertificate(keyParams: key2, subjectCn: "Signer 2");
            X509CertificateInfo cert1 = X509CertificateReader.Read(cert1Der);
            X509CertificateInfo cert2 = X509CertificateReader.Read(cert2Der);

            byte[] sig1, sig2;
            using (RSA rsa1 = RSA.Create())
            {
                rsa1.ImportParameters(key1);
                sig1 = rsa1.SignData(new byte[] { 0x01 }, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }

            using (RSA rsa2 = RSA.Create())
            {
                rsa2.ImportParameters(key2);
                sig2 = rsa2.SignData(new byte[] { 0x02 }, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }

            var signer1 = new SignerInfo(
                1,
                new SignerIdentifier(cert1.Issuer.RawData, cert1.SerialNumber),
                new AlgorithmIdentifier(CmsOids.Sha256, WriteNull()),
                null,
                new AlgorithmIdentifier(CmsOids.Sha256WithRsa, WriteNull()),
                sig1,
                null);

            var signer2 = new SignerInfo(
                1,
                new SignerIdentifier(cert2.Issuer.RawData, cert2.SerialNumber),
                new AlgorithmIdentifier(CmsOids.Sha256, WriteNull()),
                null,
                new AlgorithmIdentifier(CmsOids.Sha256WithRsa, WriteNull()),
                sig2,
                null);

            return new SignedData(
                1,
                new List<AlgorithmIdentifier> { new AlgorithmIdentifier(CmsOids.Sha256, WriteNull()) },
                new EncapsulatedContentInfo(CmsOids.Data, null),
                new List<byte[]> { cert1Der, cert2Der },
                new List<SignerInfo> { signer1, signer2 });
        }

        internal static EnvelopedData CreateTestEnvelopedData()
        {
            RSAParameters keyParams = GenerateKey();
            byte[] certDer = X509CertificateReaderTests.CreateTestCertificate(keyParams: keyParams);
            X509CertificateInfo cert = X509CertificateReader.Read(certDer);

            byte[] encryptedKey;
            using (RSA rsa = RSA.Create())
            {
                rsa.ImportParameters(keyParams);
                encryptedKey = rsa.Encrypt(new byte[] { 0x01, 0x02, 0x03, 0x04 }, RSAEncryptionPadding.Pkcs1);
            }

            var recipientInfo = new RecipientInfo(
                version: 0,
                rid: new SignerIdentifier(cert.Issuer.RawData, cert.SerialNumber),
                keyEncryptionAlgorithm: new AlgorithmIdentifier(CmsOids.RsaEncryption, WriteNull()),
                encryptedKey: encryptedKey);

            byte[] iv = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(iv);
            }

            byte[] encryptedContent = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(encryptedContent);
            }

            var encryptedContentInfo = new EncryptedContentInfo(
                CmsOids.Data,
                new AlgorithmIdentifier(CmsOids.Aes256Cbc, WriteOctetString(iv)),
                encryptedContent);

            return new EnvelopedData(0, new List<RecipientInfo> { recipientInfo }, encryptedContentInfo);
        }

        internal static EnvelopedData CreateTestEnvelopedDataWithMultipleRecipients()
        {
            RSAParameters key1 = GenerateKey();
            RSAParameters key2 = GenerateKey();
            byte[] cert1Der = X509CertificateReaderTests.CreateTestCertificate(keyParams: key1, subjectCn: "Recipient 1");
            byte[] cert2Der = X509CertificateReaderTests.CreateTestCertificate(keyParams: key2, subjectCn: "Recipient 2");
            X509CertificateInfo cert1 = X509CertificateReader.Read(cert1Der);
            X509CertificateInfo cert2 = X509CertificateReader.Read(cert2Der);

            byte[] encKey1, encKey2;
            using (RSA rsa1 = RSA.Create())
            {
                rsa1.ImportParameters(key1);
                encKey1 = rsa1.Encrypt(new byte[] { 0xAA }, RSAEncryptionPadding.Pkcs1);
            }

            using (RSA rsa2 = RSA.Create())
            {
                rsa2.ImportParameters(key2);
                encKey2 = rsa2.Encrypt(new byte[] { 0xBB }, RSAEncryptionPadding.Pkcs1);
            }

            var rec1 = new RecipientInfo(0, new SignerIdentifier(cert1.Issuer.RawData, cert1.SerialNumber),
                new AlgorithmIdentifier(CmsOids.RsaEncryption, WriteNull()), encKey1);
            var rec2 = new RecipientInfo(0, new SignerIdentifier(cert2.Issuer.RawData, cert2.SerialNumber),
                new AlgorithmIdentifier(CmsOids.RsaEncryption, WriteNull()), encKey2);

            byte[] iv = new byte[16];
            byte[] content = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(iv);
                rng.GetBytes(content);
            }

            var eci = new EncryptedContentInfo(CmsOids.Data,
                new AlgorithmIdentifier(CmsOids.Aes256Cbc, WriteOctetString(iv)), content);

            return new EnvelopedData(0, new List<RecipientInfo> { rec1, rec2 }, eci);
        }

        private static RSAParameters GenerateKey()
        {
            using RSA rsa = RSA.Create(2048);
            return rsa.ExportParameters(true);
        }

        private static byte[] WriteNull()
        {
            var writer = new AsnWriter();
            writer.WriteNull();
            return writer.ToArray();
        }

        private static byte[] WriteOidValue(string oid)
        {
            var writer = new AsnWriter();
            writer.WriteOid(oid);
            return writer.ToArray();
        }

        private static byte[] WriteOctetStringValue(byte[] value)
        {
            var writer = new AsnWriter();
            writer.WriteOctetString(value);
            return writer.ToArray();
        }

        private static byte[] WriteOctetString(byte[] value)
        {
            var writer = new AsnWriter();
            writer.WriteOctetString(value);
            return writer.ToArray();
        }
    }
}