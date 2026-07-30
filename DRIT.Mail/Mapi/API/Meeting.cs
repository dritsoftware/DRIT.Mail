namespace DRIT.Mail.Mapi.API
{
    using System;

    using DRIT.Mail.Mapi;

    /// <summary>
    ///     Represents a meeting request or response item, extending <see cref="Appointment"/> with meeting-specific behaviour.
    /// </summary>
    public class Meeting : Appointment
    {
        private MapiMeeting _mapiMeeting;

        /// <summary>
        ///     Initialises a new instance of <see cref="Meeting"/> backed by the given MAPI meeting node.
        /// </summary>
        /// <param name="mapiMeeting">The underlying MAPI meeting node.</param>
        public Meeting(MapiMeeting mapiMeeting):base(mapiMeeting)
        {
            this._mapiMeeting = mapiMeeting;
        }

        /// <summary>
        ///     Initialises a new instance of <see cref="Meeting"/> with an explicit time zone.
        /// </summary>
        /// <param name="mapiMeeting">The underlying MAPI meeting node.</param>
        /// <param name="timeZoneInfo">The time zone to apply to start and end times.</param>
        public Meeting(MapiMeeting mapiMeeting, TimeZoneInfo timeZoneInfo)
            : base(mapiMeeting, timeZoneInfo)
        {
        }
    }
}
