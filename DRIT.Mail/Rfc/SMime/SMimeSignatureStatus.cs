namespace DRIT.Mail.Rfc.SMime
{
    /// <summary>
    ///     The verification status of a single S/MIME signature.
    /// </summary>
    public enum SMimeSignatureStatus
    {
        /// <summary>
        ///     The signature is valid: the cryptographic check passed and the signer
        ///     certificate is within its validity period.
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
    }
}