namespace DRIT.Mail.Rfc.SMime
{
    using System;

    using DRIT.Mail.Rfc.Crypto.X509;

    /// <summary>
    ///     Information about a single S/MIME signature, produced by
    ///     <see cref="SMimeVerifier"/>.
    /// </summary>
    public sealed class SMimeSignatureInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeSignatureInfo"/> class.
        /// </summary>
        public SMimeSignatureInfo(
            SMimeSignatureStatus status,
            string? failureReason,
            X509CertificateInfo? signerCertificate,
            SMimeDigestAlgorithm digestAlgorithm,
            DateTimeOffset? signingTime,
            string? signerSubject)
        {
            this.Status = status;
            this.FailureReason = failureReason;
            this.SignerCertificate = signerCertificate;
            this.DigestAlgorithm = digestAlgorithm;
            this.SigningTime = signingTime;
            this.SignerSubject = signerSubject;
        }

        /// <summary>
        ///     Gets the verification status.
        /// </summary>
        public SMimeSignatureStatus Status { get; }

        /// <summary>
        ///     Gets a human-readable description of why verification failed, or null when
        ///     the signature is valid.
        /// </summary>
        public string? FailureReason { get; }

        /// <summary>
        ///     Gets the signer certificate, or null if it could not be located.
        /// </summary>
        public X509CertificateInfo? SignerCertificate { get; }

        /// <summary>
        ///     Gets the digest algorithm from the SignerInfo.
        /// </summary>
        public SMimeDigestAlgorithm DigestAlgorithm { get; }

        /// <summary>
        ///     Gets the signing time from the signed attributes, or null if absent.
        /// </summary>
        public DateTimeOffset? SigningTime { get; }

        /// <summary>
        ///     Gets the RFC 4514 string of the signer subject, or null if no certificate.
        /// </summary>
        public string? SignerSubject { get; }

        /// <summary>
        ///     Gets a value indicating whether this signature is valid.
        /// </summary>
        public bool IsValid => this.Status == SMimeSignatureStatus.Valid;
    }
}