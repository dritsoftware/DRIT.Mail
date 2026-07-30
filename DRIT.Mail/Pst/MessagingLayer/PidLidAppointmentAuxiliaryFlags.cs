using DRIT.Mail.Pst.Shared.Bytes;

namespace DRIT.Mail.Pst.MessagingLayer
{
    /// <summary>
    ///     The PidLidAppointmentAuxiliaryFlags property ([MS-OXPROPS] section 2.8) specifies a bit field that describes the auxiliary state of the object. 
    ///     This property is not required.
    /// </summary>
    /// <remarks>
    ///     MS-OXOCAL: 2.2.1.3 PidLidAppointmentAuxiliaryFlags Property
    /// </remarks>
    internal class PidLidAppointmentAuxiliaryFlags
    {
        public PidLidAppointmentAuxiliaryFlags(int value)
        {
            this.Value = value;
        }


        public int Value { get; set; }


        /// <summary>
        ///     This flag indicates that the Calendar object was copied from another Calendar folder.         
        /// </summary>
        /// <remarks>
        ///     A - auxApptFlagCopied (1 bit)
        /// </remarks>
        public bool Copied
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 0);
            }

            set
            {
                BitManipulation.SetBit(this.Value, 0, value);
            }
        }

        /// <summary>
        ///     This flag on a Meeting Request object indicates that the client or server can require that a 
        ///     Meeting Response object be sent to the organizer when a response is chosen.
        /// </summary>
        /// <remarks>
        ///      B - auxApptFlagForceMtgResponse (1 bit):
        /// </remarks>
        public bool ForceMtgResponse
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 1);
            }

            set
            {
                BitManipulation.SetBit(this.Value, 1, value);
            }
        }

        /// <summary>
        ///     This flag on a Meeting Request object indicates that it was forwarded by the organizer or another recipient (2),
        ///     rather than sent directly from the organizer.
        /// </summary>
        /// <remarks>
        ///     C - auxApptFlagForwarded (1 bit):
        /// </remarks>
        public bool Forwarded
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 2);
            }

            set
            {
                BitManipulation.SetBit(this.Value, 2, value);
            }
        }

        /// <summary>
        ///     This flag is set when the meeting request is a Repair Update Message sent from a server-side calendar repair system.
        /// </summary>
        /// <remarks>
        ///     F - auxApptFlagRepairUpdateMessage (1 bit):
        /// </remarks>
        public bool RepairUpdateMessage
        {
            get
            {
                return BitManipulation.GetBit(this.Value, 5);
            }

            set
            {
                BitManipulation.SetBit(this.Value, 5, value);
            }
        }
    }
}
