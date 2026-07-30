namespace DRIT.Mail.Rfc.Net
{
    /// <summary>
    ///     A DNS question entry (RFC 1035 §4.1.2).
    /// </summary>
    internal sealed class DnsQuestion
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsQuestion"/> class.
        /// </summary>
        /// <param name="name">The domain name to query.</param>
        /// <param name="recordType">The record type to query.</param>
        /// <param name="recordClass">The record class (default: IN = 1).</param>
        public DnsQuestion(string name, DnsRecordType recordType, ushort recordClass = 1)
        {
            this.Name = name;
            this.RecordType = recordType;
            this.RecordClass = recordClass;
        }

        /// <summary>
        ///     Gets the domain name being queried.
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the record type being queried.
        /// </summary>
        public DnsRecordType RecordType { get; }

        /// <summary>
        ///     Gets the record class (1 = IN).
        /// </summary>
        public ushort RecordClass { get; }
    }
}