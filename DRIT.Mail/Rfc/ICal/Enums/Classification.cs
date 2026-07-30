namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the classification of a calendar component (RFC 5545 §3.8.1.3), the
    ///     access classification.
    /// </summary>
    public enum Classification
    {
        /// <summary>
        ///     Public — the component is public.
        /// </summary>
        Public,

        /// <summary>
        ///     Private — the component is private.
        /// </summary>
        Private,

        /// <summary>
        ///     Confidential — the component is confidential.
        /// </summary>
        Confidential,
    }
}