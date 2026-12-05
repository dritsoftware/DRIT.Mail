namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// The mapi appointment.
    /// </summary>
    public class MapiAppointment : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiAppointment"/> class.
        /// </summary>
        public MapiAppointment()
            : this(new StubMapiPropertyReaderWriter())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiAppointment"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiAppointment(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : this(mapiPropertyReaderWriter, mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiAppointment"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiAppointment(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        #region Common Properties

        /// <summary>
        ///     Gets or sets the sequence number of a Meeting object.
        /// </summary>
        /// <remarks>
        ///     A Meeting object begins with the sequence number (2) set to 0
        ///     (zero) and is incremented each time the organizer sends out a Meeting Update object. The
        ///     sequence number (2) is copied onto the Meeting Response object so that the client or server
        ///     knows which version of the meeting is being responded to.
        /// </remarks>
        public int? AppointmentSequence
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentSequence);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentSequence, value);
            }
        }

        /// <summary>
        ///     Gets or sets the availability of a user for the event described by the object.
        /// </summary>
        /// <remarks>
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.3 PidLidAppointmentAuxiliaryFlags Property
        ///     <list>
        ///         <listheader>
        ///             <term>Status</term><term>Value</term><term>Meaning</term>
        ///         </listheader>
        ///         <item>
        ///             <term>olFree</term><term>0x00000000</term><term>The user is available.</term>
        ///         </item>
        ///         <item>
        ///             <term>olTentative</term><term>0x00000001</term><term>The user has a tentative event scheduled.</term>
        ///         </item>
        ///         <item>
        ///             <term>olBusy</term><term>0x00000002</term><term>The user is busy.</term>
        ///         </item>
        ///         <item>
        ///             <term>olOutOfOffice</term><term>0x00000003</term><term>The user is Out of Office (OOF).</term>
        ///         </item>
        ///         <item>
        ///             <term>olWorkingElsewhere</term><term>0x00000004</term>
        ///             <term>The user is working from a location other than the office.</term>
        ///         </item>
        ///     </list>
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
        ///     Gets or sets a bit field that describes the auxiliary state of the object.
        /// </summary>
        public int? AppointmentAuxiliaryFlags
        {
            get
            {
                return this.GetNullableInteger32(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentAuxiliaryFlags);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentAuxiliaryFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the location of the event.
        /// </summary>
        /// <remarks>
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.4 PidLidLocation Property
        /// </remarks>
        public string Location
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidLocation);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidLocation, value);
            }
        }

        /// <summary>
        ///     Gets or sets the start date and time of the event in Coordinated Universal Time (UTC).
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be less than or equal to the value of the AppointmentEndWhole property.
        ///     For a recurring series, the value of this property is the start date and time of the first
        ///     instance according to the recurrence pattern. Note that for some appointments, the value of this
        ///     time property is not interpreted strictly as a UTC time.
        ///     <para>
        ///         Reference: MS-OXOCAL   2.2.1.5 PidLidAppointmentStartWhole Property
        ///     </para>
        /// </remarks>
        public DateTime? AppointmentStartWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentStartWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentStartWhole, value);
            }
        }

        /// <summary>
        ///     Gets or sets the end date and time for the event in UTC.
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be greater than or equal to the
        ///     value of the PidLidAppointmentStartWhole property (section 2.2.1.5). For a recurring series, the
        ///     value of this property is the end date and time of the first instance according to the recurrence
        ///     pattern. Note that for some appointments, the value of this time property is not interpreted strictly
        ///     as a UTC time.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.6 PidLidAppointmentEndWhole Property
        /// </remarks>
        public DateTime? AppointmentEndWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentEndWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentEndWhole, value);
            }
        }

        /// <summary>
        ///     Gets or sets the length of the event, in minutes.
        /// </summary>
        /// <remarks>
        ///     If set, the value MUST be the number of
        ///     minutes between the value of the AppointmentStartWhole property and
        ///     the value of the AppointmentEndWhole property.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.7 PidLidAppointmentDuration Property
        /// </remarks>
        public int? AppointmentDuration
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentDuration);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentDuration, value);
            }
        }

        /// <summary>
        ///     Gets or sets the color to be used when displaying a Calendar object.
        /// </summary>
        /// <remarks>
        ///     If the NameKeywords property contains the name of a
        ///     category that is described in the category list, as specified in [MS-OXOCFG] section 2.2.5.2.2, the
        ///     client displays the Calendar object in the color that is specified for the category. Otherwise, the
        ///     client displays the Calendar object in the default color.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.8 PidNameKeywords Property
        /// </remarks>
        public override string[] Keywords
        {
            get
            {
                return this.GetMultipleString(Constants.PidNameKeywords);
            }

            set
            {
                this.SetMultipleString(Constants.PidNameKeywords, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the event is an all-day event, as specified by the user.
        /// </summary>
        /// <remarks>
        ///     A value of TRUE indicates that the event is an all-day event, in which case the values of the
        ///     PidLidAppointmentStartWhole property
        ///     (section 2.2.1.5) and the PidLidAppointmentEndWhole property (section 2.2.1.6) MUST both be midnight
        ///     so that the duration is a multiple of 24 hours and is at least 24 hours. A value of FALSE or the
        ///     absence of this property indicates that the event is not an all-day event. Note that the client or
        ///     server cannot infer the value as TRUE when a user happens to create an event that is 24 hours long,
        ///     even if the event starts and ends at midnight.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.9 PidLidAppointmentSubType Property
        /// </remarks>
        public bool? AppointmentSubType
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentSubType);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentSubType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a bit field that describes the state of the object.
        /// </summary>
        /// <remarks>
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.10 PidLidAppointmentStateFlags Property
        /// </remarks>
        public int? AppointmentStateFlags
        {
            get
            {
                return this.GetNullableInteger32(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentStateFlags);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentStateFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the response status of an attendee.
        /// </summary>
        /// <remarks>
        ///     This property MUST be set to one of the values listed in the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Response status</term>
        ///             <term>Value</term>
        ///             <term>Meaning</term>
        ///         </listheader>
        ///         <item>
        ///             <term>respNone</term>
        ///             <term>0x00000000</term>
        ///             <term>No response is required for this object. This is the case for Appointment objects and Meeting Response objects.</term>
        ///         </item>
        ///         <item>
        ///             <term>respOrganized</term>
        ///             <term>0x00000001</term>
        ///             <term>This Meeting object belongs to the organizer.</term>
        ///         </item>
        ///         <item>
        ///             <term>respTentative</term>
        ///             <term>0x00000002</term>
        ///             <term>This value on the attendee's Meeting object indicates that the attendee has tentatively accepted the Meeting Request object.</term>
        ///         </item>
        ///         <item>
        ///             <term>respAccepted</term>
        ///             <term>0x00000003</term>
        ///             <term>This value on the attendee's Meeting object indicates that the attendee has accepted the Meeting Request object.</term>
        ///         </item>
        ///         <item>
        ///             <term>respDeclined</term>
        ///             <term>0x00000004</term>
        ///             <term>This value on the attendee's Meeting object indicates that the attendee has declined the Meeting Request object.</term>
        ///         </item>
        ///         <item>
        ///             <term>respNotResponded</term>
        ///             <term>0x00000005</term>
        ///             <term>This value on the attendee's Meeting object indicates that the
        ///                 attendee has not yet responded. This value is on the Meeting
        ///                 Request object, Meeting Update object, and Meeting Cancellation
        ///                 object.
        ///             </term>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOCAL   2.2.1.11 PidLidResponseStatus Property
        /// </remarks>
        public int? ResponseStatus
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidResponseStatus);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidResponseStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the object represents a recurring series.
        /// </summary>
        /// <remarks>
        ///     A value of TRUE indicates that the object represents a recurring
        ///     series. A value of FALSE or the absence of this property indicates that the object represents either a
        ///     single instance or an exception (including an orphan instance). Note the difference between this
        ///     property and the PidLidIsRecurring property (section 2.2.1.13).
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.12 PidLidRecurring Property
        /// </remarks>
        public bool? Recurring
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidRecurring);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidRecurring, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the object is associated with a recurring series.
        /// </summary>
        /// <remarks>
        ///     A value of TRUE indicates that the object represents either a
        ///     recurring series or an exception (including an orphan instance). A value of FALSE or the absence of
        ///     this property indicates that the object represents a single instance. Note the difference between
        ///     this property and the PidLidRecurring property (section 2.2.1.12).
        ///     <para>
        ///         Reference: MS-OXOCAL   2.2.1.13 PidLidIsRecurring Property
        ///     </para>
        /// </remarks>
        public bool? IsRecurring
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Meeting, Constants.PidLidIsRecurring);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Meeting, Constants.PidLidIsRecurring, value);
            }
        }

        /// <summary>
        ///     For single-instance Calendar objects, the PidLidClipStart property ([MS-OXPROPS] section 2.60)
        ///     specifies the start date and time of the event in UTC. For a recurring series, this property specifies
        ///     midnight in the user's machine time zone, on the date of the first instance, then is persisted in UTC.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL   2.2.1.14 PidLidClipStart Property
        /// </remarks>
        public DateTime? ClipStart
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidClipStart);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidClipStart, value);
            }
        }

        /// <summary>
        ///     For single-instance Calendar objects, the PidLidClipEnd property ([MS-OXPROPS] section 2.59)
        ///     specifies the end date and time of the event in UTC. For a recurring series, this property specifies
        ///     midnight in the user's machine time zone, on the date of the last instance of the recurring series,
        ///     then is persisted in UTC, unless the recurring series has no end, in which case the value MUST be
        ///     "31 August 4500, 11:59 P.M".
        /// </summary>
        /// <remarks>
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.15 PidLidClipEnd Property
        /// </remarks>
        public DateTime? ClipEnd
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidClipEnd);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidClipEnd, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of all the attendees except for the organizer, including resources and unsendable attendees.
        /// </summary>
        /// <remarks>
        ///     The value for each attendee is the PidTagDisplayName property ([MS-OXCFOLD] section 2.2.2.2.2.5)
        ///     of the attendee's Address Book object. Separate entries are delimited by a semicolon followed by
        ///     a space.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.16 PidLidAllAttendeesString Property
        /// </remarks>
        public string AllAttendeesString
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidAllAttendeesString);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidAllAttendeesString, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of all the sendable attendees who are also required attendees.
        /// </summary>
        /// <remarks>
        ///     The value for each attendee is the PidTagDisplayName property ([MS-OXCFOLD] section 2.2.2.2.2.5)
        ///     of the attendee's Address Book object. Separate entries are delimited by a semicolon followed by
        ///     a space.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.17 PidLidToAttendeesString Property
        /// </remarks>
        public string ToAttendeesString
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidToAttendeesString);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidToAttendeesString, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of all the sendable attendees who are also optional attendees.
        /// </summary>
        /// <remarks>
        ///     The value for each attendee is the PidTagDisplayName property ([MS-OXCFOLD] section 2.2.2.2.2.5)
        ///     of the attendee's Address Book object. Separate entries are delimited by a semicolon followed by
        ///     a space.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.18 PidLidCcAttendeesString Property
        /// </remarks>
        public string CcAttendeesString
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidCcAttendeesString);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidCcAttendeesString, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of all the unsendable attendees who are also required attendees.
        /// </summary>
        /// <remarks>
        ///     The value for each attendee is the PidTagDisplayName property ([MS-OXCFOLD] section 2.2.2.2.2.5)
        ///     of the attendee's Address Book object. Separate entries are delimited by a semicolon followed by
        ///     a space.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.19 PidLidNonSendableTo Property
        /// </remarks>
        public string NonSendableTo
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidNonSendableTo);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidNonSendableTo, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of all the unsendable attendees who are also optional attendees.
        /// </summary>
        /// <remarks>
        ///     The value for each attendee is the PidTagDisplayName property ([MS-OXCFOLD] section 2.2.2.2.2.5)
        ///     of the attendee's Address Book object. Separate entries are delimited by a semicolon followed by
        ///     a space.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.20 PidLidNonSendableCc Property
        /// </remarks>
        public string NonSendableCc
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidNonSendableCc);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidNonSendableCc, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of all the unsendable attendees who are also Resource objects.
        /// </summary>
        /// <remarks>
        ///     The value for each attendee is the PidTagDisplayName property ([MS-OXCFOLD] section 2.2.2.2.2.5)
        ///     of the attendee's Address Book object. Separate entries are delimited by a semicolon followed by
        ///     a space.
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.21 PidLidNonSendableBcc Property
        /// </remarks>
        public string NonSendableBcc
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidNonSendableBcc);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidNonSendableBcc, value);
            }
        }

        /// <summary>
        ///     Gets or sets the value from the response table, as specified in section 2.2.1.11, for each attendee listed in the
        ///     PidLidNonSendableTo property (section 2.2.1.19 ).
        /// </summary>
        /// <remarks>
        ///     This property is required only when the
        ///     PidLidNonSendableTo property is set. The number of values in this property MUST equal the
        ///     number of values in the PidLidNonSendableTo property. Each value in this property corresponds to the attendee in
        ///     the
        ///     PidLidNonSendableTo property at the same index.
        /// </remarks>
        public int[] NonSendToTrackStatus
        {
            get
            {
                return this.GetMultipleInteger32(PropertySetIdentifier.Common, Constants.PidLidNonSendToTrackStatus);
            }
            set
            {
                this.SetMultipleInteger32(PropertySetIdentifier.Common, Constants.PidLidNonSendToTrackStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets the value
        ///     from the response table, as specified in section 2.2.1.11, for each attendee listed in the
        ///     PidLidNonSendableCc property (section 2.2.1.20).
        /// </summary>
        /// <remarks>
        ///     This property is required only when the
        ///     PidLidNonSendableCc property is set. The number of values in this property MUST equal the
        ///     number of values in the PidLidNonSendableCc property. Each PtypInteger32 value ([MS-OXCDATA] section 2.11.1) in
        ///     this property corresponds to the attendee in the
        ///     PidLidNonSendableCc property at the same index.
        /// </remarks>
        public int[] NonSendCcTrackStatus
        {
            get
            {
                return this.GetMultipleInteger32(PropertySetIdentifier.Common, Constants.PidLidNonSendCcTrackStatus);
            }
            set
            {
                this.SetMultipleInteger32(PropertySetIdentifier.Common, Constants.PidLidNonSendCcTrackStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets the value
        ///     the value from the response table, as specified in section 2.2.1.11, for each attendee listed in the
        ///     PidLidNonSendableBcc property (section 2.2.1.21).
        /// </summary>
        /// <remarks>
        ///     This property is required only when the
        ///     PidLidNonSendableBcc property is set. The number of values in this property MUST equal the
        ///     number of values in the PidLidNonSendableBcc property. Each value in this property corresponds to the attendee in
        ///     the
        ///     PidLidNonSendableBcc property at the same index.
        /// </remarks>
        public int[] NonSendBccTrackStatus
        {
            get
            {
                return this.GetMultipleInteger32(PropertySetIdentifier.Common, Constants.PidLidNonSendBccTrackStatus);
            }
            set
            {
                this.SetMultipleInteger32(PropertySetIdentifier.Common, Constants.PidLidNonSendBccTrackStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of unsendable attendees.
        /// </summary>
        /// <remarks>
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.25 PidLidAppointmentUnsendableRecipients Property
        /// </remarks>
        public byte[] AppointmentUnsendableRecipients
        {
            get
            {
                return this.GetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentUnsendableRecipients);
            }
            set
            {
                this.SetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentUnsendableRecipients,
                    value);
            }
        }

        /// <summary>
        ///     Gets or sets or sets whether the attendees are not allowed to propose a new date and/or time for the meeting.
        ///     True indicates that attendees are not allowed to propose a new date and/or time for the meeting. A
        ///     value of False or the absence of this property indicates that the attendees are allowed to propose a
        ///     new date and/or time.
        /// </summary>
        /// <remarks>
        ///     This property is meaningful only on Meeting objects, Meeting Request
        ///     objects, and Meeting Update objects.
        ///     <para>
        ///         Reference:
        ///         MS-OXOCAL   2.2.1.26 PidLidAppointmentNotAllowPropose Property
        ///     </para>
        /// </remarks>
        public bool? AppointmentNotAllowPropose
        {
            get
            {
                return this.GetNullableBoolean(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentNotAllowPropose);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentNotAllowPropose, value);
            }
        }

        /// <summary>
        ///     Gets or sets the unique identifier of the Calendar object.
        /// </summary>
        /// <remarks>
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.27 PidLidGlobalObjectId Property
        /// </remarks>
        public byte[] GlobalObjectId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Meeting, Constants.PidLidGlobalObjectId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Meeting, Constants.PidLidGlobalObjectId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the value of the PidLidGlobalObjectId property (section 2.2.1.27) for an object that
        ///     represents an Exception object to a recurring series, where the Year, Month, and Day fields are all
        ///     zero.
        /// </summary>
        /// <remarks>
        ///     Reference:
        ///     MS-OXOCAL   2.2.1.28 PidLidCleanGlobalObjectId Property
        /// </remarks>
        public byte[] CleanGlobalObjectId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Meeting, Constants.PidLidCleanGlobalObjectId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Meeting, Constants.PidLidCleanGlobalObjectId, value);
            }
        }

        /// <summary>
        ///     Gets or sets a quasi-unique value among all Calendar objects in a user's mailbox.
        /// </summary>
        /// <remarks>
        ///     The value of this property can assist a
        ///     client or server in finding a Calendar object but is not guaranteed to be unique among all
        ///     objects. This property is not required on objects.
        /// </remarks>
        public int? OwnerAppointmentId
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidTagOwnerAppointmentId);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidTagOwnerAppointmentId, value);
            }
        }

        /// <summary>
        ///     The PidTagStartDate property SHOULD be set, and when set, it
        ///     MUST be equal to the value of the PidLidAppointmentStartWhole property (section 2.2.1.5).
        /// </summary>
        public DateTime? StartDate
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagStartDate);
            }
            set
            {
                this.SetTime(Constants.PidTagStartDate, value);
            }
        }

        /// <summary>
        ///     The PidTagEndDate property SHOULD be set, and when set, it
        ///     MUST be equal to the value of the PidLidAppointmentEndWhole property (section 2.2.1.6).
        /// </summary>
        public DateTime? EndDate
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagEndDate);
            }
            set
            {
                this.SetTime(Constants.PidTagEndDate, value);
            }
        }

        /// <summary>
        ///     Gets or sets the start date and time of an event.
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be equal to the value of the AppointmentStartWhole
        ///     property (section 2.2.1.5).
        /// </remarks>
        public override DateTime? CommonStart
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Common, Constants.PidLidCommonStart);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Common, Constants.PidLidCommonStart, value);
            }
        }

        /// <summary>
        ///     Gets or sets the end date and time of an event.
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be equal to the value of the PidLidAppointmentEndWhole property.
        /// </remarks>
        public override DateTime? CommonEnd
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Common, Constants.PidLidCommonEnd);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Common, Constants.PidLidCommonEnd, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date and time at which a Meeting Request object was sent by the organizer. The value is specified
        ///     in UTC.
        /// </summary>
        public DateTime? OwnerCriticalChange
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Meeting, Constants.PidLidOwnerCriticalChange);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Meeting, Constants.PidLidOwnerCriticalChange, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates that the object represents an exception (including an orphan instance).
        ///     A value of FALSE indicates that
        ///     the object represents a recurring series or a single-instance object. The absence of this property
        ///     for any object indicates a value of FALSE except for the Exception Embedded Message object,
        ///     which assumes a value of TRUE.
        /// </summary>
        public bool? IsException
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Meeting, Constants.PidLidIsException);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Meeting, Constants.PidLidIsException, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value when it is
        ///     FALSE, Meeting Response objects are not sent to the organizer. When the value of this property is
        ///     TRUE and the client or server automatically responds (for more details, see sections 2.2.12.2,
        ///     2.2.12.3, and 2.2.12.4), a Meeting Response object is sent to the organizer. Otherwise, when the
        ///     value is TRUE, the client or server can send a Meeting Response object but SHOULD prompt the user
        ///     first to verify that the user wants a response sent.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.36 PidTagResponseRequested Property
        /// </remarks>
        public bool? ResponseRequested
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagResponseRequested);
            }
            set
            {
                this.SetBoolean(Constants.PidTagResponseRequested, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the organizer requests a reply from the attendees.
        /// </summary>
        /// <remarks>
        ///     For Calendar objects, this property MUST have the same value as the PidTagResponseRequested
        ///     property ([MS-OXOMSG] section 2.2.1.46).
        ///     Reference: MS-OXOCAL 2.2.1.37 PidTagReplyRequested Property
        /// </remarks>
        public bool? ReplyRequested
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagReplyRequested);
            }
            set
            {
                this.SetBoolean(Constants.PidTagReplyRequested, value);
            }
        }

        #endregion

        #region Best Body Properties

        /// <summary>
        ///     Gets or sets a value which is set on a recurring series to specify time zone information.
        /// </summary>
        /// <remarks>
        ///     This property specifies how to convert time fields between local time
        ///     and UTC. The fields in this BLOB are encoded in little-endian byte order.
        ///     Reference: MS-OXOCAL 2.2.1.39 PidLidTimeZoneStruct Property
        /// </remarks>
        public byte[] TimeZoneStruct
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Appointment, Constants.PidLidTimeZoneStruct);
            }
            set
            {
                this.SetBinary(PropertySetIdentifier.Appointment, Constants.PidLidTimeZoneStruct, value);
            }
        }

        /// <summary>
        ///     Gets or sets a humanreadable description of the time zone that is represented by the data in the TimeZoneStruct
        ///     property.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.40 PidLidTimeZoneDescription Property
        /// </remarks>
        public string TimeZoneDescription
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidTimeZoneDescription);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidTimeZoneDescription, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time zone information that specifies how to convert the meeting date and time on a recurring
        ///     series to and from UTC.
        /// </summary>
        /// <remarks>
        ///     Contains one TZRule structure, as
        ///     specified in section 2.2.1.41.1, that is marked with the TZRULE_FLAG_EFFECTIVE_TZREG flag,
        ///     which specifies the effective time zone rule.
        ///     Reference: MS-OXOCAL 2.2.1.41 PidLidAppointmentTimeZoneDefinitionRecur Property
        /// </remarks>
        public byte[] AppointmentTimeZoneDefinitionRecur
        {
            get
            {
                return this.GetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentTimeZoneDefinitionRecur);
            }
            set
            {
                this.SetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentTimeZoneDefinitionRecur,
                    value);
            }
        }

        /// <summary>
        ///     Gets or sets the time zone information that indicates the time zone of the AppointmentStartWhole property.
        /// </summary>
        /// <remarks>
        ///     The value of this property is used to
        ///     convert the start date and time from UTC to this time zone for display purposes. The fields in this
        ///     BLOB are encoded as specified in section 2.2.1.41, with one exception: For each TZRule structure
        ///     specified by this property, the R flag in the TZRule flags field is not set (for example, if the TZRule
        ///     structure is the effective rule (4), the value of the field TZRule flags field is
        ///     TZRULE_FLAG_EFFECTIVE_TZREG (0x0002); otherwise, it will be 0x0000).
        ///     Reference: MS-OXOCAL 2.2.1.42 PidLidAppointmentTimeZoneDefinitionStartDisplay Property
        /// </remarks>
        public byte[] AppointmentTimeZoneDefinitionStartDisplay
        {
            get
            {
                return this.GetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentTimeZoneDefinitionStartDisplay);
            }
            set
            {
                this.SetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentTimeZoneDefinitionStartDisplay,
                    value);
            }
        }

        /// <summary>
        ///     Gets or sets the time zone information that indicates the time zone of the AppointmentEndWhole property.
        /// </summary>
        /// <remarks>
        ///     The format, constraints, and computation of this property are the same
        ///     as specified for the AppointmentTimeZoneDefinitionStartDisplay property.
        ///     Reference: MS-OXOCAL 2.2.1.43 PidLidAppointmentTimeZoneDefinitionEndDisplay Property
        /// </remarks>
        public byte[] AppointmentTimeZoneDefinitionEndDisplay
        {
            get
            {
                return this.GetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentTimeZoneDefinitionEndDisplay);
            }
            set
            {
                this.SetBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidAppointmentTimeZoneDefinitionEndDisplay,
                    value);
            }
        }

        /// <summary>
        ///     Gets or sets the dates and times when a recurring series occurs by using one of the recurrence patterns and ranges
        ///     specified in
        ///     this section.
        /// </summary>
        /// <remarks>
        ///     The value of this property also contains information about both modified and deleted
        ///     exceptions and information such as dates, subject, location, and other properties of exceptions. The
        ///     binary data in this property for Recurring Calendar objects is stored as the
        ///     AppointmentRecurrencePattern structure specified in section 2.2.1.44.5. This property MUST
        ///     NOT exist on single-instance Calendar objects.
        ///     Reference: MS-OXOCAL 2.2.1.44 PidLidAppointmentRecur Property
        ///     
        /// </remarks>
        public byte[] AppointmentRecur
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentRecur);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentRecur, value);
            }
        }

        /// <summary>
        ///     Gets or sets the recurrence type of the recurring series by using one of the values listed in the following table.
        /// </summary>
        /// <remarks>
        ///     The use of the PidLidRecurrenceType property is optional.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Recurrence type</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>rectypeNone</term>
        ///             <term>0x00000000</term>
        ///             <term>A single-instance appointment</term>
        ///         </item>
        ///         <item>
        ///             <term>rectypeDaily</term>
        ///             <term>0x00000001</term>
        ///             <term>A daily recurrence pattern</term>
        ///         </item>
        ///         <item>
        ///             <term>rectypeWeekly</term>
        ///             <term>0x00000002</term>
        ///             <term>A weekly recurrence pattern</term>
        ///         </item>
        ///         <item>
        ///             <term>rectypeWeekly</term>
        ///             <term>0x00000003</term>
        ///             <term>A monthly recurrence pattern</term>
        ///         </item>
        ///         <item>
        ///             <term>rectypeWeekly</term>
        ///             <term>0x00000004</term>
        ///             <term>A yearly recurrence pattern</term>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOCAL 2.2.1.45 PidLidRecurrenceType Property
        /// </remarks>
        public int? RecurrenceType
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidRecurrenceType);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidRecurrenceType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a description of the recurrence pattern of the Calendar object.
        /// </summary>
        /// <remarks>
        ///     This property is not required, but if set, it is set to a
        ///     description of the recurrence specified by theAppointmentRecur property.
        ///     Reference: MS-OXOCAL 2.2.1.46 PidLidRecurrencePattern Property
        /// </remarks>
        public string RecurrencePattern
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidRecurrencePattern);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidRecurrencePattern, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of
        ///     PidTagEntryId properties ([MS-OXCPERM] section 2.2.4) of Task objects related to the Calendar
        ///     object that are set by a client.
        ///     Reference: MS-OXOCAL 2.2.1.47 PidLidLinkedTaskItems Property
        /// </summary>
        public byte[][] LinkedTaskItems
        {
            get
            {
                return this.MapiPropertyReader.GetMultipleBinary(
                    PropertySetIdentifier.Appointment,
                    Constants.PidLidLinkedTaskItems);
            }

            set
            {
                this.SetMultipleBinary(PropertySetIdentifier.Appointment, Constants.PidLidLinkedTaskItems, value);
            }
        }

        /// <summary>
        ///     Gets or sets the URL of the Meeting Workspace, as specified in [MS-MEETS], that is associated with a Calendar
        ///     object.
        /// </summary>
        /// <remarks>
        ///     This property is not required.
        ///     Reference: MS-OXOCAL 2.2.1.48 PidLidMeetingWorkspaceUrl Property
        /// </remarks>
        public string MeetingWorkspaceUrl
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidMeetingWorkspaceUrl);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidMeetingWorkspaceUrl, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates that an icon is used with the object.
        /// </summary>
        /// <remarks>
        ///     It SHOULD be set to one of the values in the following table. A value of -1
        ///     means that the property is not set to a specific value and it is up to the client to determine the
        ///     correct icon to display for this item.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Icon</term>
        ///             <term>Value</term>
        ///             <term>Used by</term>
        ///         </listheader>
        ///         <item>
        ///             <term>Single-instance appointment</term>
        ///             <term>0x00000400</term>
        ///             <term>Appointment object</term>
        ///         </item>
        ///         <item>
        ///             <term>Recurring appointment</term>
        ///             <term>0x00000401</term>
        ///             <term>Appointment object</term>
        ///         </item>
        ///         <item>
        ///             <term>Single-instance appointment</term>
        ///             <term>0x00000402</term>
        ///             <term>Meeting object</term>
        ///         </item>
        ///         <item>
        ///             <term>Recurring appointment</term>
        ///             <term>0x00000403</term>
        ///             <term>Meeting object</term>
        ///         </item>
        ///         <item>
        ///             <term>Meeting request/full update</term>
        ///             <term>0x00000404</term>
        ///             <term>Meeting Request object, Meeting Update object</term>
        ///         </item>
        ///         <item>
        ///             <term>Accept meeting request</term>
        ///             <term>0x00000405</term>
        ///             <term>Meeting Response object</term>
        ///         </item>
        ///         <item>
        ///             <term>Decline meeting request</term>
        ///             <term>0x00000406</term>
        ///             <term>Meeting Response object</term>
        ///         </item>
        ///         <item>
        ///             <term>Tentatively accept meeting request</term>
        ///             <term>0x00000407</term>
        ///             <term>Meeting Response object</term>
        ///         </item>
        ///         <item>
        ///             <term>Meeting cancellation</term>
        ///             <term>0x00000408</term>
        ///             <term>Meeting Cancellation object</term>
        ///         </item>
        ///         <item>
        ///             <term>Meeting update/Informational update</term>
        ///             <term>0x00000409</term>
        ///             <term>Meeting Update object</term>
        ///         </item>
        ///         <item>
        ///             <term>Forward notification</term>
        ///             <term>0x0000040B</term>
        ///             <term>Meeting Forward Notification object</term>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOCAL 2.2.1.49 PidTagIconIndex Property
        /// </remarks>
        public int? IconIndex
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagIconIndex);
            }
            set
            {
                this.SetInteger32(Constants.PidTagIconIndex, value);
            }
        }

        /// <summary>
        ///     Gets or sets the color to be used when displaying a Calendar object.
        /// </summary>
        /// <remarks>
        ///     The client SHOULD set this property for backward compatibility
        ///     with older clients. The valid values for this property are listed in the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Color</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>None</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Red</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Blue</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>Green</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>Grey</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000005</term>
        ///             <description>Orange</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000006</term>
        ///             <description>Cyan</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000007</term>
        ///             <description>Olive</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000008</term>
        ///             <description>Purple</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000009</term>
        ///             <description>Teal</description>
        ///         </item>
        ///         <item>
        ///             <term>0x0000000A</term>
        ///             <description>Yellow</description>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOCAL 2.2.1.50 PidLidAppointmentColor Property
        /// </remarks>
        public int? AppointmentColor
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentColor);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentColor, value);
            }
        }

        #endregion

        #region Deprecated Properties

        /// <summary>
        ///     Gets or sets whether to automatically start the conferencing application when a reminder for the meeting fires.
        /// </summary>
        /// <remarks>
        ///     If the associated object is a Calendar object, the client SHOULD set the PidLidAutoStartCheck
        ///     property to FALSE.
        ///     When set to TRUE, this property indicates that the conferencing application can start. A value of
        ///     FALSE indicates that either this property doesn't apply to its associated object or the conferencing
        ///     application is not to start automatically.
        ///     Reference: MS-OXOCAL 2.2.1.51.1 PidLidAutoStartCheck Property
        /// </remarks>
        public bool? AutoStartCheck
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAutoStartCheck);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAutoStartCheck, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value when set to TRUE, that indicates that the associated meeting is one of the following types:
        ///     "Windows Media Services"
        ///     "Windows NetMeeting"
        ///     "Exchange Conferencing"
        /// </summary>
        /// <remarks>
        ///     If this property is set, ConferencingType is also to be set.
        ///     Reference: MS-OXOCAL 2.2.1.51.2 PidLidConferencingCheck Property
        /// </remarks>
        public bool? ConferencingCheck
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidConferencingCheck);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidConferencingCheck, value);
            }
        }

        /// <summary>
        ///     Gets or sets the type of the meeting.
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be set to one of the values listed in the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Type of meeting</term>
        ///             <description>Value</description>
        ///         </listheader>
        ///         <item>
        ///             <term>Windows Netmeeting</term>
        ///             <description>0x00000000</description>
        ///         </item>
        ///         <item>
        ///             <term>Windows Media Services</term>
        ///             <description>0x00000001</description>
        ///         </item>
        ///         <item>
        ///             <term>Exchange Conferencing</term>
        ///             <description>0x00000002</description>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOCAL 2.2.1.51.3 PidLidConferencingType Property
        /// </remarks>
        public int? ConferencingType
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidConferencingType);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidConferencingType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the directory server to be used with NetMeeting.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.51.4 PidLidDirectory Property
        /// </remarks>
        public string Directory
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidDirectory);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidDirectory, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that is deprecated.
        /// </summary>
        /// <remarks>
        ///     The value of this property MAY be set to TRUE.
        ///     Reference: MS-OXOCAL 2.2.1.51.5 PidLidAllowExternalCheck Property
        /// </remarks>
        public bool? AllowExternalCheck
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAllowExternalCheck);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAllowExternalCheck, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail address of the organizer.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.51.6 PidLidOrganizerAlias Property
        /// </remarks>
        public string OrganizerAlias
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidOrganizerAlias);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidOrganizerAlias, value);
            }
        }

        /// <summary>
        ///     Gets or sets the document to be launched when the user joins the meeting.
        /// </summary>
        /// <remarks>
        ///     This property is valid only when the ConferencingType property has the value 0.
        ///     Reference: MS-OXOCAL 2.2.1.51.7 PidLidCollaborateDoc Property
        /// </remarks>
        public string CollaborateDoc
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidCollaborateDoc);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidCollaborateDoc, value);
            }
        }

        /// <summary>
        ///     Gets or sets the document to be launched when the user joins the meeting.
        /// </summary>
        /// <remarks>
        ///     This property is valid only when the ConferencingType property has the value 0.
        ///     Reference: MS-OXOCAL 2.2.1.51.8 PidLidNetShowUrl Property
        /// </remarks>
        public string NetShowUrl
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidNetShowUrl);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidNetShowUrl, value);
            }
        }

        /// <summary>
        ///     Gets or sets the password for a meeting on which the ConferencingType property has the value 2.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.51.9 PidLidOnlinePassword Property
        /// </remarks>
        public string OnlinePassword
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Appointment, Constants.PidLidOnlinePassword);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Appointment, Constants.PidLidOnlinePassword, value);
            }
        }

        #endregion

        #region Calendar Object

        /// <summary>
        ///     Gets or sets the specific type of the Message object.
        /// </summary>
        /// <remarks>
        ///     The value of the PidTagMessageClass property ([MS-OXCMSG] section 2.2.1.3) MUST be
        ///     "IPM.Appointment" or be prefixed with "IPM.Appointment.".
        ///     Reference: MS-OXOCAL 2.2.2.1 PidTagMessageClass Property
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
        ///     Gets or sets a value that controls how a
        ///     Message object is handled by the client in relation to certain user interface actions by the user, such as deleting
        ///     a message.
        ///     This property is set to a bitwise OR of zero or more of the following flags.
        /// </summary>
        /// <remarks>
        ///     The possible flag values of the SideEffects property are specified in [MS-OXCMSG] section 2.2.1.16.
        ///     All Calendar objects should include the following flags:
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
        ///             <description>seCoerceToInbox</description>
        ///         </item>
        ///         <item>
        ///             <description>seOpenForCtxMenu</description>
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
        ///     Gets or sets a value which if TRUE it
        ///     indicates that it is a Recurring Calendar object with one or more exceptions and that at least one of
        ///     the Exception Embedded Message objects has at least one RecipientRow structure, as specified in
        ///     [MS-OXCDATA] section 2.8.3. A value of FALSE or the absence of this property indicates that either
        ///     the Calendar object has no exceptions or none of the Exception Embedded Message objects has
        ///     RecipientRow structures.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.3 PidLidFExceptionalAttendees Property
        /// </remarks>
        public bool? FExceptionalAttendees
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFExceptionalAttendees);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFExceptionalAttendees, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates what actions a user has taken on a Meeting object.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.2.4 PidLidClientIntent Property
        /// </remarks>
        public int? ClientIntent
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.CalendarAssistant, Constants.PidLidClientIntent);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.CalendarAssistant, Constants.PidLidClientIntent, value);
            }
        }

        #endregion

        #region Not-Defined in MS-OX specifications

        /// <summary>
        ///     Gets or sets if a meeting request should be sent as an iCal message.
        /// </summary>
        /// <remarks>
        ///     Reference: Outlook 2013 API Reference http://msdn.microsoft.com/en-us/library/office/cc839802(v=office.15).aspx
        /// </remarks>
        public bool? SendMeetingAsIcal
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidSendMeetingAsIcal);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidSendMeetingAsIcal, value);
            }
        }

        #endregion

        #region Deprecated Not Defined Anywhere

        /// <summary>
        /// Gets or sets the auto start when value.
        /// </summary>
        public int? AutoStartWhen
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAutoStartWhen);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAutoStartWhen, value);
            }
        }

        #endregion
    }
}
