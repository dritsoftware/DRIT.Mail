namespace DRIT.Mail.Rfc.Dkim
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    ///     Computes the DKIM body hash (bh= tag) per RFC 6376 §3.7. The body hash is
    ///     computed by canonicalizing the body and then applying the hash algorithm
    ///     (SHA-256 or SHA-1). The result is base64-encoded.
    /// </summary>
    internal static class DkimBodyHasher
    {
        /// <summary>
        ///     Computes the body hash for the given body bytes.
        /// </summary>
        /// <param name="body">The raw body bytes.</param>
        /// <param name="mode">The body canonicalization mode.</param>
        /// <param name="algorithm">The signing algorithm (determines the hash function).</param>
        /// <param name="bodyLength">The body length limit (l= tag), or null for no limit.</param>
        /// <returns>The base64-encoded body hash.</returns>
        public static string Compute(
            byte[] body,
            DkimCanonicalizationMode mode,
            DkimSigningAlgorithm algorithm,
            long? bodyLength)
        {
            byte[] canonicalized = DkimCanonicalizer.CanonicalizeBody(body, mode, bodyLength);
            byte[] hash = ComputeHash(canonicalized, algorithm);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        ///     Computes the raw hash bytes for the given data and algorithm.
        /// </summary>
        public static byte[] ComputeHash(byte[] data, DkimSigningAlgorithm algorithm)
        {
            using var hashAlgorithm = CreateHashAlgorithm(algorithm);
            return hashAlgorithm.ComputeHash(data);
        }

        /// <summary>
        ///     Creates a <see cref="HashAlgorithm"/> for the given DKIM signing algorithm.
        /// </summary>
        public static HashAlgorithm CreateHashAlgorithm(DkimSigningAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case DkimSigningAlgorithm.RsaSha256:
                    return SHA256.Create();
                case DkimSigningAlgorithm.RsaSha1:
                    return SHA1.Create();
                default:
                    throw new DkimException("Unknown DKIM signing algorithm: " + algorithm);
            }
        }
    }
}