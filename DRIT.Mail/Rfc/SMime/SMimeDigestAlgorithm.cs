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
    }
}