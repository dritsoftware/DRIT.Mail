namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents a response to a meeting request.
    /// </summary>
    /// <remarks>
    ///     A Meeting Response object takes the form of one of three types: accept, tentatively accept, or 
    ///     decline. The properties specified in sections 2.2.7.1 through 2.2.7.8 apply to all response types, 
    ///     except where individually noted. Unless otherwise specified, these properties are to always exist.
    ///     <para>
    ///         Reference: MS-OXOCAL 2.2.7 Meeting Response Object
    ///     </para>
    /// </remarks>
    public class MapiMeetingResponse : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMeetingResponse"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiMeetingResponse(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        /// <summary>
        ///     Gets or sets the specific type of the Message object.
        /// </summary>
        /// <remarks>
        ///     The value of the PidTagMessageClass property MUST begin with 
        ///     "IPM.Schedule.Meeting.Resp" and MUST be appended with either ".Pos", ".Tent", or ".Neg", 
        ///     indicating accept, tentatively accept, or decline, respectively.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.7.1 PidTagMessageClass Property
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
        ///     Gets or sets a localized string that contains an implementation-dependent response to a meeting request to accept, 
        ///     tentatively accept, decline, or propose a new time for a meeting. 
        /// </summary>
        /// <remarks>
        ///     For example, if localized in English, this property can be set to values such as, "Accepted", 
        ///     "Tentative", "Declined", or "New Time Proposed".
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
        ///     Gets the the proposed value for the AppointmentStartWhole property for a counter proposal.
        /// </summary>
        /// <remarks>
        ///     This value is specified in UTC.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.7.3 PidLidAppointmentProposedStartWhole Property
        ///     </para>
        /// </remarks>
        public DateTime? AppointmentProposedStartWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposedStartWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposedStartWhole, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the the proposed value for the AppointmentEndWhole property for a counter proposal.
        /// </summary>
        /// <remarks>
        ///     This value is specified in UTC.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.7.4 PidLidAppointmentProposedEndWhole Property
        ///     </para>
        /// </remarks>
        public DateTime? AppointmentProposedEndWhole
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposedEndWhole);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposedEndWhole, value);
            }
        }

        /// <summary>     
        ///     Gets or sets the proposed value for the AppointmentDuration property for a counter proposal.
        /// </summary>
        /// <remarks>
        ///     If set, it is equal to the number of minutes between the value of the 
        ///     AppointmentProposedStartWhole property and the value of the 
        ///     AppointmentProposedEndWhole property.
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.7.5 PidLidAppointmentProposedDuration Property
        ///     </para>
        /// </remarks>
        public int? AppointmentProposedDuration
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposedDuration);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentProposedDuration, value);    
            }
        }

        /// <summary>     
        ///     Gets or sets a value indicating that the Meeting Response object is a counter proposal.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.7.6 PidLidAppointmentCounterProposal Property
        ///     </para>
        /// </remarks>
        public bool? AppointmentCounterProposal
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentCounterProposal);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Appointment, Constants.PidLidAppointmentCounterProposal, value);    
            }
        }

        /// <summary>     
        ///     Gets or sets a value indicating that the user did not include any text in the body of the Meeting Response object.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOCAL 2.2.7.7 PidLidIsSilent Property
        ///     </para>
        /// </remarks>
        public bool? IsSilent
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Meeting, Constants.PidLidIsSilent);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Meeting, Constants.PidLidIsSilent, value);
            }
        }

        /// <summary>     
        ///     Gets or sets a value indicating that the Meeting Response object was out-of-date when it was received.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOCAL 2.2.7.8 PidLidPromptSendUpdate Property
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
