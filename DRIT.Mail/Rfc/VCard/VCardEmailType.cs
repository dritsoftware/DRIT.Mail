namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     Specifies the type of an email address (RFC 6350 §6.4.2, RFC 2426 §3.3.2).
    /// </summary>
    public enum VCardEmailType
    {
        /// <summary>
        ///     Internet email address (RFC 5322).
        /// </summary>
        Internet,

        /// <summary>
        ///     X.400 email address.
        /// </summary>
        X400,

        /// <summary>
        ///     Preferred email address.
        /// </summary>
        Preferred,
    }
}