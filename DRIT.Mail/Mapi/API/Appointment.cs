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
            if (timeZoneInfo == null)
            {
                throw new ArgumentNullException(nameof(timeZoneInfo));
            }

            var appointment = new Appointment(mapiAppointment, timeZoneInfo);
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
        /// Sets the default values.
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
        ///     Gets or sets whether this appointment occupies the entire day; <see langword="null"/> when it is not set.
        /// </summary>
        /// <remarks>
        ///     Setting this to <see langword="true"/> moves <see cref="Start"/> to midnight and <see cref="End"/> to the
        ///     midnight that ends the day (the next one when it is not midnight), in the time zone of the appointment. A start
        ///     or an end that is not set yet is made from the other one. When there is no time yet, only the flag is set.
        ///     Setting it to <see langword="false"/> or <see langword="null"/> does not change the times.
        ///     Reference: MS-OXOCAL 2.2.1.9 PidLidAppointmentSubType Property
        /// </remarks>
        public bool? AllDayEvent
        {
            get
            {
                return this.mapiAppointment.AppointmentSubType;
            }

            set
            {
                this.mapiAppointment.AppointmentSubType = value;

                if (value != true)
                {
                    return;
                }

                var start = this.Start;
                var end = this.End;
                if (!start.HasValue && !end.HasValue)
                {
                    return;
                }

                var first = start.HasValue ? start.Value.Date : (end.Value.TimeOfDay == TimeSpan.Zero ? end.Value.AddDays(-1) : end.Value.Date);
                var last = end.HasValue ? end.Value : first.AddDays(1);
                if (last.TimeOfDay != TimeSpan.Zero)
                {
                    last = last.Date.AddDays(1);
                }

                if (last <= first)
                {
                    last = first.AddDays(1);
                }

                this.Start = first;
                this.End = last;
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
        /// Gets or sets the busy status value.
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
        /// Gets or sets the duration value.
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

                return this.EndTimeZoneDefinition.ToLocal(this.EndUTC.Value);
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAppointment.AppointmentEndWhole = null;
                    return;
                }

                this.EnsureTimeZoneDefinition(this.EndTimeZoneDefinition);
                this.EndUTC = this.EndTimeZoneDefinition.ToUtc(value.Value);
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
                return this.StartTimeZoneDefinition.ToLocal(this.StartUTC.Value);
            }

            set
            {
                if (!value.HasValue)
                {
                    this.mapiAppointment.AppointmentStartWhole = null;
                    return;
                }
                this.EnsureTimeZoneDefinition(this.StartTimeZoneDefinition);
                this.StartUTC = this.StartTimeZoneDefinition.ToUtc(value.Value);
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

        

        /// <summary>
        ///     Gives a definition without rules the time zone of the appointment (the local time zone when it has none), so
        ///     that a time that is set is stored with the zone it is in.
        /// </summary>
        private void EnsureTimeZoneDefinition(TimezoneDefinitionStructure definition)
        {
            if (definition.Rules == null || definition.Rules.Length == 0)
            {
                definition.From(this._timeZoneInfo ?? TimeZoneInfo.Local);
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
            // A definition without rules (an appointment that was never given a time zone) is not a valid structure.
            if (this._startTimeZoneDefinition.Rules != null && this._startTimeZoneDefinition.Rules.Length > 0)
            {
                this.mapiAppointment.AppointmentTimeZoneDefinitionStartDisplay =
                    this._startTimeZoneDefinition.ToByteArray();
            }

            if (this._endTimeZoneDefinition.Rules != null && this._endTimeZoneDefinition.Rules.Length > 0)
            {
                this.mapiAppointment.AppointmentTimeZoneDefinitionEndDisplay =
                    this._endTimeZoneDefinition.ToByteArray();
            }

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
