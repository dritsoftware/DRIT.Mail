namespace DRIT.Mail.Rfc.Dkim
{
    using System;

    using DRIT.Mail.Rfc.Net;

    /// <summary>
    ///     Default DNS-based DKIM key resolver (RFC 6376 §3.6). Queries the TXT record at
    ///     <c>&lt;selector&gt;._domainkey.&lt;domain&gt;</c> and parses the response.
    /// </summary>
    public sealed class DkimDnsKeyResolver : IDkimKeyResolver
    {
        private readonly DnsClient dnsClient;

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimDnsKeyResolver"/> class
        ///     with a default DNS client.
        /// </summary>
        public DkimDnsKeyResolver()
            : this(new DnsClient())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimDnsKeyResolver"/> class
        ///     with the specified DNS client.
        /// </summary>
        /// <param name="dnsClient">The DNS client to use for TXT record lookup.</param>
        public DkimDnsKeyResolver(DnsClient dnsClient)
        {
            this.dnsClient = dnsClient ?? throw new ArgumentNullException(nameof(dnsClient));
        }

        /// <summary>
        ///     Resolves the DKIM key record for the given selector and domain by querying
        ///     the TXT record at <c>&lt;selector&gt;._domainkey.&lt;domain&gt;</c>.
        /// </summary>
        /// <param name="selector">The selector (s= tag).</param>
        /// <param name="domain">The signing domain (d= tag).</param>
        /// <returns>
        ///     The parsed <see cref="DkimKeyRecord"/>, or null if no TXT record was found.
        /// </returns>
        /// <exception cref="DkimException">
        ///     Thrown on a temporary DNS failure (timeout, server error).
        /// </exception>
        public DkimKeyRecord? Resolve(string selector, string domain)
        {
            if (selector == null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            if (domain == null)
            {
                throw new ArgumentNullException(nameof(domain));
            }

            string dnsName = selector + "._domainkey." + domain;

            System.Collections.Generic.IReadOnlyList<string> records;
            try
            {
                records = this.dnsClient.ResolveTxtRecords(dnsName);
            }
            catch (DnsException ex)
            {
                throw new DkimException("DNS lookup failed for '" + dnsName + "'.", ex);
            }

            foreach (string record in records)
            {
                if (record == null)
                {
                    continue;
                }

                if (IndexOf(record, "v=DKIM1", ignoreCase: true) < 0 &&
                    IndexOf(record, "k=rsa", ignoreCase: true) < 0 &&
                    record.IndexOf("p=", StringComparison.Ordinal) < 0)
                {
                    continue;
                }

                try
                {
                    return DkimKeyRecord.Parse(record);
                }
                catch (DkimException)
                {
                    continue;
                }
            }

            return null;
        }

        private static int IndexOf(string haystack, string needle, bool ignoreCase)
        {
            return haystack.IndexOf(needle, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }
    }
}