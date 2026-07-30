namespace DRIT.Mail.Rfc.Net
{
    /// <summary>
    ///     DNS record type codes (RFC 1035 §3.2.2, plus common extensions).
    /// </summary>
    internal enum DnsRecordType : ushort
    {
        A = 1,
        Ns = 2,
        Cname = 5,
        Soa = 6,
        Ptr = 12,
        Mx = 15,
        Txt = 16,
        Aaaa = 28,
        Srv = 33,
    }
}