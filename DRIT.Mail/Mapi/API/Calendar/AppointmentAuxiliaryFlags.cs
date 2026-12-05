namespace DRIT.Mail.Mapi.API.Calendar
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.Shared.Bytes;

    /// <summary>
    ///     Represents flags in the AppointmentAuxiliaryFlags property value.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.1.3 PidLidAppointmentAuxiliaryFlags Property
    /// </remarks>
    public class AppointmentAuxiliaryFlags 
    {
        private MapiAppointment _mapiAppointment;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentAuxiliaryFlags"/> class.
        /// </summary>
        /// <param name="mapiAppointment">The mapi appointment used by the operation.</param>
        public AppointmentAuxiliaryFlags(MapiAppointment mapiAppointment)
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
                return _mapiAppointment.AppointmentAuxiliaryFlags ?? 0;
            }

            set
            {
                _mapiAppointment.AppointmentAuxiliaryFlags = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object has value.
        /// </summary>
        public bool HasValue
        {
            get
            {
                return _mapiAppointment.AppointmentAuxiliaryFlags.HasValue;
            }
        }

        /// <summary>
        ///    Gets or sets a flag indicates that the Calendar object was copied from another Calendar folder.
        /// </summary>
        /// <remarks>
        ///     A - auxApptFlagCopied (1 bit)
        /// </remarks>
        public bool Copied
        {
            get
            {
                return GetApptFlagCopied(Value);
            }

            set
            {
                Value = SetApptFlagCopied(Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets a flag on a Meeting Request object indicates
        ///     that the client or server can require that a Meeting Response object be sent to the organizer
        ///     when a response is chosen.
        /// </summary>
        /// <remarks>
        ///     B - auxApptFlagForceMtgResponse (1 bit)
        /// </remarks>
        public bool ForceMeetingResponse
        {
            get
            {
                return GetApptFlagForceMtgResponse(Value);
            }

            set
            {
                Value = SetApptFlagForceMtgResponse(Value, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the Meeting Request object was
        ///     forwarded by the organizer or another recipient, rather than sent directly from the
        ///     organizer.
        /// </summary>
        /// <remarks>
        ///     C - auxApptFlagForwarded (1 bit)
        /// </remarks>
        public bool Forwarded
        {
            get
            {
                return GetApptFlagForwarded(Value);
            }

            set
            {
                Value = SetApptFlagForwarded(Value, value);
            }
        }

        /// <summary>
        ///     This flag is set when the meeting request is a Repair Update Message sent from a server-side calendar repair system.
        /// </summary>
        /// <remarks>
        ///     F - auxApptFlagRepairUpdateMessage (1 bit)
        /// </remarks>
        public bool RepairUpdateMessage
        {
            get
            {
                return GetApptFlagRepairUpdateMessage(Value);
            }

            set
            {
                Value = SetApptFlagRepairUpdateMessage(Value, value);
            }
        }

        internal static bool GetApptFlagCopied(int value)
        {
            return BitManipulation.GetBit(value, 0);
        }

        internal static int SetApptFlagCopied(int value, bool apptFlagCopied)
        {
            return BitManipulation.SetBit(value, 0, apptFlagCopied);
        }

        internal static bool GetApptFlagForceMtgResponse(int value)
        {
            return BitManipulation.GetBit(value, 1);
        }

        internal static int SetApptFlagForceMtgResponse(int value, bool apptFlagForceMtgResponse)
        {
            return BitManipulation.SetBit(value, 1, apptFlagForceMtgResponse);
        }

        internal static bool GetApptFlagForwarded(int value)
        {
            return BitManipulation.GetBit(value, 2);
        }

        internal static int SetApptFlagForwarded(int value, bool apptFlagForwarded)
        {
            return BitManipulation.SetBit(value, 2, apptFlagForwarded);
        }

        internal static bool GetApptFlagRepairUpdateMessage(int value)
        {
            return BitManipulation.GetBit(value, 3);
        }

        internal static int SetApptFlagRepairUpdateMessage(int value, bool apptFlagRepairUpdateMessage)
        {
            return BitManipulation.SetBit(value, 3, apptFlagRepairUpdateMessage);
        }
    }
}
