namespace DRIT.Mail.Rfc.Crypto.UnitTest
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class RsaKeyReaderTests
    {
        [TestMethod]
        public void ReadPkcs1PrivateKey_RoundTrip()
        {
            RSAParameters parameters = GenerateKey();
            byte[] der = WritePkcs1PrivateKey(parameters);
            string pem = PemEncoding.Write("RSA PRIVATE KEY", der);

            RSAParameters read = RsaKeyReader.ReadPrivateKeyFromPem(pem);
            AssertParametersEqual(parameters, read);
        }

        [TestMethod]
        public void ReadPkcs8PrivateKey_RoundTrip()
        {
            RSAParameters parameters = GenerateKey();
            byte[] der = WritePkcs8PrivateKey(parameters);
            string pem = PemEncoding.Write("PRIVATE KEY", der);

            RSAParameters read = RsaKeyReader.ReadPrivateKeyFromPem(pem);
            AssertParametersEqual(parameters, read);
        }

        [TestMethod]
        public void ReadPkcs1PublicKey_RoundTrip()
        {
            RSAParameters parameters = GenerateKey();
            byte[] der = WritePkcs1PublicKey(parameters);
            string pem = PemEncoding.Write("RSA PUBLIC KEY", der);

            RSAParameters read = RsaKeyReader.ReadPublicKeyFromPem(pem);
            Assert.AreEqual(ToHex(Normalize(parameters.Modulus)), ToHex(Normalize(read.Modulus)));
            Assert.AreEqual(ToHex(Normalize(parameters.Exponent)), ToHex(Normalize(read.Exponent)));
        }

        [TestMethod]
        public void ReadSubjectPublicKeyInfo_RoundTrip()
        {
            RSAParameters parameters = GenerateKey();
            byte[] der = WriteSubjectPublicKeyInfo(parameters);
            string pem = PemEncoding.Write("PUBLIC KEY", der);

            RSAParameters read = RsaKeyReader.ReadPublicKeyFromPem(pem);
            Assert.AreEqual(ToHex(Normalize(parameters.Modulus)), ToHex(Normalize(read.Modulus)));
            Assert.AreEqual(ToHex(Normalize(parameters.Exponent)), ToHex(Normalize(read.Exponent)));
        }

        [TestMethod]
        public void CreateFromPrivateKeyPem_ReturnsWorkingRsa()
        {
            RSAParameters parameters = GenerateKey();
            byte[] der = WritePkcs1PrivateKey(parameters);
            string pem = PemEncoding.Write("RSA PRIVATE KEY", der);

            using RSA rsa = RsaKeyReader.CreateFromPrivateKeyPem(pem);
            Assert.IsNotNull(rsa);

            byte[] data = Encoding.UTF8.GetBytes("test data");
            byte[] signature = rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            Assert.IsTrue(rsa.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
        }

        [TestMethod]
        public void ReadPrivateKey_WrongLabel_Throws()
        {
            RSAParameters parameters = GenerateKey();
            byte[] der = WritePkcs1PublicKey(parameters);
            string pem = PemEncoding.Write("RSA PUBLIC KEY", der);

            Assert.ThrowsException<CryptoException>(() => RsaKeyReader.ReadPrivateKeyFromPem(pem));
        }

        [TestMethod]
        public void ReadPublicKey_WrongLabel_Throws()
        {
            RSAParameters parameters = GenerateKey();
            byte[] der = WritePkcs1PrivateKey(parameters);
            string pem = PemEncoding.Write("RSA PRIVATE KEY", der);

            Assert.ThrowsException<CryptoException>(() => RsaKeyReader.ReadPublicKeyFromPem(pem));
        }

        [TestMethod]
        public void Read_NoPemBlock_Throws()
        {
            Assert.ThrowsException<CryptoException>(() => RsaKeyReader.ReadPrivateKeyFromPem("no pem here"));
        }

        private static RSAParameters GenerateKey()
        {
            using RSA rsa = RSA.Create(2048);
            return rsa.ExportParameters(true);
        }

        private static byte[] WritePkcs1PrivateKey(RSAParameters p)
        {
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInt32(0);
                w.WriteInteger(p.Modulus!);
                w.WriteInteger(p.Exponent!);
                w.WriteInteger(p.D!);
                w.WriteInteger(p.P!);
                w.WriteInteger(p.Q!);
                w.WriteInteger(p.DP!);
                w.WriteInteger(p.DQ!);
                w.WriteInteger(p.InverseQ!);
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

        private static byte[] WritePkcs8PrivateKey(RSAParameters p)
        {
            byte[] pkcs1 = WritePkcs1PrivateKey(p);
            var writer = new AsnWriter();
            writer.WriteSequence(w =>
            {
                w.WriteInt32(0);
                w.WriteSequence(alg =>
                {
                    alg.WriteOid("1.2.840.113549.1.1.1");
                    alg.WriteNull();
                });
                w.WriteOctetString(pkcs1);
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

        private static void AssertParametersEqual(RSAParameters expected, RSAParameters actual)
        {
            Assert.AreEqual(ToHex(Normalize(expected.Modulus)), ToHex(Normalize(actual.Modulus)), "Modulus mismatch");
            Assert.AreEqual(ToHex(Normalize(expected.Exponent)), ToHex(Normalize(actual.Exponent)), "Exponent mismatch");
            Assert.AreEqual(ToHex(Normalize(expected.D)), ToHex(Normalize(actual.D)), "D mismatch");
            Assert.AreEqual(ToHex(Normalize(expected.P)), ToHex(Normalize(actual.P)), "P mismatch");
            Assert.AreEqual(ToHex(Normalize(expected.Q)), ToHex(Normalize(actual.Q)), "Q mismatch");
            Assert.AreEqual(ToHex(Normalize(expected.DP)), ToHex(Normalize(actual.DP)), "DP mismatch");
            Assert.AreEqual(ToHex(Normalize(expected.DQ)), ToHex(Normalize(actual.DQ)), "DQ mismatch");
            Assert.AreEqual(ToHex(Normalize(expected.InverseQ)), ToHex(Normalize(actual.InverseQ)), "InverseQ mismatch");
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
    }
}