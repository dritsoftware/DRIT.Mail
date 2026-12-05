namespace DRIT.Mail.Rfc.SMime
{
    /// <summary>
    ///     The digest algorithm used by an S/MIME signature (RFC 5754).
    /// </summary>
    public enum SMimeDigestAlgorithm
    {
        /// <summary>
        ///     SHA-256 with RSA (sha256WithRSAEncryption). Default.
        /// </summary>
        Sha256,

        /// <summary>
        ///     SHA-384 with RSA (sha384WithRSAEncryption).
        /// </summary>
        Sha384,

        /// <summary>
        ///     SHA-512 with RSA (sha512WithRSAEncryption).
        /// </summary>
        Sha512,

        /// <summary>
        ///     SHA-1 with RSA (sha1WithRSAEncryption). Legacy: accepted when reading and
        ///     verifying (older clients and OpenSSL's defaults use it), not a good choice for new signatures.
        /// </summary>
        Sha1,
    }
}
