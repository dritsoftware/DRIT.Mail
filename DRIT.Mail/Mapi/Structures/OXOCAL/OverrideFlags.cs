namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;

    /// <summary>
    /// Defines the available override flags values.
    /// </summary>
    [Flags]
    internal enum OverrideFlags : ushort
    {
        /// <summary>
        ///     Indicates that the Subject, SubjectLength, and SubjectLength2 fields are present.
        /// </summary>
        ARO_SUBJECT = 0x0001,

        /// <summary>
        ///     Indicates that the MeetingType field is present.
        /// </summary>
        ARO_MEETINGTYPE = 0x0002,

        /// <summary>
        ///     Indicates that the ReminderDelta field is present.
        /// </summary>
        ARO_REMINDERDELTA = 0x0004,

        /// <summary>
        ///     Indicates that the ReminderSet field is present.
        /// </summary>
        ARO_REMINDER = 0x0008,

        /// <summary>
        ///     Indicates that the Location, LocationLength, and
        ///     LocationLength2 fields are present.
        /// </summary>
        ARO_LOCATION = 0x0010,

        /// <summary>
        ///     Indicates that the BusyStatus field is present.
        /// </summary>
        ARO_BUSYSTATUS = 0x0020,

        /// <summary>
        ///     Indicates that the attachment field is present.
        /// </summary>
        ARO_ATTACHMENT = 0x0040,

        /// <summary>
        ///     Indicates that the SubType field is present.
        /// </summary>
        ARO_SUBTYPE = 0x0080,

        /// <summary>
        ///     Reserved for future use and MUST NOT be set.
        /// </summary>
        ARO_APPTCOLOR = 0x0100,

        /// <summary>
        ///     Indicates that the Exception Embedded Message object
        ///     has the PidTagRtfCompressed property ([MSOXCMSG] section 2.2.1.56.4) set on it.
        /// </summary>
        ARO_EXCEPTIONAL_BODY = 0x0200
    }
}
