namespace DRIT.Mail.Rfc.Crypto.X509
{
    using System;

    using DRIT.Mail.Rfc.Crypto.Cms;

    /// <summary>
    ///     A SubjectPublicKeyInfo structure (RFC 5280 §4.1.2.7). Contains the algorithm
    ///     identifier and the public key bits.
    /// </summary>
    public sealed class SubjectPublicKeyInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SubjectPublicKeyInfo"/> class.
        /// </summary>
        /// <param name="algorithm">Specifies the algorithm value.</param>
        /// <param name="publicKey">The public key used by the operation.</param>
        public SubjectPublicKeyInfo(AlgorithmIdentifier algorithm, byte[] publicKey)
        {
            this.Algorithm = algorithm ?? throw new ArgumentNullException(nameof(algorithm));
            this.PublicKey = publicKey ?? throw new ArgumentNullException(nameof(publicKey));
        }

        /// <summary>
        ///     Gets the algorithm identifier.
        /// </summary>
        public AlgorithmIdentifier Algorithm { get; }

        /// <summary>
        ///     Gets the public key bytes (BIT STRING content without the unused-bits prefix).
        ///     For RSA, this is the DER-encoded RSAPublicKey.
        /// </summary>
        public byte[] PublicKey { get; }
    }
}
