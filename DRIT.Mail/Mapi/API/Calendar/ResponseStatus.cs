namespace DRIT.Mail.Mapi.API.Calendar
{
    /// <summary>
    ///     Specifies the response status of an attendee on a Meeting object.
    /// </summary>
    /// <remarks>
    ///     MS-OXOCAL 2.2.1.11 PidLidResponseStatus Property
    ///     Reference: OlResponseStatus enumeration
    /// </remarks>
    public enum ResponseStatus
    {
        /// <summary>
        ///     No response is required for this object.
        /// </summary>
        /// <remarks>
        ///     PidLidResponseStatus - respNone
        ///     OlResponseStatus.olResponseNone
        /// </remarks>
        None = 0x00000000,

        /// <summary>
        ///     This Meeting object belongs to the organizer.
        /// </summary>
        Organized = 0x00000001,

        /// <summary>
        ///     This value on the attendee's Meeting object indicates that the attendee has tentatively
        ///     accepted the Meeting Request object.
        /// </summary>
        Tentative = 0x00000002,

        /// <summary>
        ///     This value on the attendee's Meeting object indicates that the attendee has accepted the Meeting Request object.
        /// </summary>
        Accepted = 0x00000003,

        /// <summary>
        ///     This value on the attendee's Meeting object indicates that the attendee has declined the Meeting Request object.
        /// </summary>
        Declined = 0x00000004,

        /// <summary>
        ///     This value on the attendee's Meeting object indicates that the attendee has not yet responded. 
        ///     This value is on the Meeting Request object, Meeting Update object, and Meeting Cancellation object.
        /// </summary>
        NotResponded = 0x00000005
    }
}
