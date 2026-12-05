namespace DRIT.Mail.Mapi
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.9 Meeting Forward Notification Object
    /// </remarks>
    public class MapiMeetingForwardNotification : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMeetingForwardNotification"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiMeetingForwardNotification(IMapiPropertyReader mapiPropertyReader,IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        ///     Gets or sets the specific type of the Message object.
        /// </summary>
        /// <remarks>
        ///     The value of the MessageClass property MUST be 
        ///     "IPM.Schedule.Meeting.Notification.Forward".
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.9.1 PidTagMessageClass Property
        ///     </para>
        /// </remarks>
        public override string MessageClass
        {
            get
            {
                return this.GetString(Constants.PidTagMessageClass);
            }

            set
            {
                this.SetString(Constants.PidTagMessageClass, value);
            }
        }

        /// <summary>
        ///     Gets or sets a localized string that indicates that the object is a Meeting Forward Notification object.
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXOCAL 2.2.9.2 PidTagSubjectPrefix Property
        /// </remarks>
        public override string SubjectPrefix
        {
            get
            {
                return this.GetString(Constants.PidTagSubjectPrefix);
            }

            set
            {
                this.SetString(Constants.PidTagSubjectPrefix, value);
            }
        }

        /// <summary>     
        ///     Gets or sets a list of RecipientRow structures that indicate the 
        ///     recipients of a meeting forward.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.9.3 PidLidForwardNotificationRecipients Property
        /// </remarks>
        public byte[] ForwardNotificationRecipients
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Appointment, Constants.PidLidForwardNotificationRecipients);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Appointment, Constants.PidLidForwardNotificationRecipients,value);
            }
        }

        /// <summary>     
        ///     Gets or sets the Meeting Forward Notification object was out-of-date when it was received.
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXOCAL 2.2.9.4 PidLidPromptSendUpdate Property
        /// </remarks>
        public bool? PromptSendUpdate
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidPromptSendUpdate);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidPromptSendUpdate, value);
            }
        }
    }
}
