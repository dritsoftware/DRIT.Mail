namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;

    /// <summary>
    ///     A CMS AlgorithmIdentifier (RFC 5652 §10.1). Contains an algorithm OID and optional
    ///     parameters (raw DER bytes).
    /// </summary>
    public sealed class AlgorithmIdentifier
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AlgorithmIdentifier"/> class with
        ///     no parameters.
        /// </summary>
        /// <param name="oid">The oid identifier.</param>
        public AlgorithmIdentifier(string oid)
            : this(oid, null)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AlgorithmIdentifier"/> class.
        /// </summary>
        /// <param name="oid">The oid identifier.</param>
        /// <param name="parameters">Specifies the parameters value.</param>
        public AlgorithmIdentifier(string oid, byte[]? parameters)
        {
            this.Oid = oid ?? throw new ArgumentNullException(nameof(oid));
            this.Parameters = parameters != null ? (byte[])parameters.Clone() : null;
        }

        /// <summary>
        ///     Gets the algorithm OID.
        /// </summary>
        public string Oid { get; }

        /// <summary>
        ///     Gets the raw DER-encoded parameters, or null if absent.
        /// </summary>
        public byte[]? Parameters { get; }

        /// <summary>
        ///     Gets a value indicating whether parameters are present.
        /// </summary>
        public bool HasParameters => this.Parameters != null;
    }
}
