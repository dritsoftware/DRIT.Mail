namespace DRIT.Mail.Rfc.Crypto.X509
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    ///     An X.500 Distinguished Name (RFC 5280 §4.1.2.4). Read-only. The
    /// <see cref="Rfc4514String"/> property formats the name per RFC 4514 (most-significant
    ///     RDN first, known OIDs as keywords).
    /// </summary>
    public sealed class X509Name
    {
        private static readonly Dictionary<string, string> KeywordByOid = new Dictionary<string, string>
        {
            { X509NameOids.CommonName, "CN" },
            { X509NameOids.Country, "C" },
            { X509NameOids.Locality, "L" },
            { X509NameOids.State, "ST" },
            { X509NameOids.Organization, "O" },
            { X509NameOids.OrganizationalUnit, "OU" },
            { X509NameOids.Title, "title" },
            { X509NameOids.Surname, "SN" },
            { X509NameOids.EmailAddress, "E" },
            { X509NameOids.DomainComponent, "DC" },
            { X509NameOids.UserId, "UID" },
            { X509NameOids.SerialNumber, "serialNumber" },
        };

        /// <summary>
        ///     Initializes a new instance of the <see cref="X509Name"/> class.
        /// </summary>
        /// <param name="rawData">The raw data used by the operation.</param>
        /// <param name="rdns">Specifies the rdns value.</param>
        /// <param name="rfc4514String">The rfc4514 string used by the operation.</param>
        public X509Name(byte[] rawData, IReadOnlyList<X509Rdn> rdns, string rfc4514String)
        {
            this.RawData = rawData ?? throw new ArgumentNullException(nameof(rawData));
            this.Rdns = rdns ?? throw new ArgumentNullException(nameof(rdns));
            this.Rfc4514String = rfc4514String ?? throw new ArgumentNullException(nameof(rfc4514String));
        }

        /// <summary>
        ///     Gets the DER-encoded Name bytes.
        /// </summary>
        public byte[] RawData { get; }

        /// <summary>
        ///     Gets the relative distinguished names in encoding order (least-significant
        ///     first, as stored in the DER).
        /// </summary>
        public IReadOnlyList<X509Rdn> Rdns { get; }

        /// <summary>
        ///     Gets the RFC 4514 string representation (most-significant RDN first).
        /// </summary>
        public string Rfc4514String { get; }

        /// <summary>
        ///     Returns the RFC 4514 string representation.
        /// </summary>
        public override string ToString() => this.Rfc4514String;

        internal static string GetKeyword(string oid)
        {
            return KeywordByOid.TryGetValue(oid, out string? keyword) ? keyword : oid;
        }

        internal static string EscapeRdnValue(string value)
        {
            var sb = new StringBuilder(value.Length + 4);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool isFirst = i == 0;
                bool isLast = i == value.Length - 1;

                if ((isFirst && (c == ' ' || c == '#')) ||
                    (isLast && c == ' ') ||
                    c == ',' || c == '+' || c == '"' || c == '\\' || c == '<' || c == '>' || c == ';')
                {
                    sb.Append('\\').Append(c);
                }
                else if (c < 0x20 || c == 0x7F)
                {
                    sb.Append('\\').Append(((int)c).ToString("X2"));
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }
    }
}
