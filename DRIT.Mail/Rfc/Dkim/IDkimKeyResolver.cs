namespace DRIT.Mail.Rfc.Dkim
{
    /// <summary>
    ///     Resolves DKIM public keys from DNS (RFC 6376 §3.6). Implementations retrieve
    ///     the TXT record at <c>&lt;selector&gt;._domainkey.&lt;domain&gt;</c> and parse
    ///     it into a <see cref="DkimKeyRecord"/>.
    /// </summary>
    public interface IDkimKeyResolver
    {
        /// <summary>
        ///     Resolves the DKIM key record for the given selector and domain.
        /// </summary>
        /// <param name="selector">The selector (s= tag).</param>
        /// <param name="domain">The signing domain (d= tag).</param>
        /// <returns>
        ///     The parsed <see cref="DkimKeyRecord"/>, or null if no key record was found
        ///     (e.g., the DNS name does not exist).
        /// </returns>
        /// <exception cref="DkimException">
        ///     Thrown on a temporary DNS failure (timeout, server error). The verifier
        ///     treats this as a "temperror".
        /// </exception>
        DkimKeyRecord? Resolve(string selector, string domain);
    }
}