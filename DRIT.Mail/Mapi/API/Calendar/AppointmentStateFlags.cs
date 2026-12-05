namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    ///     Represents flags in the AppointmentStateFlags property value.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.1.10 PidLidAppointmentStateFlags Property
    /// </remarks>
    public class AppointmentStateFlags
    {
        private MapiAppointment _mapiAppointment;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentStateFlags"/> class.
        /// </summary>
        /// <param name="mapiAppointment">The mapi appointment used by the operation.</param>
        public AppointmentStateFlags(MapiAppointment mapiAppointment)
        {
            _mapiAppointment = mapiAppointment;

        }

        /// <summary>
        /// Gets or sets the value; a value that is not set is 0, and reading does not set it.
        /// </summary>
        public int Value
        {
            get
            {
                return _mapiAppointment.AppointmentStateFlags ?? 0;
            }

            set
            {
                _mapiAppointment.AppointmentStateFlags = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object has value.
        /// </summary>
        public bool HasValue
        {
            get
            {
                return _mapiAppointment.AppointmentStateFlags.HasValue;
            }
        }

        /// <summary>
        ///    Gets or sets a flag indicating that the object is a Meeting object or a meetingrelated object.
        /// </summary>
        /// <remarks>
        ///     M - asfMeeting (1 bit)
        /// </remarks>
        public bool Meeting
        {
            get
            {
                return BitManipulation.GetBit(Value, 0);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 0, value);
            }
        }

        /// <summary>
        ///    Gets or sets a flag indicating that the represented object was received from someone else.
        /// </summary>
        /// <remarks>
        ///     R - asfReceived (1 bit)
        /// </remarks>
        public bool Received
        {
            get
            {
                return BitManipulation.GetBit(Value, 1);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 1, value);
            }
        }

        /// <summary>
        ///    Gets or sets a flag indicating that the Meeting object that is represented by the object has been canceled.
        /// </summary>
        /// <remarks>
        ///     C - asfCanceled (1 bit)
        /// </remarks>
        public bool Canceled
        {
            get
            {
                return BitManipulation.GetBit(Value, 2);
            }

            set
            {
                Value = BitManipulation.SetBit(Value, 2, value);
            }
        }
    }
}
