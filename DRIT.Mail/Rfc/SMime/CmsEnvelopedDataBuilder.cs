namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto;
    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Creates CMS EnvelopedData structures for S/MIME encryption (RFC 5652 §6,
    ///     RFC 5751 §3.3, RFC 3565). Uses AES-CBC for content encryption and RSA key
    ///     transport (PKCS#1 v1.5) for each recipient.
    /// </summary>
    internal static class CmsEnvelopedDataBuilder
    {
        private const int AesBlockSize = 16;

        /// <summary>
        ///     Creates a CMS EnvelopedData structure wrapping the given content, encrypted
        ///     for the given recipients. Returns the DER-encoded ContentInfo bytes.
        /// </summary>
        public static byte[] Create(
            byte[] content,
            IReadOnlyList<X509CertificateInfo> recipients,
            SMimeEncryptionAlgorithm algorithm)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            if (recipients == null || recipients.Count == 0)
            {
                throw new ArgumentException("At least one recipient certificate is required.", nameof(recipients));
            }

            string encryptionOid = SMimeAlgorithmMap.GetEncryptionOid(algorithm);
            int keySizeBits = SMimeAlgorithmMap.GetKeySize(algorithm);
            int keySizeBytes = keySizeBits / 8;

            byte[] contentEncryptionKey = GenerateRandomBytes(keySizeBytes);
            byte[] iv = GenerateRandomBytes(AesBlockSize);

            byte[] encryptedContent = AesCbcEncrypt(content, contentEncryptionKey, iv);

            var recipientInfos = new List<RecipientInfo>();
            foreach (var recipientCert in recipients)
            {
                byte[] encryptedKey = EncryptContentEncryptionKey(contentEncryptionKey, recipientCert);

                var recipientInfo = new RecipientInfo(
                    version: 0,
                    rid: new SignerIdentifier(recipientCert.Issuer.RawData, recipientCert.SerialNumber),
                    keyEncryptionAlgorithm: new AlgorithmIdentifier(CmsOids.RsaEncryption, WriteNull()),
                    encryptedKey: encryptedKey);

                recipientInfos.Add(recipientInfo);
            }

            // Clear the content-encryption key from memory as soon as possible.
            Array.Clear(contentEncryptionKey, 0, contentEncryptionKey.Length);

            var encryptedContentInfo = new EncryptedContentInfo(
                CmsOids.Data,
                new AlgorithmIdentifier(encryptionOid, WriteOctetString(iv)),
                encryptedContent);

            var envelopedData = new EnvelopedData(
                version: 0,
                recipientInfos: recipientInfos,
                encryptedContentInfo: encryptedContentInfo);

            byte[] envelopedDataDer = CmsWriter.WriteEnvelopedData(envelopedData);
            return CmsWriter.WriteContentInfo(CmsOids.EnvelopedData, envelopedDataDer);
        }

        private static byte[] AesCbcEncrypt(byte[] content, byte[] key, byte[] iv)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                {
                    return encryptor.TransformFinalBlock(content, 0, content.Length);
                }
            }
        }

        private static byte[] EncryptContentEncryptionKey(byte[] contentEncryptionKey, X509CertificateInfo recipientCert)
        {
            RSAParameters publicParams = RsaKeyReader.ReadPkcs1PublicKey(recipientCert.SubjectPublicKeyInfo.PublicKey);

            using (RSA rsa = RSA.Create())
            {
                rsa.ImportParameters(publicParams);
                return rsa.Encrypt(contentEncryptionKey, RSAEncryptionPadding.Pkcs1);
            }
        }

        private static byte[] GenerateRandomBytes(int count)
        {
            byte[] bytes = new byte[count];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            return bytes;
        }

        private static byte[] WriteNull()
        {
            var writer = new AsnWriter();
            writer.WriteNull();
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