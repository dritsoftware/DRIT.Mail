namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the status of a calendar event (RFC 5545 §3.8.1.11).
    /// </summary>
    public enum EventStatus
    {
        /// <summary>
        ///     Tentative — the event is tentative.
        /// </summary>
        Tentative,

        /// <summary>
        ///     Confirmed — the event is confirmed.
        /// </summary>
        Confirmed,

        /// <summary>
        ///     Cancelled — the event has been cancelled.
        /// </summary>
        Cancelled,
    }
}