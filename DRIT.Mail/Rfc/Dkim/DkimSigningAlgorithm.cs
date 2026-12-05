namespace DRIT.Mail.Rfc.Dkim
{
    /// <summary>
    ///     DKIM signature algorithms (RFC 6376 §3.3). Identifies the combination of
    ///     RSA key usage with a hash function.
    /// </summary>
    public enum DkimSigningAlgorithm
    {
        /// <summary>
        ///     RSA with SHA-256 (a=rsa-sha256). The required algorithm; all verifiers
        ///     MUST support this.
        /// </summary>
        RsaSha256,

        /// <summary>
        ///     RSA with SHA-1 (a=rsa-sha1). Deprecated but supported for interoperability
        ///     with older signers.
        /// </summary>
        RsaSha1,
    }
}
