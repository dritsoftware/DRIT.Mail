namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides mapi meeting request functionality.
    /// </summary>
    public class MapiMeetingRequest : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMeetingRequest"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiMeetingRequest(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        ///     Gets or sets the specific type of the Message object.
        /// </summary>
        /// <remarks>
        ///     The value of the PidTagMessageClass property ([MS-OXCMSG] section 2.2.1.3) MUST be 
        ///     "IPM.Schedule.Meeting.Request" or MUST be prefixed with "IPM.Schedule.Meeting.Request.".
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.6.1 PidTagMessageClass Property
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
        ///     Gets or sets a bit field that indicates how the Meeting object has changed.
        /// </summary>
        /// <remarks>
        ///     This property is not required. The individual flags that can be set are as follows.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.6.2 PidLidChangeHighlight Property
        ///     </para>
        /// </remarks>
        public int? ChangeHighlight
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidChangeHighlight);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidChangeHighlight, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value when True indicates 
        ///     that the Meeting Request object represents an exception to a recurring series, and it was forwarded 
        ///     (even when forwarded by the organizer) rather than being an invitation sent by the organizer. A 
        ///     value of FALSE for this property indicates that the Meeting Request object is not a forwarded 
        ///     instance.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.6.3 PidLidForwardInstance Property
        /// </remarks>
        public bool? ForwardInstance
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidForwardInstance);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidForwardInstance, value);
            }
        }

        /// <summary>
        ///     Gets or sets the value of the 
        ///     BusyStatus property on the Meeting object in the organizer's calendar at 
        ///     the time the Meeting Request object or Meeting Update object was sent. The allowable values of this 
        ///     property are the same as those for the PidLidBusyStatus property.
        /// </summary>
        /// <remarks>
        ///     This property is not required. The individual flags that can be set are as follows.
        ///     Reference: MS-OXOCAL 2.2.6.4 PidLidIntendedBusyStatus Property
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
        ///     Gets or sets the value indicates the type of Meeting 
        ///     Request object or Meeting Update object. 
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be set to one of those listed in the following table.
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
        ///     Reference: MS-OXOCAL 2.2.6.5 PidLidMeetingType Property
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

        /// <summary>
        ///     Gets or sets a value that indicates the value 
        ///     of the MessageClass property of the Meeting object that is 
        ///     to be generated from the Meeting Request object. 
        /// </summary>
        /// <remarks>
        ///     The value of the AppointmentMessageClass property MUST either be "IPM.Appointment" or be prefixed 
        ///     with "IPM.Appointment.".
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.6.6 PidLidAppointmentMessageClass Property
        ///     </para>
        /// </remarks>
        public string AppointmentMessageClass
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Meeting, Constants.PidLidAppointmentMessageClass);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Meeting, Constants.PidLidAppointmentMessageClass, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates the original value of the Location property before a meeting update.
        /// </summary>
        /// <remarks>
        ///     The value of the AppointmentMessageClass property MUST either be "IPM.Appointment" or be prefixed 
        ///     with "IPM.Appointment.".
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.6.7 PidLidOldLocation Property
        ///     </para>
        /// </remarks>
        public string OldLocation
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Meeting, Constants.PidLidOldLocation);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Meeting, Constants.PidLidOldLocation, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the original value of the AppointmentStartWhole property before a meeting update.
        /// </summary>
        /// <remarks>
        ///     This property is not required.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.6.8 PidLidOldWhenStartWhole Property
        ///     </para>
        /// </remarks>
        public DateTime? OldWhenStartWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Meeting, Constants.PidLidOldWhenStartWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Meeting, Constants.PidLidOldWhenStartWhole, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the original value of the AppointmentEndWhole property before a meeting update.
        /// </summary>
        /// <remarks>
        ///     This property is not required.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.6.9 PidLidOldWhenEndWhole Property
        ///     </para>
        /// </remarks>
        public DateTime? OldWhenEndWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Meeting,Constants.PidLidOldWhenEndWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Meeting, Constants.PidLidOldWhenEndWhole,value);
            }
        }

        /// <summary>
        ///     Gets or sets a value, that when the Meeting Request object represents a recurring series or an exception, 
        ///     is the value of the CalendarType
        ///     field from the AppointmentRecur property. Otherwise, this property is 
        ///     not set and is assumed to be zero. 
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.6.11 PidLidCalendarType Property
        /// </remarks>
        public int? CalendarType
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Meeting, Constants.PidLidCalendarType);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Meeting, Constants.PidLidCalendarType, value);
            }
        }
    }
}
