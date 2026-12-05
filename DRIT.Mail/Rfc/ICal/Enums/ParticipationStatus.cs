namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the participation status (RFC 5545 §3.2.12) of a calendar user within a
    ///     calendar component.
    /// </summary>
    public enum ParticipationStatus
    {
        /// <summary>
        ///     Needs action — the user needs to respond.
        /// </summary>
        NeedsAction,

        /// <summary>
        ///     Accepted — the user has accepted.
        /// </summary>
        Accepted,

        /// <summary>
        ///     Declined — the user has declined.
        /// </summary>
        Declined,

        /// <summary>
        ///     Tentative — the user has tentatively accepted.
        /// </summary>
        Tentative,

        /// <summary>
        ///     Delegated — the user has delegated.
        /// </summary>
        Delegated,

        /// <summary>
        ///     Completed — the to-do has been completed (for VTODO).
        /// </summary>
        Completed,

        /// <summary>
        ///     In process — the to-do is in process (for VTODO).
        /// </summary>
        InProcess,
    }
}
