namespace DRIT.Mail.Rfc.Crypto.UnitTest.X509
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Crypto.X509;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class X509CertificateReaderTests
    {
        [TestMethod]
        public void Read_ParsesVersion()
        {
            byte[] der = CreateTestCertificate(version: 3);
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.AreEqual(3, cert.Version);
        }

        [TestMethod]
        public void Read_ParsesSerialNumber()
        {
            byte[] der = CreateTestCertificate(serialNumber: new byte[] { 0x01, 0x02, 0x03 });
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            CollectionAssert.AreEqual(new byte[] { 0x01, 0x02, 0x03 }, cert.SerialNumber);
        }

        [TestMethod]
        public void Read_ParsesIssuer()
        {
            byte[] der = CreateTestCertificate(issuerCn: "Test CA");
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.IsTrue(cert.Issuer.Rfc4514String.Contains("CN=Test CA"));
        }

        [TestMethod]
        public void Read_ParsesSubject()
        {
            byte[] der = CreateTestCertificate(subjectCn: "John Doe");
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.IsTrue(cert.Subject.Rfc4514String.Contains("CN=John Doe"));
        }

        [TestMethod]
        public void Read_ParsesValidity()
        {
            var notBefore = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var notAfter = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            byte[] der = CreateTestCertificate(notBefore: notBefore, notAfter: notAfter);
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.AreEqual(notBefore, cert.NotBefore);
            Assert.AreEqual(notAfter, cert.NotAfter);
        }

        [TestMethod]
        public void Read_ParsesSubjectPublicKeyInfo()
        {
            RSAParameters keyParams = GenerateKey();
            byte[] der = CreateTestCertificate(keyParams: keyParams);
            X509CertificateInfo cert = X509CertificateReader.Read(der);

            Assert.AreEqual("1.2.840.113549.1.1.1", cert.SubjectPublicKeyInfo.Algorithm.Oid);
            Assert.IsNotNull(cert.SubjectPublicKeyInfo.PublicKey);
        }

        [TestMethod]
        public void Read_ParsesSignatureAlgorithm()
        {
            byte[] der = CreateTestCertificate();
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.AreEqual("1.2.840.113549.1.1.11", cert.SignatureAlgorithm.Oid);
        }

        [TestMethod]
        public void Read_RawDataMatchesInput()
        {
            byte[] der = CreateTestCertificate();
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            CollectionAssert.AreEqual(der, cert.RawData);
        }

        [TestMethod]
        public void Read_TbsRawDataIsSubset()
        {
            byte[] der = CreateTestCertificate();
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.IsTrue(cert.TbsRawData.Length > 0);
            Assert.IsTrue(cert.TbsRawData.Length < cert.RawData.Length);
        }

        [TestMethod]
        public void Read_PublicKeyMatchesInput()
        {
            RSAParameters keyParams = GenerateKey();
            byte[] der = CreateTestCertificate(keyParams: keyParams);
            X509CertificateInfo cert = X509CertificateReader.Read(der);

            RSAParameters readParams = RsaKeyReader.ReadPkcs1PublicKey(cert.SubjectPublicKeyInfo.PublicKey);
            Assert.AreEqual(ToHex(Normalize(keyParams.Modulus)), ToHex(Normalize(readParams.Modulus)));
            Assert.AreEqual(ToHex(Normalize(keyParams.Exponent)), ToHex(Normalize(readParams.Exponent)));
        }

        [TestMethod]
        public void Read_Rfc4514StringFormat()
        {
            byte[] der = CreateTestCertificate(
                issuerCn: "Test CA",
                subjectCn: "John Doe",
                subjectOrg: "Example Inc");
            X509CertificateInfo cert = X509CertificateReader.Read(der);

            string rfc4514 = cert.Subject.Rfc4514String;
            Assert.IsTrue(rfc4514.Contains("CN=John Doe"));
            Assert.IsTrue(rfc4514.Contains("O=Example Inc"));
        }

        [TestMethod]
        public void Read_IsValidNow_TrueForCurrentRange()
        {
            var notBefore = DateTime.UtcNow.AddDays(-1);
            var notAfter = DateTime.UtcNow.AddDays(1);
            byte[] der = CreateTestCertificate(notBefore: notBefore, notAfter: notAfter);
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.IsTrue(cert.IsValidNow);
        }

        [TestMethod]
        public void Read_IsValidNow_FalseForExpired()
        {
            var notBefore = DateTime.UtcNow.AddDays(-10);
            var notAfter = DateTime.UtcNow.AddDays(-1);
            byte[] der = CreateTestCertificate(notBefore: notBefore, notAfter: notAfter);
            X509CertificateInfo cert = X509CertificateReader.Read(der);
            Assert.IsFalse(cert.IsValidNow);
        }

        internal static byte[] CreateTestCertificate(
            int version = 3,
            byte[]? serialNumber = null,
            string issuerCn = "Test Issuer",
            string subjectCn = "Test Subject",
            string? subjectOrg = null,
            DateTime? notBefore = null,
            DateTime? notAfter = null,
            RSAParameters? keyParams = null)
        {
            serialNumber ??= new byte[] { 0x01 };
            notBefore ??= new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            notAfter ??= new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            keyParams ??= GenerateKey();

            byte[] spki = WriteSubjectPublicKeyInfo(keyParams.Value);
            byte[] issuerName = WriteName(issuerCn);
            byte[] subjectName = WriteName(subjectCn, subjectOrg);

            byte[] tbs = WriteTbsCertificate(
                version,
                serialNumber,
                issuerName,
                subjectName,
                notBefore.Value,
                notAfter.Value,
                spki);

            byte[] signature;
            using (RSA rsa = RSA.Create())
            {
                rsa.ImportParameters(keyParams.Value);
                signature = rsa.SignData(tbs, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }

            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteEncoded(tbs);
                WriteAlgorithmIdentifier(w, "1.2.840.113549.1.1.11");
                w.WriteBitString(signature);
            });
            return writer.ToArray();
        }

        private static byte[] WriteTbsCertificate(
            int version,
            byte[] serialNumber,
            byte[] issuerName,
            byte[] subjectName,
            DateTime notBefore,
            DateTime notAfter,
            byte[] spki)
        {
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteExplicit(0, versionWriter => versionWriter.WriteInt32(version - 1));
                w.WriteInteger(serialNumber);
                WriteAlgorithmIdentifier(w, "1.2.840.113549.1.1.11");
                w.WriteEncoded(issuerName);
                w.WriteSequence(validity =>
                {
                    WriteTime(validity, notBefore);
                    WriteTime(validity, notAfter);
                });
                w.WriteEncoded(subjectName);
                w.WriteEncoded(spki);
            });
            return writer.ToArray();
        }

        private static byte[] WriteName(string cn, string? org = null)
        {
            var writer = new AsnWriter();
            writer.WriteSequence(seq =>
            {
                seq.WriteSet(rdn =>
                {
                    rdn.WriteSequence(atv =>
                    {
                        atv.WriteOid(X509NameOids.CommonName);
                        atv.WriteUtf8String(cn);
                    });
                });

                if (org != null)
                {
                    seq.WriteSet(rdn =>
                    {
                        rdn.WriteSequence(atv =>
                        {
                            atv.WriteOid(X509NameOids.Organization);
                            atv.WriteUtf8String(org);
                        });
                    });
                }
            });
            return writer.ToArray();
        }

        private static byte[] WriteSubjectPublicKeyInfo(RSAParameters p)
        {
            byte[] pkcs1 = WritePkcs1PublicKey(p);
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteSequence(alg =>
                {
                    alg.WriteOid("1.2.840.113549.1.1.1");
                    alg.WriteNull();
                });
                w.WriteBitString(pkcs1);
            });
            return writer.ToArray();
        }

        private static byte[] WritePkcs1PublicKey(RSAParameters p)
        {
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInteger(p.Modulus!);
                w.WriteInteger(p.Exponent!);
            });
            return writer.ToArray();
        }

        private static void WriteAlgorithmIdentifier(AsnWriter writer, string oid)
        {
            writer.WriteSequence(w =>
            {
                w.WriteOid(oid);
                w.WriteNull();
            });
        }

        private static void WriteTime(AsnWriter writer, DateTime time)
        {
            if (time.Year < 2050)
            {
                writer.WriteUtcTime(time);
            }
            else
            {
                writer.WriteGeneralizedTime(time);
            }
        }

        private static RSAParameters GenerateKey()
        {
            using RSA rsa = RSA.Create(2048);
            return rsa.ExportParameters(true);
        }

        private static string ToHex(byte[]? bytes)
        {
            if (bytes == null)
            {
                return "null";
            }

            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("X2"));
            }

            return sb.ToString();
        }

        private static byte[] Normalize(byte[]? bytes)
        {
            if (bytes == null || bytes.Length <= 1)
            {
                return bytes ?? Array.Empty<byte>();
            }

            int start = 0;
            while (start < bytes.Length - 1 && bytes[start] == 0x00)
            {
                start++;
            }

            if (start == 0)
            {
                return bytes;
            }

            byte[] result = new byte[bytes.Length - start];
            Array.Copy(bytes, start, result, 0, result.Length);
            return result;
        }
    }
}