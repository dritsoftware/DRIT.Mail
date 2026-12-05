namespace DRIT.Mail.Rfc.Crypto
{
    using System;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto.Asn1;

    /// <summary>
    ///     Reads RSA keys from PEM or DER and creates BCL <see cref="RSA"/> instances. Supports
    ///     PKCS#1 (RSAPrivateKey, RSAPublicKey), PKCS#8 PrivateKeyInfo, and SubjectPublicKeyInfo.
    /// </summary>
    public static class RsaKeyReader
    {
        private const string RsaOid = "1.2.840.113549.1.1.1";

        /// <summary>
        ///     Reads an RSA private key from PEM text. Supports both <c>RSA PRIVATE KEY</c>
        ///     (PKCS#1) and <c>PRIVATE KEY</c> (PKCS#8) labels.
        /// </summary>
        /// <param name="pemText">The pem text used by the operation.</param>
        public static RSAParameters ReadPrivateKeyFromPem(string pemText)
        {
            if (pemText == null)
            {
                throw new ArgumentNullException(nameof(pemText));
            }

            PemBlock? block = PemEncoding.ReadFirst(pemText) ??
                throw new CryptoException("No PEM block found in the input.");

            if (string.Equals(block.Label, "RSA PRIVATE KEY", StringComparison.Ordinal))
            {
                return ReadPkcs1PrivateKey(block.DerData);
            }

            if (string.Equals(block.Label, "PRIVATE KEY", StringComparison.Ordinal))
            {
                return ReadPkcs8PrivateKey(block.DerData);
            }

            throw new CryptoException("PEM label is not an RSA private key: " + block.Label);
        }

        /// <summary>
        ///     Reads an RSA public key from PEM text. Supports both <c>RSA PUBLIC KEY</c>
        ///     (PKCS#1) and <c>PUBLIC KEY</c> (SubjectPublicKeyInfo) labels.
        /// </summary>
        /// <param name="pemText">The pem text used by the operation.</param>
        public static RSAParameters ReadPublicKeyFromPem(string pemText)
        {
            if (pemText == null)
            {
                throw new ArgumentNullException(nameof(pemText));
            }

            PemBlock? block = PemEncoding.ReadFirst(pemText) ??
                throw new CryptoException("No PEM block found in the input.");

            if (string.Equals(block.Label, "RSA PUBLIC KEY", StringComparison.Ordinal))
            {
                return ReadPkcs1PublicKey(block.DerData);
            }

            if (string.Equals(block.Label, "PUBLIC KEY", StringComparison.Ordinal))
            {
                return ReadSubjectPublicKeyInfo(block.DerData);
            }

            throw new CryptoException("PEM label is not an RSA public key: " + block.Label);
        }

        /// <summary>
        ///     Reads a PKCS#1 RSAPrivateKey from DER bytes.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static RSAParameters ReadPkcs1PrivateKey(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader seq = reader.ReadSequence();

            int version = seq.ReadInt32();
            if (version != 0 && version != 1)
            {
                throw new CryptoException("Unsupported RSAPrivateKey version: " + version);
            }

            byte[] modulus = ToMinimalInteger(seq.ReadInteger());
            byte[] publicExponent = ToMinimalInteger(seq.ReadInteger());
            byte[] privateExponent = ToMinimalInteger(seq.ReadInteger());
            byte[] prime1 = ToMinimalInteger(seq.ReadInteger());
            byte[] prime2 = ToMinimalInteger(seq.ReadInteger());
            byte[] exponent1 = ToMinimalInteger(seq.ReadInteger());
            byte[] exponent2 = ToMinimalInteger(seq.ReadInteger());
            byte[] coefficient = ToMinimalInteger(seq.ReadInteger());

            return new RSAParameters
            {
                Modulus = modulus,
                Exponent = publicExponent,
                D = privateExponent,
                P = prime1,
                Q = prime2,
                DP = exponent1,
                DQ = exponent2,
                InverseQ = coefficient,
            };
        }

        /// <summary>
        ///     Reads a PKCS#1 RSAPublicKey from DER bytes.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static RSAParameters ReadPkcs1PublicKey(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader seq = reader.ReadSequence();

            byte[] modulus = ToMinimalInteger(seq.ReadInteger());
            byte[] publicExponent = ToMinimalInteger(seq.ReadInteger());

            return new RSAParameters
            {
                Modulus = modulus,
                Exponent = publicExponent,
            };
        }

        /// <summary>
        ///     Reads a PKCS#8 PrivateKeyInfo containing an RSA private key.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static RSAParameters ReadPkcs8PrivateKey(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader seq = reader.ReadSequence();

            int version = seq.ReadInt32();
            if (version != 0)
            {
                throw new CryptoException("Unsupported PrivateKeyInfo version: " + version);
            }

            AsnReader algId = seq.ReadSequence();
            string algorithm = algId.ReadOid();
            if (algorithm != RsaOid)
            {
                throw new CryptoException("PrivateKeyInfo does not contain an RSA key. Algorithm: " + algorithm);
            }

            byte[] privateKeyBytes = seq.ReadOctetString();
            return ReadPkcs1PrivateKey(privateKeyBytes);
        }

        /// <summary>
        ///     Reads a SubjectPublicKeyInfo containing an RSA public key.
        /// </summary>
        /// <param name="der">Specifies the der value.</param>
        public static RSAParameters ReadSubjectPublicKeyInfo(byte[] der)
        {
            if (der == null)
            {
                throw new ArgumentNullException(nameof(der));
            }

            var reader = new AsnReader(der);
            AsnReader seq = reader.ReadSequence();

            AsnReader algId = seq.ReadSequence();
            string algorithm = algId.ReadOid();
            if (algorithm != RsaOid)
            {
                throw new CryptoException("SubjectPublicKeyInfo does not contain an RSA key. Algorithm: " + algorithm);
            }

            byte[] publicKeyBits = seq.ReadBitString();
            return ReadPkcs1PublicKey(publicKeyBits);
        }

        /// <summary>
        ///     Creates an <see cref="RSA"/> instance from a PEM-encoded RSA private key.
        /// </summary>
        /// <param name="pemText">The pem text used by the operation.</param>
        public static RSA CreateFromPrivateKeyPem(string pemText)
        {
            RSAParameters parameters = ReadPrivateKeyFromPem(pemText);
            RSA rsa = RSA.Create();
            rsa.ImportParameters(parameters);
            return rsa;
        }

        /// <summary>
        ///     Creates an <see cref="RSA"/> instance from a PEM-encoded RSA public key.
        /// </summary>
        /// <param name="pemText">The pem text used by the operation.</param>
        public static RSA CreateFromPublicKeyPem(string pemText)
        {
            RSAParameters parameters = ReadPublicKeyFromPem(pemText);
            RSA rsa = RSA.Create();
            rsa.ImportParameters(parameters);
            return rsa;
        }

        /// <summary>
        ///     Converts a DER INTEGER content byte array to the minimal big-endian
        ///     representation expected by <see cref="RSAParameters"/>. Strips the leading
        ///     0x00 padding byte that DER adds for positive integers with the high bit set,
        ///     while keeping at least one byte.
        /// </summary>
        /// <param name="derInteger">The der integer used by the operation.</param>
        private static byte[] ToMinimalInteger(byte[] derInteger)
        {
            if (derInteger == null || derInteger.Length <= 1)
            {
                return derInteger ?? Array.Empty<byte>();
            }

            int start = 0;
            while (start < derInteger.Length - 1 && derInteger[start] == 0x00)
            {
                start++;
            }

            if (start == 0)
            {
                return derInteger;
            }

            byte[] result = new byte[derInteger.Length - start];
            Array.Copy(derInteger, start, result, 0, result.Length);
            return result;
        }
    }
}
