using DRIT.Mail.Pst.Shared.Bytes;

namespace DRIT.Mail.Pst.MessagingLayer
{
    /// <summary>
    /// The PidLidAppointmentStateFlags property ([MS-OXPROPS] section 2.31) 
    /// is a bit field that specifies the appointment state of the object. 
    /// This property is not required. The individual flags that can be set are as follows.
    /// </summary>
    /// <remarks>
    ///     2.2.1.10 PidLidAppointmentStateFlags Property
    /// </remarks>
    internal class PidLidAppointmentStateFlags
    {
        public PidLidAppointmentStateFlags(int value)
        {
            this.Value = value;
        }

        public int Value { get; set; }

        /// <summary>     
        ///     This flag indicates that the object is a Meeting object or a meeting-related object.
        /// </summary>
        /// <remarks>
        ///     M - asfMeeting (1 bit).
        /// </remarks>
        public bool Meeting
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
        ///      This flag indicates that the represented object was received from someone else.
        /// </summary>
        /// <remarks>
        ///     R - asfReceived (1 bit):
        /// </remarks>
        public bool Received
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
        ///     This flag indicates that the Meeting object that is represented by the object has been canceled.
        /// </summary>
        /// <remarks>
        ///     C - asfCanceled (1 bit):
        /// </remarks>
        public bool Canceled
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
    }
}
