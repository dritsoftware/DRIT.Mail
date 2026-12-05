namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the participation role (RFC 5545 §3.2.16) of a calendar user within a
    ///     calendar component.
    /// </summary>
    public enum ParticipationRole
    {
        /// <summary>
        ///     Chair — the chair of the calendar component.
        /// </summary>
        Chair,

        /// <summary>
        ///     Required participant — the user is a required participant.
        /// </summary>
        RequiredParticipant,

        /// <summary>
        ///     Optional participant — the user is an optional participant.
        /// </summary>
        OptionalParticipant,

        /// <summary>
        ///     Non-participant — the user is a non-participant (informational copy).
        /// </summary>
        NonParticipant,
    }
}
