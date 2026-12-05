namespace DRIT.Mail.Rfc.SMime
{
    /// <summary>
    ///     The verification status of a single S/MIME signature.
    /// </summary>
    public enum SMimeSignatureStatus
    {
        /// <summary>
        ///     The signature is valid: the cryptographic check passed, the signer certificate is within its validity period
        ///     and may sign mail, and (when it is asked for) its chain leads to a trusted root.
        /// </summary>
        Valid,

        /// <summary>
        ///     The signature bytes do not verify against the signed data.
        /// </summary>
        InvalidSignature,

        /// <summary>
        ///     The messageDigest signed attribute does not match the digest of the content.
        /// </summary>
        InvalidDigest,

        /// <summary>
        ///     The signer certificate is past its NotAfter validity date.
        /// </summary>
        CertificateExpired,

        /// <summary>
        ///     The signer certificate is before its NotBefore validity date.
        /// </summary>
        CertificateNotYetValid,

        /// <summary>
        ///     The signer certificate could not be located in the SignedData.
        /// </summary>
        NoCertificate,

        /// <summary>
        ///     The CMS structure or signed attributes are malformed.
        /// </summary>
        Malformed,

        /// <summary>
        ///     The certificate of the signer does not lead to a trusted root (only with
        ///     <see cref="SMimeVerifierOptions.CheckCertificateChain"/>).
        /// </summary>
        UntrustedCertificate,

        /// <summary>A certificate of the chain of the signer is revoked (only with a revocation check).</summary>
        CertificateRevoked,

        /// <summary>
        ///     The signer certificate may not sign mail: its key usage does not allow <c>digitalSignature</c> or
        ///     <c>nonRepudiation</c>, or its extended key usage (or, with
        ///     <see cref="SMimeVerifierOptions.CheckCertificateChain"/>, that of a certificate of its chain) does not contain
        ///     email protection (only with <see cref="SMimeVerifierOptions.CheckCertificateUsage"/>).
        /// </summary>
        CertificateUsageNotAllowed,

        /// <summary>
        ///     The signature is valid, but the sender of the message (<c>From</c> or <c>Sender</c>) is not an address of the
        ///     signer certificate (RFC 8550 §3): someone signed a message that claims to come from someone else (only with
        ///     <see cref="SMimeVerifierOptions.CheckSignerAddress"/>).
        /// </summary>
        SignerAddressMismatch,
    }
}