namespace DRIT.Mail.Rfc.SMime
{
    using System.Collections.Generic;
    using System.Security.Cryptography;

    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Options for S/MIME signing (RFC 5751 §3.4).
    /// </summary>
    public sealed class SMimeSignerOptions
    {
        /// <summary>
        ///     Gets or sets the signer's X.509 certificate. The certificate must contain an
        ///     RSA public key that matches <see cref="PrivateKey"/>.
        /// </summary>
        public X509CertificateInfo? SignerCertificate { get; set; }

        /// <summary>
        ///     Gets or sets the RSA private key used to produce the signature.
        /// </summary>
        public RSA? PrivateKey { get; set; }

        /// <summary>
        ///     Gets or sets the digest algorithm. Defaults to SHA-256.
        /// </summary>
        public SMimeDigestAlgorithm DigestAlgorithm { get; set; } = SMimeDigestAlgorithm.Sha256;

        /// <summary>
        ///     Gets or sets a value indicating whether to include the signingTime signed
        ///     attribute. Defaults to <c>true</c>.
        /// </summary>
        public bool IncludeSigningTime { get; set; } = true;

        /// <summary>
        ///     Gets or sets additional certificates (DER-encoded) to embed in the SignedData
        ///     (e.g. the issuer chain). The signer certificate is always included.
        /// </summary>
        public IReadOnlyList<byte[]>? ExtraCertificates { get; set; }
    }
}
