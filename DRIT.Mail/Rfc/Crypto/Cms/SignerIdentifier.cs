namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;

    /// <summary>
    ///     Identifies a signer or recipient in a CMS structure (RFC 5652 §5.2, §6.2). Either
    ///     by IssuerAndSerialNumber or by SubjectKeyIdentifier.
    /// </summary>
    public sealed class SignerIdentifier
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SignerIdentifier"/> class for an
        ///     IssuerAndSerialNumber reference.
        /// </summary>
        /// <param name="issuerName">A value indicating whether issuer name.</param>
        /// <param name="serialNumber">The serial number used by the operation.</param>
        public SignerIdentifier(byte[] issuerName, byte[] serialNumber)
        {
            this.Type = SignerIdentifierType.IssuerAndSerialNumber;
            this.IssuerName = issuerName ?? throw new ArgumentNullException(nameof(issuerName));
            this.SerialNumber = serialNumber ?? throw new ArgumentNullException(nameof(serialNumber));
            this.SubjectKeyIdentifier = null;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SignerIdentifier"/> class for a
        ///     SubjectKeyIdentifier reference.
        /// </summary>
        /// <param name="subjectKeyIdentifier">The subject key identifier identifier.</param>
        public SignerIdentifier(byte[] subjectKeyIdentifier)
        {
            this.Type = SignerIdentifierType.SubjectKeyIdentifier;
            this.IssuerName = null;
            this.SerialNumber = null;
            this.SubjectKeyIdentifier = subjectKeyIdentifier ?? throw new ArgumentNullException(nameof(subjectKeyIdentifier));
        }

        /// <summary>
        ///     Gets the identifier type.
        /// </summary>
        public SignerIdentifierType Type { get; }

        /// <summary>
        ///     Gets the DER-encoded issuer Name, or null if this is a SubjectKeyIdentifier.
        /// </summary>
        public byte[]? IssuerName { get; }

        /// <summary>
        ///     Gets the serial number (big-endian bytes), or null if this is a
        ///     SubjectKeyIdentifier.
        /// </summary>
        public byte[]? SerialNumber { get; }

        /// <summary>
        ///     Gets the subject key identifier, or null if this is an IssuerAndSerialNumber.
        /// </summary>
        public byte[]? SubjectKeyIdentifier { get; }
    }
}
