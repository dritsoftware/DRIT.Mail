using DRIT.Mail.Mapi.Property;

namespace DRIT.Mail.Mapi.API
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API.Calendar;
    using DRIT.Mail.Mapi.Structures.OXOCAL;

    /// <summary>
    ///     Represents a calendar appointment (IPM.Appointment) item, extending <see cref="Message"/> with
    ///     appointment-specific properties defined in [MS-OXOCAL].
    /// </summary>
    public class Appointment : Message
    {
        private MapiAppointment mapiAppointment;

        private TimeZoneInfo _timeZoneInfo;

        /// <summary>
        ///     Initialises a new instance of <see cref="Appointment"/> backed by the given MAPI appointment node.
        /// </summary>
        /// <param name="mapiAppointment">The underlying MAPI appointment property accessor.</param>
        public Appointment(MapiAppointment mapiAppointment):base(mapiAppointment)
        {
            this.mapiAppointment = mapiAppointment;
            this._startTimeZoneDefinition = new TimezoneDefinitionStructure();
            this._endTimeZoneDefinition = new TimezoneDefinitionStructure();
            this.Initialize();
        }

        internal Appointment(MapiAppointment mapiAppointment, TimeZoneInfo timeZoneInfo)
            : this(mapiAppointment)
        {
            this._timeZoneInfo = timeZoneInfo;
            this.StartTimeZoneDefinition.From(timeZoneInfo);
            this.EndTimeZoneDefinition.From(timeZoneInfo);
            this.mapiAppointment.TimeZoneDescription = timeZoneInfo.DisplayName;
        }

        /// <summary>
        ///     Creates a new <see cref="Appointment"/> with default property values applied.
        /// </summary>
        /// <param name="mapiAppointment">The underlying MAPI appointment node.</param>
        /// <param name="timeZoneInfo">The time zone to use for start and end times.</param>
        /// <returns>A new <see cref="Appointment"/> instance with default values set.</returns>
        public static Appointment CreateNew(MapiAppointment mapiAppointment, TimeZoneInfo timeZoneInfo)
        {
            var appointment = new Appointment(mapiAppointment);
            appointment.SetDefaultValues();
            return appointment;
        }

        private void Initialize()
        {
            if (this.mapiAppointment.AppointmentTimeZoneDefinitionStartDisplay != null)
            {
                this._startTimeZoneDefinition.Read(this.mapiAppointment.AppointmentTimeZoneDefinitionStartDisplay);
            }

            if (this.mapiAppointment.AppointmentTimeZoneDefinitionEndDisplay != null)
            {
                this._endTimeZoneDefinition.Read(this.mapiAppointment.AppointmentTimeZoneDefinitionEndDisplay);
            }

            
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        protected override void SetDefaultValues()
        {
            base.SetDefaultValues();
            this.MessageClass = "IPM.Appointment";
            this.mapiAppointment.SetBoolean(Constants.PidTagReplyRequested, true);
            this.mapiAppointment.IconIndex = 1024;
            //TODO PidTagPstBodyPrefix
            this.BusyStatus = Calendar.BusyStatus.Busy;
            this.mapiAppointment.Recurring = false;
            this.mapiAppointment.RecurrenceType = 0;
            this.mapiAppointment.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidSideEffects, 369);
            this.mapiAppointment.AppointmentColor = 0;
            this.mapiAppointment.AppointmentStateFlags = 0;
            this.mapiAppointment.AppointmentSubType = false;
            //this.mapiAppointment.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta, 15);
            //TODO Set PidLidReminderTime,PidLidReminderSignalTime
            this.mapiAppointment.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidFInvited, false);
            this.mapiAppointment.AppointmentAuxiliaryFlags = 0;
            this.ResponseStatus = Calendar.ResponseStatus.None;
            this.mapiAppointment.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidIntendedBusyStatus, -1);
            this.mapiAppointment.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentCounterProposal, false);
            this.mapiAppointment.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposalNumber, 0);
            this.mapiAppointment.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentNotAllowPropose, false);
            this.mapiAppointment.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposedDuration, 0);
            this.mapiAppointment.SetNull(PropertySetIdentifier.Appointment, Constants.PidLidRecurrencePattern,PropertyType.PtypString);
            this.mapiAppointment.ConferencingType = 0;
            this.mapiAppointment.SetNull(PropertySetIdentifier.Appointment, Constants.PidLidOrganizerAlias, PropertyType.PtypString);
            this.mapiAppointment.SetNull(PropertySetIdentifier.Appointment, Constants.PidLidDirectory, PropertyType.PtypString);
            this.mapiAppointment.AutoStartCheck = false;
            this.mapiAppointment.AutoStartWhen = 0;
            this.mapiAppointment.SetNull(PropertySetIdentifier.Appointment, Constants.PidLidCollaborateDoc, PropertyType.PtypString);
            this.mapiAppointment.SetNull(PropertySetIdentifier.Appointment, Constants.PidLidNetShowUrl, PropertyType.PtypString);
            this.mapiAppointment.SetNull(PropertySetIdentifier.Appointment, Constants.PidLidOnlinePassword, PropertyType.PtypString);
            this.mapiAppointment.SendMeetingAsIcal = false;
            this.Sequence = 0;
            this.mapiAppointment.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAutoFillLocation, false);
        }


        /// <summary>
        ///     Gets or sets whether this appointment occupies the entire day.
        /// </summary>
        /// <remarks>
        ///     Setting this to <see langword="true"/> normalises <see cref="StartUTC"/> and <see cref="EndUTC"/> to midnight.
        ///     Reference: MS-OXOCAL 2.2.1.9 PidLidAppointmentSubType Property
        /// </remarks>
        /// <exception cref="InvalidOperationException">Thrown when neither <see cref="StartUTC"/> nor <see cref="EndUTC"/> is set.</exception>
        public bool? AllDayEvent
        {
            get
            {
                return this.mapiAppointment.AppointmentSubType.Value;
            }

            set
            {
                this.mapiAppointment.AppointmentSubType = value;

                if (!this.StartUTC.HasValue && !this.EndUTC.HasValue)
                {
                    throw new InvalidOperationException("Either StartUTC or EndUTC has to be set for an all day event.");
                }
                if (!this.StartUTC.HasValue)
                {
                    this.StartUTC = new DateTime(this.EndUTC.Value.Year, this.EndUTC.Value.Month, this.EndUTC.Value.Day,0,0,0,0);
                }

                if (!this.EndUTC.HasValue)
                {
                    this.EndUTC = new DateTime(this.StartUTC.Value.Year, this.StartUTC.Value.Month, this.StartUTC.Value.Day +1 , 0, 0, 0, 0);
                }

                if (this.StartUTC.Value.Hour != 0 || this.StartUTC.Value.Minute != 0|| this.StartUTC.Value.Second != 0 || this.StartUTC.Value.Millisecond != 0)
                {
                    this.StartUTC = new DateTime(this.StartUTC.Value.Year, this.StartUTC.Value.Month, this.StartUTC.Value.Day, 0, 0, 0, 0);
                }

                if (this.EndUTC.Value.Hour != 0 || this.EndUTC.Value.Minute != 0 || this.EndUTC.Value.Second != 0 || this.EndUTC.Value.Millisecond != 0)
                {
                    this.EndUTC = new DateTime(this.EndUTC.Value.Year, this.EndUTC.Value.Month, this.EndUTC.Value.Day +1, 0, 0, 0, 0);
                }
            }
        }

        private AppointmentAuxiliaryFlags _auxiliaryFlags;

        /// <summary>
        ///     Gets the auxiliary flags for this appointment.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.21 PidLidAppointmentAuxiliaryFlags Property
        /// </remarks>
        public AppointmentAuxiliaryFlags AuxiliaryFlags
        {
            get
            {
                if (this._auxiliaryFlags == null)
                {
                    this._auxiliaryFlags = new AppointmentAuxiliaryFlags(this.mapiAppointment);
                }

                return this._auxiliaryFlags;
            }
        }

        /// <summary>
        /// The BusyStatus method.
        /// </summary>
        public BusyStatus? BusyStatus
        {
            get
            {
                if (!this.mapiAppointment.BusyStatus.HasValue)
                {
                    return null;
                }
                return (BusyStatus)this.mapiAppointment.BusyStatus.Value;
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAppointment.BusyStatus = null;
                    return;
                }

                this.mapiAppointment.BusyStatus = (int)value.Value;
            }
        }

        private List<string> _categories;

        /// <summary>
        ///     Gets the list of keyword categories assigned to this appointment.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL PidLidKeywords (PidNameKeywords) Property
        /// </remarks>
        public List<string> Categories
        {
            get
            {
                var value = this.mapiAppointment.Keywords;
                if (this._categories == null)
                {
                    this._categories = new List<string>();

                    if (value != null)
                    {
                        this._categories.AddRange(value);
                    }
                    
                }

                return this._categories;
            }
        }

        private ClientIntent _clientIntent;

        /// <summary>
        ///     Gets the client intent flags describing the actions the user has taken on the meeting.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.14 PidLidClientIntent Property
        /// </remarks>
        internal ClientIntent ClientIntent
        {
            get
            {
                if (this._clientIntent == null)
                {
                    this._clientIntent = new ClientIntent(this.mapiAppointment);
                }

                return this._clientIntent;
            }
        }

        /// <summary>
        ///     Gets or sets the end date of the last instance of a recurring series, or the end date of a single appointment.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.25 PidLidClipEnd Property
        /// </remarks>
        public DateTime? ClipEnd
        {
            get
            {
                return this.mapiAppointment.ClipEnd;
            }

            set
            {
                this.mapiAppointment.ClipEnd = value;
            }
        }

        /// <summary>
        ///     Gets or sets the start date of the first instance of a recurring series, or the start date of a single appointment.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.26 PidLidClipStart Property
        /// </remarks>
        public DateTime? ClipStart
        {
            get
            {
                return this.mapiAppointment.ClipStart;
            }

            set
            {
                this.mapiAppointment.ClipStart = value;
            }
        }

        /// <summary>
        /// The Duration method.
        /// </summary>
        public TimeSpan? Duration
        {
            get
            {
                if (!this.mapiAppointment.AppointmentDuration.HasValue)
                {
                    return null;
                }

                return new TimeSpan(0, this.mapiAppointment.AppointmentDuration.Value, 0);
                
            }

            private set
            {
                if (!value.HasValue)
                {
                    this.mapiAppointment.AppointmentDuration = null;
                    return;
                }

                this.mapiAppointment.AppointmentDuration = Convert.ToInt32(value.Value.TotalMinutes);
            }
        }

        private void UpdateDuration()
        {
            if (!this.StartUTC.HasValue || !this.EndUTC.HasValue)
            {
                this.Duration = null;
                return;
            }

            this.Duration = this.EndUTC.Value - this.StartUTC.Value;
        }

        /// <summary>
        ///     Gets or sets the end date and time of the appointment in the time zone specified by <see cref="EndTimeZoneDefinition"/>.
        /// </summary>
        public DateTime? End
        {
            get
            {
                if (!this.EndUTC.HasValue)
                {
                    return null;
                }

                var timeZone = this.EndTimeZoneDefinition;
                double minutesToAdd = timeZone.Rules[0].lBias * -1;
                return this.EndUTC.Value.AddMinutes(minutesToAdd);
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAppointment.AppointmentEndWhole = null;
                    return;
                }

                var timeZone = this.EndTimeZoneDefinition;
                double minutesToAdd = timeZone.Rules[0].lBias;

                this.EndUTC = value.Value.AddMinutes(minutesToAdd);
                this.ClipEnd = value;
            }
        }

        /// <summary>
        ///     Gets or sets the end date and time of the appointment in UTC.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.29 PidLidAppointmentEndWhole Property
        /// </remarks>
        public DateTime? EndUTC
        {
            get
            {

                return this.mapiAppointment.AppointmentEndWhole;
            }

            set
            {
                this.mapiAppointment.AppointmentEndWhole = value;
                this.mapiAppointment.CommonEnd = value;
                this.UpdateDuration();
                //TODO Should check AllDayEvent.
            }
        }

        private GlobalObjectId _globalObjectID;

        /// <summary>
        ///     Gets the globally unique identifier for this appointment object.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.19 PidLidGlobalObjectId Property
        /// </remarks>
        internal GlobalObjectId GlobalObjectId
        {
            get
            {
                if (this._globalObjectID == null)
                {
                    this._globalObjectID = new GlobalObjectId();
                    var value = this.mapiAppointment.GlobalObjectId;
                    if (value != null)
                    {
                        this._globalObjectID.Read(value);
                    }
                }

                return this._globalObjectID;
            }
        }

        /// <summary>
        ///     Gets or sets whether this appointment is part of a recurring series.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.44 PidLidIsRecurring Property
        /// </remarks>
        public bool? IsRecurring
        {
            get
            {
                return this.mapiAppointment.IsRecurring;
            }

            set
            {
                this.mapiAppointment.IsRecurring = value;
            }
        }

        /// <summary>
        ///     Gets or sets the location of the appointment.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.4 PidLidLocation Property
        /// </remarks>
        public string Location
        {
            get
            {
                return this.mapiAppointment.Location;
            }

            set
            {
                this.mapiAppointment.Location = value;
            }
        }

        /// <summary>
        ///     Gets or sets the response status of an attendee.
        /// </summary>
        public ResponseStatus? ResponseStatus
        {
            get
            {
                if (!this.mapiAppointment.ResponseStatus.HasValue)
                {
                    return null;
                }
                return (ResponseStatus)this.mapiAppointment.ResponseStatus.Value;
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAppointment.ResponseStatus = null;
                    return;
                }

                this.mapiAppointment.ResponseStatus = (int)value.Value;
            }
        }

        /// <summary>
        ///     Gets or sets the sequence number.
        /// </summary>
        public int? Sequence
        {
            get
            {
                return this.mapiAppointment.AppointmentSequence;
            }

            set
            {
                this.mapiAppointment.AppointmentSequence = value;
            }
        }

        /// <summary>
        ///     Gets or sets the start date and time of the event.
        /// </summary>
        /// <summary>
        ///     Gets or sets the start date and time of the appointment in the time zone specified by <see cref="StartTimeZoneDefinition"/>.
        /// </summary>
        public DateTime? Start
        {
            get
            {
                if (!this.StartUTC.HasValue)
                {
                    return null;
                }
                var timeZone = this.StartTimeZoneDefinition;
                double minutesToAdd = timeZone.Rules[0].lBias * -1;
                return this.StartUTC.Value.AddMinutes(minutesToAdd);
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAppointment.AppointmentStartWhole = null;
                    return;
                }
                var timeZone = this.StartTimeZoneDefinition;
                double minutesToAdd = timeZone.Rules[0].lBias;

                this.StartUTC = value.Value.AddMinutes(minutesToAdd);
                this.ClipStart = value;
            }
        }

        /// <summary>
        ///     Gets or sets the start date and time of the appointment in UTC.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.27 PidLidAppointmentStartWhole Property
        /// </remarks>
        public DateTime? StartUTC
        {
            get
            {
                
                return this.mapiAppointment.AppointmentStartWhole;
            }

            set
            {
                this.mapiAppointment.AppointmentStartWhole = value;
                this.mapiAppointment.CommonStart = value;
                this.UpdateDuration();
            }
        }

        private AppointmentStateFlags _stateFlags;

        /// <summary>
        ///     Gets a collection of flags describing the state of the appointment.
        /// </summary>
        public AppointmentStateFlags StateFlags
        {
            get
            {
                if (this._stateFlags == null)
                {
                    this._stateFlags = new AppointmentStateFlags(this.mapiAppointment);
                }

                return this._stateFlags;
            }
        }

        


        private AppointmentUnsendableRecipients _unsendableRecipients;

        /// <summary>
        ///     Gets the list of recipients who could not be sent the meeting request, encoded as a recipient table.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.4.9 PidLidAppointmentUnsendableRecipients Property
        /// </remarks>
        public AppointmentUnsendableRecipients UnsendableRecipients
        {
            get
            {
                if (this._unsendableRecipients == null)
                {
                    this._unsendableRecipients = new AppointmentUnsendableRecipients(this.mapiAppointment);
                }

                return this._unsendableRecipients;
            }
        }

        private AppointmentRecurrencePatternAdapter _recurrence;

        /// <summary>
        ///     Gets the recurrence pattern for this appointment.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.1.65 PidLidAppointmentRecur Property
        /// </remarks>
        internal AppointmentRecurrencePatternAdapter Recurrence
        {
            get
            {
                if (this._recurrence == null)
                {
                    var value = this.mapiAppointment.AppointmentRecur;
                    if (value != null)
                    {
                        this._recurrence = new AppointmentRecurrencePatternAdapter(new AppointmentRecurrencePattern(value));
                    }
                    else
                    {
                        this._recurrence = new AppointmentRecurrencePatternAdapter(new AppointmentRecurrencePattern());
                    }
                }

                return this._recurrence;
            }
        }

        private TimezoneDefinitionStructure _startTimeZoneDefinition;

        internal TimezoneDefinitionStructure StartTimeZoneDefinition
        {
            get
            {
                return this._startTimeZoneDefinition;
            }
        }

        private TimezoneDefinitionStructure _endTimeZoneDefinition;

        internal TimezoneDefinitionStructure EndTimeZoneDefinition
        {
            get
            {
                return this._endTimeZoneDefinition;
            }
        }

        

        internal TimeZoneInfo GetTimeZone()
        {
            if (this._timeZoneInfo != null)
            {
                return this._timeZoneInfo;
            }
            if (this.mapiAppointment.TimeZoneStruct != null)
            {
                var timezoneDefinitionStructure = new TimezoneDefinitionStructure();
                timezoneDefinitionStructure.Read(this.mapiAppointment.TimeZoneStruct);
                return timezoneDefinitionStructure.ToTimeZoneInfo();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Saves the data to the specified destination.
        /// </summary>
        public override void Save()
        {
            this.mapiAppointment.AppointmentTimeZoneDefinitionStartDisplay =
                this._startTimeZoneDefinition.ToByteArray();

            this.mapiAppointment.AppointmentTimeZoneDefinitionEndDisplay =
                this._endTimeZoneDefinition.ToByteArray();

            if (this._recurrence != null)
            {
                this.mapiAppointment.AppointmentRecur = this._recurrence.AppointmentRecurrencePattern.ToByteArray();
            }
            

            //this.mapiAppointment.
            if (this._categories != null)
            {
                this.mapiAppointment.Categories = this._categories.ToArray();
            }
        }
    }
}
