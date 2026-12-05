namespace DRIT.Mail.Rfc.Crypto
{
    using System;

    /// <summary>
    ///     A PEM-encoded block (RFC 7468). A PEM block is a base64-encoded DER blob wrapped
    ///     in text labels.
    /// </summary>
    public sealed class PemBlock
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="PemBlock"/> class.
        /// </summary>
        /// <param name="label">Specifies the label value.</param>
        /// <param name="derData">The der data used by the operation.</param>
        public PemBlock(string label, byte[] derData)
        {
            this.Label = label ?? throw new ArgumentNullException(nameof(label));
            this.DerData = derData ?? throw new ArgumentNullException(nameof(derData));
        }

        /// <summary>
        ///     Gets the PEM label (e.g. <c>RSA PRIVATE KEY</c>).
        /// </summary>
        public string Label { get; }

        /// <summary>
        ///     Gets the decoded DER bytes.
        /// </summary>
        public byte[] DerData { get; }
    }
}
