namespace DRIT.Mail.Mapi.API.Calendar
{
    /// <summary>
    ///     Describes the user's availability during a calendar appointment.
    /// </summary>
    /// <remarks>
    ///     Reference:
    ///         MS-OXOCAL 2.2.1.2 PidLidBusyStatus Property
    ///         OlBusyStatus enumeration
    /// </remarks>
    public enum BusyStatus
    {
        /// <summary>
        ///     The user is available.
        /// </summary>
        Free = 0x00000000,

        /// <summary>
        ///     The user has a tentative event scheduled.
        /// </summary>
        Tentative = 0x00000001,

        /// <summary>
        ///     The user is busy.
        /// </summary>
        Busy = 0x00000002,

        /// <summary>
        ///     The user is Out of Office (OOF).
        /// </summary>
        OutOfOffice = 0x00000003,

        /// <summary>
        ///     The user is working from a location other than the office.
        /// </summary>
        WorkingElsewhere = 0x00000004
    }
}
