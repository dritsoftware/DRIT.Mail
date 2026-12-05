namespace DRIT.Mail.Rfc.Crypto.X509
{
    /// <summary>
    ///     A relative distinguished name (RDN) attribute, an OID/value pair (RFC 5280
    ///     §4.1.2.4).
    /// </summary>
    public sealed class X509Rdn
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="X509Rdn"/> class.
        /// </summary>
        /// <param name="oid">The oid identifier.</param>
        /// <param name="value">The value to process.</param>
        public X509Rdn(string oid, string value)
        {
            this.Oid = oid ?? throw new System.ArgumentNullException(nameof(oid));
            this.Value = value ?? throw new System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        ///     Gets the attribute type OID.
        /// </summary>
        public string Oid { get; }

        /// <summary>
        ///     Gets the attribute value (decoded string).
        /// </summary>
        public string Value { get; }
    }
}
