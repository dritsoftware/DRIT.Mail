namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides mapi meeting functionality.
    /// </summary>
    public class MapiMeeting : MapiAppointment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMeeting"/> class.
        /// </summary>
        public MapiMeeting()
            : this(new StubMapiPropertyReaderWriter())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMeeting"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiMeeting(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : this(mapiPropertyReaderWriter, mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMeeting"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiMeeting(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        #region Meeting Object

        /// <summary>
        ///     Gets or sets a value on
        ///     the organizer's Meeting object indicates the date and time at which the
        ///     PidLidAppointmentSequence property (section 2.2.1.1) was last modified. The value is specified
        ///     in UTC.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.1 PidLidAppointmentSequenceTime Property
        /// </remarks>
        public DateTime? AppointmentSequenceTime
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentSequenceTime);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentSequenceTime, value);
            }
        }


        /// <summary>
        ///     Gets or sets a value that
        ///     indicates to the organizer the last sequence number that was sent to any attendee. 
        ///     This property has no meaning for an attendee.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.2 PidLidAppointmentLastSequence Property
        /// </remarks>
        public int? AppointmentLastSequence
        {
            get
            {
                return this.GetNullableInteger32(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentLastSequence);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentLastSequence, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date and time at which the attendee responded to a received
        ///     Meeting Request object or Meeting Update object.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.3 PidLidAppointmentReplyTime Property
        /// </remarks>
        public DateTime? AppointmentReplyTime
        {
            get
            {
                return this.GetNullableTime(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentReplyTime);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentReplyTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether invitations have
        ///     been sent for the meeting that this Meeting object represents.
        /// </summary>
        /// <remarks>
        ///     After this value is set to TRUE on a Meeting object, it MUST NOT be changed.
        ///     Reference: MS-OXOCAL 2.2.4.4 PidLidFInvited Property
        /// </remarks>
        /// <returns>
        ///     false or null indicates that a Meeting Request object has never been sent.
        ///     TRUE indicates that a Meeting Request object has been sent.
        /// </returns>
        public bool? FInvited
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFInvited);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFInvited, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value on the attendee's
        ///     Meeting object specifies the user who last replied to the meeting request or meeting update. This
        ///     property is set only for a delegator when a delegate responded. The value is equal to the
        ///     PidTagMailboxOwnerName property ([MS-OXCSTOR] section 2.2.2.1) for the delegate's
        ///     message store. This property has no meaning for the organizer.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.5 PidLidAppointmentReplyName Property
        /// </remarks>
        public string AppointmentReplyName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentReplyName);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentReplyName, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that specifies the
        ///     number of attendees who have sent counter proposals that have not been accepted or rejected by
        ///     the organizer.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.6 PidLidAppointmentProposalNumber Property
        /// </remarks>
        public int? AppointmentProposalNumber
        {
            get
            {
                return this.GetNullableInteger32(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentProposalNumber);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposalNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether there are counter proposals that have not been accepted or rejected (by the organizer).
        ///     This property has no meaning for an attendee.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.7 PidLidAppointmentCounterProposal Property
        /// </remarks>
        public bool? AppointmentCounterProposal
        {
            get
            {
                return this.GetNullableBoolean(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentCounterProposal);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentCounterProposal, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the value of the Location property is automatically set.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.8 PidLidAutoFillLocation Property
        /// </remarks>
        /// <returns>
        ///     true on the organizer's Meeting object indicates that the value of the Location property
        ///     is set to the DisplayName property from the
        ///     RecipientRow structure.
        ///     false or null indicates that the value of the PidLidLocation
        ///     property is not automatically set.
        /// </returns>
        public bool? AutoFillLocation
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAutoFillLocation);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAutoFillLocation, value);
            }
        }

        #endregion

        #region Meeting-Related Objects

        /// <summary>
        ///     Gets or sets a value that controls how a
        ///     Message object is handled by the client in relation to certain user interface actions by the user, such as deleting
        ///     a message.
        ///     This property is set to a bitwise OR of zero or more of the following flags.
        /// </summary>
        /// <remarks>
        ///     The possible flag values of the SideEffects property are specified in [MS-OXCMSG] section 2.2.1.16.
        ///     All Meeting Request objects are to always include the following flags:
        ///     <list type="bullet">
        ///         <item>
        ///             <description>seOpenToDelete</description>
        ///         </item>
        ///         <item>
        ///             <description>seOpenToCopy</description>
        ///         </item>
        ///         <item>
        ///             <description>seOpenToMove</description>
        ///         </item>
        ///         <item>
        ///             <description>seCannotUndoDelete</description>
        ///         </item>
        ///         <item>
        ///             <description>seCannotUndoCopy</description>
        ///         </item>
        ///         <item>
        ///             <description>seCannotUndoMove</description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public override int? SideEffects
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidSideEffects);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidSideEffects, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date and time at which the meeting-related object was sent. The value is specified in UTC.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.5.2 PidLidAttendeeCriticalChange Property
        /// </remarks>
        public DateTime? AttendeeCriticalChange
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Meeting, Constants.PidLidAttendeeCriticalChange);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Meeting, Constants.PidLidAttendeeCriticalChange, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that SHOULD be the same as
        ///     the value of the PidLidLocation property from the associated Meeting
        ///     object.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.5.3 PidLidWhere Property
        /// </remarks>
        public string Where
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Meeting, Constants.PidLidWhere);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Meeting, Constants.PidLidWhere, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value when TRUE it indicates
        ///     that the Meeting Request object or Meeting Update object has been processed.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.5.4 PidLidServerProcessed Property
        /// </remarks>
        public bool? ServerProcessed
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.CalendarAssistant, Constants.PidLidServerProcessed);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.CalendarAssistant, Constants.PidLidServerProcessed, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates what
        ///     processing actions have been taken on the Meeting Request object or Meeting Update object.
        /// </summary>
        /// <remarks>
        ///     The following flags can be set.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>    
        ///         </listheader>
        ///         <item>
        ///             <term>cpsDelegatorWantsCopy</term>
        ///             <term>0x00000002</term>
        ///         </item>
        ///         <item>
        ///             <term>cpsCreatedOnPrincipal</term>
        ///             <term>0x00000010</term>
        ///         </item>
        ///         <item>
        ///             <term>cpsUpdatedCalItem</term>
        ///             <term>0x00000080</term>
        ///         </item>
        ///         <item>
        ///             <term>cpsCopiedOldProperties</term>
        ///             <term>0x00000100</term>
        ///         </item>
        ///         <item>
        ///             <term>cpsSendAutoResponse</term>
        ///             <term>0x00000400</term>
        ///         </item>
        ///         <item>
        ///             <term>cpsRevivedException</term>
        ///             <term>0x00000800</term>
        ///         </item>
        ///         <item>
        ///             <term>cpsProcessedMeetingForwardNotification</term>
        ///             <term>0x00001000</term>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOCAL 2.2.5.5 PidLidServerProcessingActions Property
        /// </remarks>
        public int? ServerProcessingActions
        {
            get
            {
                return this.GetNullableInteger32(
                    PropertySetIdentifier.CalendarAssistant,
                    Constants.PidLidServerProcessingActions);
            }

            set
            {
                this.SetInteger32(
                    PropertySetIdentifier.CalendarAssistant,
                    Constants.PidLidServerProcessingActions,
                    value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that specifies information
        ///     about the time zone of a recurring meeting.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.5.6 PidLidTimeZone Property
        /// </remarks>
        public int? TimeZone
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Meeting, Constants.PidLidTimeZone);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Meeting, Constants.PidLidTimeZone, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether a
        ///     client has processed a meeting-related object.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.5.7 PidTagProcessed Property
        /// </remarks>
        public bool? Processed
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagProcessed);
            }

            set
            {
                this.SetBoolean(Constants.PidTagProcessed, value);
            }
        }

        #endregion
    }
}
