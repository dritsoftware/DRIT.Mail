namespace DRIT.Mail.Rfc.Dkim
{
    /// <summary>
    ///     DKIM canonicalization modes (RFC 6376 §3.4). Controls how headers and
    ///     body are normalized before hashing.
    /// </summary>
    public enum DkimCanonicalizationMode
    {
        /// <summary>
        ///     Simple canonicalization (§3.4.1, §3.4.3). The data is used as-is,
        ///     with only trailing empty lines removed from the body.
        /// </summary>
        Simple,

        /// <summary>
        ///     Relaxed canonicalization (§3.4.2, §3.4.4). Whitespace is normalized
        ///     and trailing whitespace is removed.
        /// </summary>
        Relaxed,
    }
}