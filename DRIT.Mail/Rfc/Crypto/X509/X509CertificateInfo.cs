namespace DRIT.Mail.Rfc.Crypto.X509
{
    using System;

    using DRIT.Mail.Rfc.Crypto.Cms;

    /// <summary>
    ///     A parsed X.509 certificate (RFC 5280). Read-only. Exposes the fields needed for
    ///     CMS signing and verification.
    /// </summary>
    public sealed class X509CertificateInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="X509CertificateInfo"/> class.
        /// </summary>
        public X509CertificateInfo(
            int version,
            byte[] serialNumber,
            AlgorithmIdentifier signatureAlgorithm,
            X509Name issuer,
            DateTime notBefore,
            DateTime notAfter,
            X509Name subject,
            SubjectPublicKeyInfo subjectPublicKeyInfo,
            byte[] rawData,
            byte[] tbsRawData)
        {
            this.Version = version;
            this.SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
            this.SignatureAlgorithm = signatureAlgorithm ?? throw new ArgumentNullException(nameof(signatureAlgorithm));
            this.Issuer = issuer ?? throw new ArgumentNullException(nameof(issuer));
            this.NotBefore = notBefore;
            this.NotAfter = notAfter;
            this.Subject = subject ?? throw new ArgumentNullException(nameof(subject));
            this.SubjectPublicKeyInfo = subjectPublicKeyInfo ?? throw new ArgumentNullException(nameof(subjectPublicKeyInfo));
            this.RawData = rawData ?? throw new ArgumentNullException(nameof(rawData));
            this.TbsRawData = tbsRawData ?? throw new ArgumentNullException(nameof(tbsRawData));
        }

        /// <summary>
        ///     Gets the certificate version (1, 2, or 3).
        /// </summary>
        public int Version { get; }

        /// <summary>
        ///     Gets the serial number as big-endian bytes.
        /// </summary>
        public byte[] SerialNumber { get; }

        /// <summary>
        ///     Gets the signature algorithm identifier from the outer Certificate structure.
        /// </summary>
        public AlgorithmIdentifier SignatureAlgorithm { get; }

        /// <summary>
        ///     Gets the issuer distinguished name.
        /// </summary>
        public X509Name Issuer { get; }

        /// <summary>
        ///     Gets the start of the validity period (UTC).
        /// </summary>
        public DateTime NotBefore { get; }

        /// <summary>
        ///     Gets the end of the validity period (UTC).
        /// </summary>
        public DateTime NotAfter { get; }

        /// <summary>
        ///     Gets the subject distinguished name.
        /// </summary>
        public X509Name Subject { get; }

        /// <summary>
        ///     Gets the subject public key info.
        /// </summary>
        public SubjectPublicKeyInfo SubjectPublicKeyInfo { get; }

        /// <summary>
        ///     Gets the full DER-encoded certificate bytes.
        /// </summary>
        public byte[] RawData { get; }

        /// <summary>
        ///     Gets the DER-encoded tbsCertificate bytes (for signature verification).
        /// </summary>
        public byte[] TbsRawData { get; }

        /// <summary>
        ///     Gets a value indicating whether the certificate is currently within its
        ///     validity period (based on UTC now).
        /// </summary>
        public bool IsValidNow
        {
            get
            {
                DateTime now = DateTime.UtcNow;
                return now >= this.NotBefore && now <= this.NotAfter;
            }
        }
    }
}
