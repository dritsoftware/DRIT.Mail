namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A CMS authenticated/enveloped attribute (RFC 5652 §5.3). An attribute is an OID
    ///     with one or more DER-encoded values.
    /// </summary>
    public sealed class CmsAttribute
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CmsAttribute"/> class.
        /// </summary>
        /// <param name="oid">The oid identifier.</param>
        /// <param name="values">Specifies the values value.</param>
        public CmsAttribute(string oid, IReadOnlyList<byte[]> values)
        {
            this.Oid = oid ?? throw new ArgumentNullException(nameof(oid));
            this.Values = values ?? throw new ArgumentNullException(nameof(values));
        }

        /// <summary>
        ///     Gets the attribute type OID.
        /// </summary>
        public string Oid { get; }

        /// <summary>
        ///     Gets the raw DER-encoded attribute values.
        /// </summary>
        public IReadOnlyList<byte[]> Values { get; }
    }
}
