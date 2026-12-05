namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the status of a to-do (RFC 5545 §3.8.2.2).
    /// </summary>
    public enum TodoStatus
    {
        /// <summary>
        ///     Needs action — the to-do needs action.
        /// </summary>
        NeedsAction,

        /// <summary>
        ///     In progress — the to-do is in progress (deprecated alias).
        /// </summary>
        InProgress,

        /// <summary>
        ///     Completed — the to-do is completed.
        /// </summary>
        Completed,

        /// <summary>
        ///     In process — the to-do is in process.
        /// </summary>
        InProcess,

        /// <summary>
        ///     Cancelled — the to-do has been cancelled.
        /// </summary>
        Cancelled,
    }
}
