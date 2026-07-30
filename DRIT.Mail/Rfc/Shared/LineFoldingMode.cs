namespace DRIT.Mail.Rfc.Shared
{
    /// <summary>
    ///     Specifies how line folding (unfolding) is handled by <see cref="LineReader"/>.
    /// </summary>
    public enum LineFoldingMode
    {
        /// <summary>
        ///     No unfolding. Each line is returned as-is.
        /// </summary>
        None,

        /// <summary>
        ///     RFC 5322 §2.2.3 unfolding. A CRLF immediately followed by at least one SP or HTAB
        ///     is a continuation. The CRLF is removed; the whitespace is retained.
        /// </summary>
        Mime,

        /// <summary>
        ///     RFC 5545 §3.1 / RFC 6350 §3.2 unfolding. A CRLF immediately followed by a single
        ///     linear whitespace character is a continuation. Both the CRLF and the single
        ///     whitespace character are removed.
        /// </summary>
        TextLine,
    }
}