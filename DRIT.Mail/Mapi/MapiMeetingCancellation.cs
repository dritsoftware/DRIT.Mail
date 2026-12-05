namespace DRIT.Mail.Mapi
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.8 Meeting Cancellation Object
    /// </remarks>
    public class MapiMeetingCancellation : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMeetingCancellation"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiMeetingCancellation(IMapiPropertyReader mapiPropertyReader,IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        ///     Gets or sets the specific type of the Message object.
        /// </summary>
        /// <remarks>
        ///     The value of the PidTagMessageClass property ([MS-OXCMSG] section 2.2.1.3) MUST be 
        ///     "IPM.Schedule.Meeting.Canceled".
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.8.1 PidTagMessageClass Property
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
        ///     Gets or sets an implementation-dependent localized message that indicates that the meeting was canceled. 
        /// </summary>
        /// <remarks>
        ///     For example, in English, this property can be set to "Canceled".
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.7.2 PidTagSubjectPrefix Property
        ///     </para>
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
        ///     Gets or sets a value set to "olFree" (0x00000000).
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXOCAL 2.2.8.3 PidLidIntendedBusyStatus Property
        /// </remarks>
        public int? IntendedBusyStatus
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidIntendedBusyStatus);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidIntendedBusyStatus, value);
            }
        }

        /// <summary>     
        ///     Gets or sets a value set to "respNotResponded" (0x00000005).
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.8.4 PidLidResponseStatus Property
        /// </remarks>
        public int? ResponseStatus
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidResponseStatus);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidResponseStatus,value);
            }
        }

        /// <summary>     
        ///     Gets or sets a value set to "olFree" (0x00000000).
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.8.5 PidLidBusyStatus Property
        /// </remarks>
        public int? BusyStatus
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidBusyStatus);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidBusyStatus, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the type of Meeting Cancellation object.
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be set to one listed in the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Request type</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>mtgEmpty</term>
        ///             <term>0x00000000</term>
        ///             <term>Unspecified.</term>
        ///         </item>
        ///         <item>
        ///             <term>mtgDelegatorCopy</term>
        ///             <term>0x00000001</term>
        ///             <term>his is set on the delegator's copy when a delegate will handle meeting-related objects.</term>
        ///         </item>         
        ///     </list>
        ///     Reference: MS-OXOCAL 2.2.8.6 PidLidMeetingType Property
        /// </remarks>
        public int? MeetingType
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Meeting, Constants.PidLidMeetingType);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Meeting, Constants.PidLidMeetingType, value);
            }
        }
    }
}
