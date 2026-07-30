namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the status of a journal entry (RFC 5545 §3.8.3.2).
    /// </summary>
    public enum JournalStatus
    {
        /// <summary>
        ///     Draft — the journal is a draft.
        /// </summary>
        Draft,

        /// <summary>
        ///     Final — the journal is final.
        /// </summary>
        Final,

        /// <summary>
        ///     Cancelled — the journal has been cancelled.
        /// </summary>
        Cancelled,
    }
}