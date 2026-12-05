namespace DRIT.Mail.Rfc.Net
{
    using System.Collections.Generic;

    /// <summary>
    ///     DNS response code values (RFC 1035 §4.1.1, RCODE field).
    /// </summary>
    internal enum DnsResponseCode : ushort
    {
        /// <summary>No error condition.</summary>
        NoError = 0,

        /// <summary>The name server was unable to interpret the query.</summary>
        FormatError = 1,

        /// <summary>The name server was unable to process this query due to a problem with the name server.</summary>
        ServerFailure = 2,

        /// <summary>Meaningful only for responses from an authoritative name server, this code signifies that the domain name referenced in the query does not exist.</summary>
        NameError = 3,

        /// <summary>The name server does not support the requested kind of query.</summary>
        NotImplemented = 4,

        /// <summary>The name server refuses to perform the specified operation for policy reasons.</summary>
        Refused = 5,
    }

    /// <summary>
    ///     A DNS resource record (RFC 1035 §3.2.1, §4.1.3).
    /// </summary>
    internal sealed class DnsRecord
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsRecord"/> class.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="recordType">The record type used by the operation.</param>
        /// <param name="recordClass">The record class used by the operation.</param>
        /// <param name="ttl">Specifies the ttl value.</param>
        /// <param name="rdata">Specifies the rdata value.</param>
        public DnsRecord(string name, ushort recordType, ushort recordClass, int ttl, byte[] rdata)
        {
            this.Name = name;
            this.RecordType = recordType;
            this.RecordClass = recordClass;
            this.Ttl = ttl;
            this.Rdata = rdata;
        }

        /// <summary>
        ///     Gets the domain name of the resource record.
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the raw record type code (e.g., 16 for TXT).
        /// </summary>
        public ushort RecordType { get; }

        /// <summary>
        ///     Gets the record class (1 = IN).
        /// </summary>
        public ushort RecordClass { get; }

        /// <summary>
        /// Gets the time-to-live in seconds.
        /// </summary>
        public int Ttl { get; }

        /// <summary>
        ///     Gets the raw RDATA bytes.
        /// </summary>
        public byte[] Rdata { get; }

        /// <summary>
        ///     Gets a value indicating whether this record is a TXT record.
        /// </summary>
        public bool IsTxt => this.RecordType == (ushort)DnsRecordType.Txt;
    }

    /// <summary>
    ///     A parsed DNS response message (RFC 1035 §4.1).
    /// </summary>
    internal sealed class DnsResponse
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsResponse"/> class.
        /// </summary>
        public DnsResponse(
            int id,
            DnsResponseCode responseCode,
            bool isAuthoritative,
            bool isTruncated,
            bool recursionAvailable,
            IReadOnlyList<DnsQuestion> questions,
            IReadOnlyList<DnsRecord> answers,
            IReadOnlyList<DnsRecord> authorityRecords,
            IReadOnlyList<DnsRecord> additionalRecords)
        {
            this.Id = id;
            this.ResponseCode = responseCode;
            this.IsAuthoritative = isAuthoritative;
            this.IsTruncated = isTruncated;
            this.RecursionAvailable = recursionAvailable;
            this.Questions = questions;
            this.Answers = answers;
            this.AuthorityRecords = authorityRecords;
            this.AdditionalRecords = additionalRecords;
        }

        /// <summary>
        ///     Gets the 16-bit query identifier echoed from the request.
        /// </summary>
        public int Id { get; }

        /// <summary>
        ///     Gets the DNS response code (RCODE).
        /// </summary>
        public DnsResponseCode ResponseCode { get; }

        /// <summary>
        ///     Gets a value indicating whether the responding server is authoritative for the queried name.
        /// </summary>
        public bool IsAuthoritative { get; }

        /// <summary>
        ///     Gets a value indicating whether the response was truncated and the client should retry over TCP.
        /// </summary>
        public bool IsTruncated { get; }

        /// <summary>
        ///     Gets a value indicating whether recursion is available on the server.
        /// </summary>
        public bool RecursionAvailable { get; }

        /// <summary>
        ///     Gets the question section entries.
        /// </summary>
        public IReadOnlyList<DnsQuestion> Questions { get; }

        /// <summary>
        ///     Gets the answer section resource records.
        /// </summary>
        public IReadOnlyList<DnsRecord> Answers { get; }

        /// <summary>
        ///     Gets the authority section resource records.
        /// </summary>
        public IReadOnlyList<DnsRecord> AuthorityRecords { get; }

        /// <summary>
        ///     Gets the additional section resource records.
        /// </summary>
        public IReadOnlyList<DnsRecord> AdditionalRecords { get; }
    }
}
