namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A CMS SignerInfo (RFC 5652 §5.3). Contains the signer identifier, digest and
    ///     signature algorithms, signed and unsigned attributes, and the signature value.
    /// </summary>
    public sealed class SignerInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SignerInfo"/> class.
        /// </summary>
        public SignerInfo(
            int version,
            SignerIdentifier sid,
            AlgorithmIdentifier digestAlgorithm,
            IReadOnlyList<CmsAttribute>? signedAttributes,
            AlgorithmIdentifier signatureAlgorithm,
            byte[] signature,
            IReadOnlyList<CmsAttribute>? unsignedAttributes)
        {
            this.Version = version;
            this.Sid = sid ?? throw new ArgumentNullException(nameof(sid));
            this.DigestAlgorithm = digestAlgorithm ?? throw new ArgumentNullException(nameof(digestAlgorithm));
            this.SignedAttributes = signedAttributes;
            this.SignatureAlgorithm = signatureAlgorithm ?? throw new ArgumentNullException(nameof(signatureAlgorithm));
            this.Signature = signature ?? throw new ArgumentNullException(nameof(signature));
            this.UnsignedAttributes = unsignedAttributes;
        }

        /// <summary>
        ///     Gets the CMS version.
        /// </summary>
        public int Version { get; }

        /// <summary>
        ///     Gets the signer identifier.
        /// </summary>
        public SignerIdentifier Sid { get; }

        /// <summary>
        ///     Gets the digest algorithm.
        /// </summary>
        public AlgorithmIdentifier DigestAlgorithm { get; }

        /// <summary>
        ///     Gets the signed attributes, or null if absent.
        /// </summary>
        public IReadOnlyList<CmsAttribute>? SignedAttributes { get; }

        /// <summary>
        ///     Gets or sets the signed attributes as they were read: the DER encoding of the
        ///     <c>SET OF</c> (tag 0x31, length, attributes), which is what the signature of
        ///     RFC 5652 §5.4 is made over. Null for a SignerInfo that was built here.
        /// </summary>
        internal byte[]? SignedAttributesDer { get; set; }

        /// <summary>
        ///     Gets the signature algorithm.
        /// </summary>
        public AlgorithmIdentifier SignatureAlgorithm { get; }

        /// <summary>
        ///     Gets the signature value.
        /// </summary>
        public byte[] Signature { get; }

        /// <summary>
        ///     Gets the unsigned attributes, or null if absent.
        /// </summary>
        public IReadOnlyList<CmsAttribute>? UnsignedAttributes { get; }
    }
}
