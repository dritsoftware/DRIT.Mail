namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     Specifies the vCard version (RFC 6350 §3.6.9, RFC 2426, informal 2.1).
    /// </summary>
    public enum VCardVersion
    {
        /// <summary>
        ///     vCard 2.1 (informal specification).
        /// </summary>
        V21,

        /// <summary>
        ///     vCard 3.0 (RFC 2426).
        /// </summary>
        V30,

        /// <summary>
        ///     vCard 4.0 (RFC 6350).
        /// </summary>
        V40,
    }
}