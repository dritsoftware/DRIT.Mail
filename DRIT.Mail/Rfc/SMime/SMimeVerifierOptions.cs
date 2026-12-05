namespace DRIT.Mail.Rfc.SMime
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography.X509Certificates;

    /// <summary>
    ///     What <see cref="SMimeVerifier"/> checks besides the signature and the validity period of the signer
    ///     certificate. Without options the key usage of the signer certificate is checked and its chain is not.
    /// </summary>
    public sealed class SMimeVerifierOptions
    {
        /// <summary>
        ///     Gets or sets a value indicating whether the certificate of the signer has to lead to a trusted root: a chain is
        ///     built from the signer certificate through the certificates that the message carries, every certificate of it
        ///     has to be valid at the time of the verification, and the last one has to be a trusted root. The default is
        ///     <c>false</c>: only the validity period of the signer certificate is checked.
        /// </summary>
        public bool CheckCertificateChain { get; set; }

        /// <summary>
        ///     Gets or sets a value indicating whether the signer certificate has to be one that may sign mail (RFC 8550
        ///     §4.4): its key usage, when it has one, has to allow <c>digitalSignature</c> or <c>nonRepudiation</c>, and its
        ///     extended key usage, when it has one, has to contain email protection or any purpose. With
        ///     <see cref="CheckCertificateChain"/> the extended key usages of the whole chain have to allow email protection.
        ///     A signer that fails is reported as <see cref="SMimeSignatureStatus.CertificateUsageNotAllowed"/>. The default
        ///     is <c>true</c>; set it to <c>false</c> to accept certificates that were issued for another purpose, such as a
        ///     TLS server certificate.
        /// </summary>
        public bool CheckCertificateUsage { get; set; } = true;

        /// <summary>
        ///     Gets or sets a value indicating whether a valid signature whose certificate does not belong to the sender
        ///     fails with <see cref="SMimeSignatureStatus.SignerAddressMismatch"/> (RFC 8550 §3). The default is
        ///     <c>false</c>: the result only reports it in <see cref="SMimeSignatureInfo.SignerAddressMatches"/>, because
        ///     mail clients warn rather than reject, and mailing lists resend signed mail under their own address.
        /// </summary>
        public bool CheckSignerAddress { get; set; }

        /// <summary>
        ///     Gets or sets the root certificates (DER) that are trusted. When it is not set, or empty, the trust store of the
        ///     system decides; when it is set, only these roots are trusted (the system store is not used for the decision).
        /// </summary>
        public IReadOnlyList<byte[]>? TrustedRoots { get; set; }

        /// <summary>
        ///     Gets or sets how the revocation of the certificates is checked. The default is
        ///     <see cref="X509RevocationMode.NoCheck"/>: a verification that needs no network.
        /// </summary>
        public X509RevocationMode RevocationMode { get; set; } = X509RevocationMode.NoCheck;

        /// <summary>
        ///     Gets or sets the time at which the certificates have to be valid (UTC); the time of the verification when it is
        ///     not set.
        /// </summary>
        public DateTime? VerificationTime { get; set; }
    }
}
