namespace DRIT.Mail.Rfc.Imap
{
    /// <summary>
    ///     Specifies how STORE modifies message flags (RFC 9051 §6.4.6).
    /// </summary>
    public enum ImapFlagOperation
    {
        /// <summary>
        ///     Replace the flags entirely (<c>FLAGS</c>).
        /// </summary>
        Set,

        /// <summary>
        ///     Add flags to the existing set (<c>+FLAGS</c>).
        /// </summary>
        Add,

        /// <summary>
        ///     Remove flags from the existing set (<c>-FLAGS</c>).
        /// </summary>
        Remove,
    }
}