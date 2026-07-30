namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the time transparency of an event (RFC 5545 §3.8.2.7), whether the event
    ///     blocks free/busy time searches.
    /// </summary>
    public enum Transparency
    {
        /// <summary>
        ///     Opaque — the event blocks free/busy time.
        /// </summary>
        Opaque,

        /// <summary>
        ///     Transparent — the event does not block free/busy time.
        /// </summary>
        Transparent,
    }
}