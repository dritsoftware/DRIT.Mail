namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto.Cms;

    /// <summary>
    ///     Maps between S/MIME algorithm enums and CMS OIDs / BCL hash algorithm names.
    /// </summary>
    internal static class SMimeAlgorithmMap
    {
        /// <summary>
        ///     Returns the CMS digest OID for the given S/MIME digest algorithm.
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        public static string GetDigestOid(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case SMimeDigestAlgorithm.Sha1:
                    return CmsOids.Sha1;
                case SMimeDigestAlgorithm.Sha256:
                    return CmsOids.Sha256;
                case SMimeDigestAlgorithm.Sha384:
                    return CmsOids.Sha384;
                case SMimeDigestAlgorithm.Sha512:
                    return CmsOids.Sha512;
                default:
                    throw new SMimeException("Unsupported digest algorithm: " + algorithm);
            }
        }

        /// <summary>
        ///     Returns the CMS signature algorithm OID (RSA with the given digest) for the
        ///     given S/MIME digest algorithm.
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        public static string GetSignatureAlgorithmOid(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case SMimeDigestAlgorithm.Sha1:
                    return CmsOids.Sha1WithRsa;
                case SMimeDigestAlgorithm.Sha256:
                    return CmsOids.Sha256WithRsa;
                case SMimeDigestAlgorithm.Sha384:
                    return CmsOids.Sha384WithRsa;
                case SMimeDigestAlgorithm.Sha512:
                    return CmsOids.Sha512WithRsa;
                default:
                    throw new SMimeException("Unsupported digest algorithm: " + algorithm);
            }
        }

        /// <summary>
        ///     Returns the BCL <see cref="HashAlgorithmName"/> for the given digest algorithm.
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        public static HashAlgorithmName GetHashAlgorithmName(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case SMimeDigestAlgorithm.Sha1:
                    return HashAlgorithmName.SHA1;
                case SMimeDigestAlgorithm.Sha256:
                    return HashAlgorithmName.SHA256;
                case SMimeDigestAlgorithm.Sha384:
                    return HashAlgorithmName.SHA384;
                case SMimeDigestAlgorithm.Sha512:
                    return HashAlgorithmName.SHA512;
                default:
                    throw new SMimeException("Unsupported digest algorithm: " + algorithm);
            }
        }

        /// <summary>
        ///     Returns the S/MIME digest algorithm enum for the given digest OID, or null if
        ///     the OID is not a supported SHA-2 digest.
        /// </summary>
        /// <param name="digestOid">The digest oid identifier.</param>
        public static SMimeDigestAlgorithm? GetDigestAlgorithm(string digestOid)
        {
            if (string.Equals(digestOid, CmsOids.Sha1, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha1;
            }

            if (string.Equals(digestOid, CmsOids.Sha256, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha256;
            }

            if (string.Equals(digestOid, CmsOids.Sha384, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha384;
            }

            if (string.Equals(digestOid, CmsOids.Sha512, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha512;
            }

            return null;
        }

        /// <summary>
        ///     Returns the S/MIME digest algorithm enum for the given signature algorithm OID
        ///     (e.g. sha256WithRSAEncryption), or null if the OID is not a supported RSA-SHA2
        ///     signature algorithm.
        /// </summary>
        /// <param name="signatureOid">The signature oid identifier.</param>
        public static SMimeDigestAlgorithm? GetDigestAlgorithmFromSignatureOid(string signatureOid)
        {
            if (string.Equals(signatureOid, CmsOids.Sha1WithRsa, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha1;
            }

            if (string.Equals(signatureOid, CmsOids.Sha256WithRsa, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha256;
            }

            if (string.Equals(signatureOid, CmsOids.Sha384WithRsa, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha384;
            }

            if (string.Equals(signatureOid, CmsOids.Sha512WithRsa, StringComparison.Ordinal))
            {
                return SMimeDigestAlgorithm.Sha512;
            }

            return null;
        }

        /// <summary>
        ///     Returns the CMS content-encryption OID for the given S/MIME encryption
        ///     algorithm.
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        public static string GetEncryptionOid(SMimeEncryptionAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case SMimeEncryptionAlgorithm.Aes128Cbc:
                    return CmsOids.Aes128Cbc;
                case SMimeEncryptionAlgorithm.Aes192Cbc:
                    return CmsOids.Aes192Cbc;
                case SMimeEncryptionAlgorithm.Aes256Cbc:
                    return CmsOids.Aes256Cbc;
                case SMimeEncryptionAlgorithm.TripleDesCbc:
                    return CmsOids.DesEde3Cbc;
                default:
                    throw new SMimeException("Unsupported encryption algorithm: " + algorithm);
            }
        }

        /// <summary>
        ///     Returns the S/MIME encryption algorithm enum for the given content-encryption
        ///     OID, or null if the OID is not a supported AES-CBC algorithm.
        /// </summary>
        /// <param name="encryptionOid">The encryption oid identifier.</param>
        public static SMimeEncryptionAlgorithm? GetEncryptionAlgorithm(string encryptionOid)
        {
            if (string.Equals(encryptionOid, CmsOids.Aes128Cbc, StringComparison.Ordinal))
            {
                return SMimeEncryptionAlgorithm.Aes128Cbc;
            }

            if (string.Equals(encryptionOid, CmsOids.Aes192Cbc, StringComparison.Ordinal))
            {
                return SMimeEncryptionAlgorithm.Aes192Cbc;
            }

            if (string.Equals(encryptionOid, CmsOids.Aes256Cbc, StringComparison.Ordinal))
            {
                return SMimeEncryptionAlgorithm.Aes256Cbc;
            }

            if (string.Equals(encryptionOid, CmsOids.DesEde3Cbc, StringComparison.Ordinal))
            {
                return SMimeEncryptionAlgorithm.TripleDesCbc;
            }

            return null;
        }

        /// <summary>
        ///     Returns the block size in bytes (the length of the IV) of the cipher.
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        public static int GetBlockSize(SMimeEncryptionAlgorithm algorithm)
        {
            return algorithm == SMimeEncryptionAlgorithm.TripleDesCbc ? 8 : 16;
        }

        /// <summary>
        ///     Creates the CBC cipher with PKCS#7 padding for the given algorithm, with key and IV set.
        /// </summary>
        /// <param name="algorithm">The content-encryption algorithm.</param>
        /// <param name="key">The content-encryption key.</param>
        /// <param name="iv">The initialisation vector.</param>
        public static SymmetricAlgorithm CreateCipher(SMimeEncryptionAlgorithm algorithm, byte[] key, byte[] iv)
        {
            if (key.Length * 8 != GetKeySize(algorithm))
            {
                throw new SMimeException("The content-encryption key has " + (key.Length * 8) + " bits, the algorithm needs " + GetKeySize(algorithm) + ".");
            }

            if (iv.Length != GetBlockSize(algorithm))
            {
                throw new SMimeException("The initialisation vector has " + iv.Length + " bytes, the cipher needs " + GetBlockSize(algorithm) + ".");
            }

            SymmetricAlgorithm cipher = algorithm == SMimeEncryptionAlgorithm.TripleDesCbc
                ? (SymmetricAlgorithm)TripleDES.Create()
                : Aes.Create();
            cipher.Mode = CipherMode.CBC;
            cipher.Padding = PaddingMode.PKCS7;
            cipher.Key = key;
            cipher.IV = iv;
            return cipher;
        }

        /// <summary>
        ///     Returns the key size in bits for the given S/MIME encryption algorithm.
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        public static int GetKeySize(SMimeEncryptionAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case SMimeEncryptionAlgorithm.Aes128Cbc:
                    return 128;
                case SMimeEncryptionAlgorithm.Aes192Cbc:
                    return 192;
                case SMimeEncryptionAlgorithm.Aes256Cbc:
                    return 256;
                case SMimeEncryptionAlgorithm.TripleDesCbc:
                    return 192;
                default:
                    throw new SMimeException("Unsupported encryption algorithm: " + algorithm);
            }
        }

        /// <summary>
        ///     Returns the <c>micalg</c> parameter value for a multipart/signed Content-Type
        ///     (e.g. <c>sha-256</c>).
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        public static string GetMicAlg(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case SMimeDigestAlgorithm.Sha1:
                    return "sha-1";
                case SMimeDigestAlgorithm.Sha256:
                    return "sha-256";
                case SMimeDigestAlgorithm.Sha384:
                    return "sha-384";
                case SMimeDigestAlgorithm.Sha512:
                    return "sha-512";
                default:
                    throw new SMimeException("Unsupported digest algorithm: " + algorithm);
            }
        }
    }
}
