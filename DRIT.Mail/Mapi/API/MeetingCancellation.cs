namespace DRIT.Mail.Mapi.API
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API.Calendar;

    /// <summary>
    /// Represents the MeetingCancellation class.
    /// </summary>
    public class MeetingCancellation : Message
    {
        private MapiMeetingCancellation _mapiMeetingCancellation;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingCancellation"/> class.
        /// </summary>
        public MeetingCancellation(MapiMeetingCancellation mapiMeetingCancellation)
            : base(mapiMeetingCancellation)
        {
            this._mapiMeetingCancellation = mapiMeetingCancellation;
        }

        /// <summary>
        /// The IntendedBusyStatus method.
        /// </summary>
        public BusyStatus? IntendedBusyStatus
        {
            get
            {
                if (!this._mapiMeetingCancellation.IntendedBusyStatus.HasValue)
                {
                    return null;
                }
                return (BusyStatus)this._mapiMeetingCancellation.IntendedBusyStatus.Value;
            }

            set
            {
                if (!value.HasValue)
                {
                    this._mapiMeetingCancellation.IntendedBusyStatus = null;
                    return;
                }

                this._mapiMeetingCancellation.IntendedBusyStatus = (int)value.Value;
            }
        }
    }
}
