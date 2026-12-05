namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A CMS SignedData structure (RFC 5652 §5). Contains the digest algorithms,
    ///     encapsulated content, certificates, and signer information.
    /// </summary>
    public sealed class SignedData
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SignedData"/> class.
        /// </summary>
        public SignedData(
            int version,
            IReadOnlyList<AlgorithmIdentifier> digestAlgorithms,
            EncapsulatedContentInfo encapContentInfo,
            IReadOnlyList<byte[]> certificates,
            IReadOnlyList<SignerInfo> signerInfos)
        {
            this.Version = version;
            this.DigestAlgorithms = digestAlgorithms ?? throw new ArgumentNullException(nameof(digestAlgorithms));
            this.EncapContentInfo = encapContentInfo ?? throw new ArgumentNullException(nameof(encapContentInfo));
            this.Certificates = certificates ?? throw new ArgumentNullException(nameof(certificates));
            this.SignerInfos = signerInfos ?? throw new ArgumentNullException(nameof(signerInfos));
        }

        /// <summary>
        ///     Gets the CMS version.
        /// </summary>
        public int Version { get; }

        /// <summary>
        ///     Gets the set of digest algorithms used by the signers.
        /// </summary>
        public IReadOnlyList<AlgorithmIdentifier> DigestAlgorithms { get; }

        /// <summary>
        ///     Gets the encapsulated content info.
        /// </summary>
        public EncapsulatedContentInfo EncapContentInfo { get; }

        /// <summary>
        ///     Gets the raw DER certificate bytes embedded in the SignedData.
        /// </summary>
        public IReadOnlyList<byte[]> Certificates { get; }

        /// <summary>
        ///     Gets the signer information.
        /// </summary>
        public IReadOnlyList<SignerInfo> SignerInfos { get; }
    }
}
