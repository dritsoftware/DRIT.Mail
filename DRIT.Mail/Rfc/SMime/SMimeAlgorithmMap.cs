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
        public static string GetDigestOid(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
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
        public static string GetSignatureAlgorithmOid(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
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
        public static HashAlgorithmName GetHashAlgorithmName(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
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
        public static SMimeDigestAlgorithm? GetDigestAlgorithm(string digestOid)
        {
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
        public static SMimeDigestAlgorithm? GetDigestAlgorithmFromSignatureOid(string signatureOid)
        {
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
                default:
                    throw new SMimeException("Unsupported encryption algorithm: " + algorithm);
            }
        }

        /// <summary>
        ///     Returns the S/MIME encryption algorithm enum for the given content-encryption
        ///     OID, or null if the OID is not a supported AES-CBC algorithm.
        /// </summary>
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

            return null;
        }

        /// <summary>
        ///     Returns the key size in bits for the given S/MIME encryption algorithm.
        /// </summary>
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
                default:
                    throw new SMimeException("Unsupported encryption algorithm: " + algorithm);
            }
        }

        /// <summary>
        ///     Returns the <c>micalg</c> parameter value for a multipart/signed Content-Type
        ///     (e.g. <c>sha-256</c>).
        /// </summary>
        public static string GetMicAlg(SMimeDigestAlgorithm algorithm)
        {
            switch (algorithm)
            {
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