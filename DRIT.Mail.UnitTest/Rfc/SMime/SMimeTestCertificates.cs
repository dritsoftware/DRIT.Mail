namespace DRIT.Mail.Rfc.SMime.UnitTest
{
    using System;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto.Asn1;
    using DRIT.Mail.Rfc.Crypto.Cms;
    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Generates self-signed test certificates and RSA keys for S/MIME unit tests.
    ///     Mirrors the helper in X509CertificateReaderTests but exposes the private key.
    /// </summary>
    internal static class SMimeTestCertificates
    {
        /// <summary>
        ///     Creates a self-signed test certificate with a fresh 2048-bit RSA key. Returns
        ///     both the parsed certificate and the RSA private key.
        /// </summary>
        public static (X509CertificateInfo cert, RSA privateKey) Create(
            string subjectCn = "Test Subject",
            DateTime? notBefore = null,
            DateTime? notAfter = null)
        {
            notBefore ??= DateTime.UtcNow.AddDays(-1);
            notAfter ??= DateTime.UtcNow.AddDays(1);

            using RSA rsa = RSA.Create(2048);
            RSAParameters keyParams = rsa.ExportParameters(true);

            byte[] der = CreateCertificate(keyParams, subjectCn, notBefore.Value, notAfter.Value);
            X509CertificateInfo cert = X509CertificateReader.Read(der);

            RSA privateKey = RSA.Create();
            privateKey.ImportParameters(keyParams);
            return (cert, privateKey);
        }

        private static byte[] CreateCertificate(RSAParameters keyParams, string subjectCn, DateTime notBefore, DateTime notAfter)
        {
            byte[] spki = WriteSubjectPublicKeyInfo(keyParams);
            byte[] issuerName = WriteName(subjectCn);
            byte[] subjectName = WriteName(subjectCn);

            byte[] tbs = WriteTbsCertificate(
                serialNumber: new byte[] { 0x01 },
                issuerName: issuerName,
                subjectName: subjectName,
                notBefore: notBefore,
                notAfter: notAfter,
                spki: spki);

            byte[] signature;
            using (RSA rsa = RSA.Create())
            {
                rsa.ImportParameters(keyParams);
                signature = rsa.SignData(tbs, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }

            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteEncoded(tbs);
                WriteAlgorithmIdentifier(w, CmsOids.Sha256WithRsa);
                w.WriteBitString(signature);
            });
            return writer.ToArray();
        }

        private static byte[] WriteTbsCertificate(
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
                w.WriteExplicit(0, versionWriter => versionWriter.WriteInt32(2));
                w.WriteInteger(serialNumber);
                WriteAlgorithmIdentifier(w, CmsOids.Sha256WithRsa);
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

        private static byte[] WriteName(string cn)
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
                    alg.WriteOid(CmsOids.RsaEncryption);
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
    }
}