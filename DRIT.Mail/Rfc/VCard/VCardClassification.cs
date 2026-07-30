namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     Specifies the classification of a vCard (RFC 2426 §3.6.1).
    /// </summary>
    public enum VCardClassification
    {
        /// <summary>
        ///     Public classification — the vCard may be freely shared.
        /// </summary>
        Public,

        /// <summary>
        ///     Private classification — the vCard should not be shared.
        /// </summary>
        Private,

        /// <summary>
        ///     Confidential classification — the vCard should be treated as confidential.
        /// </summary>
        Confidential,
    }
}