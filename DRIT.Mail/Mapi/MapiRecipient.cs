namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides mapi recipient functionality.
    /// </summary>
    public class MapiRecipient : AbstractMapiItem, IMapiRecipient
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiRecipient"/> class.
        /// </summary>
        public MapiRecipient()
            : this(new StubMapiPropertyReaderWriter())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiRecipient"/> class.
        /// </summary>
        /// <param name="readerWriter">The reader writer used by the operation.</param>
        internal MapiRecipient(AbstractMapiPropertyReaderWriter readerWriter)
            : base(readerWriter)
        {
        }

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public void From(IMapiRecipient item)
        {
            this.MapiPropertyWriter.From(GetPropertyReader(item));
        }

        /// <summary>
        ///     Returns the source of the property values of any recipient implementation.
        /// </summary>
        /// <remarks>
        ///     A recipient is not always a <see cref="MapiRecipient"/>: the recipient table of a PST file hands out
        ///     table rows, which implement the interface but are not MAPI items, and a caller can implement it too.
        ///     Casting to the item class made every copy from such a recipient fail with an
        ///     <see cref="InvalidCastException"/>.
        /// </remarks>
        internal static IMapiPropertyReader GetPropertyReader(IMapiRecipient recipient)
        {
            if (recipient == null)
            {
                throw new ArgumentNullException(nameof(recipient));
            }

            var item = recipient as AbstractReadOnlyMapiItem;
            if (item != null)
            {
                return item.MapiPropertyReader;
            }

            var reader = recipient as IMapiPropertyReader;
            if (reader != null)
            {
                return reader;
            }

            // An implementation from outside the library offers its values only through the interface.
            var copy = new MapiRecipient();
            if (recipient.AddressType != null) copy.AddressType = recipient.AddressType;
            if (recipient.DisplayName != null) copy.DisplayName = recipient.DisplayName;
            if (recipient.DisplayType.HasValue) copy.DisplayType = recipient.DisplayType;
            if (recipient.EmailAddress != null) copy.EmailAddress = recipient.EmailAddress;
            if (recipient.EntryID != null) copy.EntryID = recipient.EntryID;
            if (recipient.ObjectType.HasValue) copy.ObjectType = recipient.ObjectType;
            if (recipient.RecipientType.HasValue) copy.RecipientType = recipient.RecipientType;
            if (recipient.Responsibility.HasValue) copy.Responsibility = recipient.Responsibility;
            if (recipient.SearchKey != null) copy.SearchKey = recipient.SearchKey;
            if (recipient.SendRichInfo.HasValue) copy.SendRichInfo = recipient.SendRichInfo;
            if (recipient.ResponseRequested.HasValue) copy.ResponseRequested = recipient.ResponseRequested;
            if (recipient.ResponseStatus.HasValue) copy.ResponseStatus = recipient.ResponseStatus;
            if (recipient.RecipientFlags.HasValue) copy.RecipientFlags = recipient.RecipientFlags;
            if (recipient.RecipientTrackStatus.HasValue) copy.RecipientTrackStatus = recipient.RecipientTrackStatus;
            if (recipient.RecipientTrackStatusTime.HasValue) copy.RecipientTrackStatusTime = recipient.RecipientTrackStatusTime;
            if (recipient.RecipientProposed.HasValue) copy.RecipientProposed = recipient.RecipientProposed;
            if (recipient.RecipientProposedStartTime.HasValue) copy.RecipientProposedStartTime = recipient.RecipientProposedStartTime;
            if (recipient.RecipientProposedEndTime.HasValue) copy.RecipientProposedEndTime = recipient.RecipientProposedEndTime;
            return copy.MapiPropertyReader;
        }

        /// <summary>
        /// Gets or sets the address type value.
        /// </summary>
        public string AddressType
        {
            get
            {
                return this.GetString(Constants.PidTagAddressType);
            }

            set
            {
                this.SetString(Constants.PidTagAddressType, value);
            }
        }

        /// <summary>
        ///     
        /// </summary>
        public override string DisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagDisplayName, value);
            }
        }

        /// <summary>
        ///     Type of recipient.
        /// </summary>
        public int? DisplayType
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagDisplayType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagDisplayType, value);
            }
        }

        /// <summary>
        /// Gets or sets the email address value.
        /// </summary>
        public string EmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagEmailAddress);
            }

            set
            {
                this.SetString(Constants.PidTagEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the EntryID of the recipient..
        /// </summary>
        public byte[] EntryID
        {
            get
            {
                return this.GetBinary(Constants.PidTagEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the type of Server object.
        /// </summary>
        public override int? ObjectType
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagObjectType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagObjectType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the EntryID of the recipient.
        /// </summary>
        public byte[] RecipientEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagRecipientEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagRecipientEntryId, value);
            }
        }

       

        /// <summary>
        ///     Gets or sets the the type of a recipient on the message.
        /// </summary>
        /// <remarks>
        ///     This property is set on each recipient. Valid values for this property are as follows.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>The recipient is the message originator.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>The recipient is a primary recipient.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>The recipient is a Cc recipient.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>The recipient is a Bcc recipient.</description>
        ///         </item>         
        ///     </list>
        ///     <para>
        ///             Additionally, the following flags apply to a resend message. These flags can be combined with the
        ///             values listed in the previous table by using a bitwise OR. 
        ///     </para>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x10000000</term>
        ///             <description>Indicates that the resend message needs to be delivered to the recipient.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x80000000</term>
        ///             <description>Indicates that the resend message does not need to be delivered to the recipient.</description>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOMSG 2.2.3.1 PidTagRecipientType Property
        /// </remarks>
        public int? RecipientType
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRecipientType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRecipientType, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether another mail agent has ensured that the message will be delivered.
        /// </summary>
        public bool? Responsibility
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagResponsibility);
            }

            set
            {
                this.SetBoolean(Constants.PidTagResponsibility, value);
            }
        }

        /// <summary>
        ///     Search Key.
        /// </summary>
        public override byte[] SearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagSearchKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagSearchKey, value);
            }
        }

        /// <summary>
        /// Gets or sets the seven bit display name value.
        /// </summary>
        public string SevenBitDisplayName
        {
            get
            {
                return this.GetString(Constants.PidTag7BitDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTag7BitDisplayName, value);
            }
        }

        /// <summary>
        ///     Handling Responsibility.
        /// </summary>
        public bool? SendRichInfo
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagSendRichInfo);
            }

            set
            {
                this.SetBoolean(Constants.PidTagSendRichInfo, value);
            }
        }

        #region MS-OXOCAL 2.2.4.10 RecipientRow Properties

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
        ///     Gets or sets a bit field that describes the recipient status.
        /// </summary>
        /// <remarks>
        ///     MS-OXOCAL 2.2.4.10.1 PidTagRecipientFlags Property
        /// </remarks>
        public int? RecipientFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRecipientFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRecipientFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the response status that is returned by the attendee. 
        /// </summary>
        /// <remarks>
        ///     MS-OXOCAL 2.2.4.10.2 PidTagRecipientTrackStatus Property
        /// </remarks>
        public int? RecipientTrackStatus
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRecipientTrackStatus);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRecipientTrackStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets  the date and time at which the attendee responded. 
        /// </summary>
        /// <remarks>
        ///     The value is specified in UTC.
        ///     2.2.4.10.3 PidTagRecipientTrackStatusTime Property
        /// </remarks>
        public DateTime? RecipientTrackStatusTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagRecipientTrackStatusTime);
            }

            set
            {
                this.SetTime(Constants.PidTagRecipientTrackStatusTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the attendee proposed a new date and/or time.
        /// </summary>
        public bool? RecipientProposed
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagRecipientProposed);
            }

            set
            {
                this.SetBoolean(Constants.PidTagRecipientProposed, value);
            }
        }

        /// <summary>
        ///     Gets or sets  the value requested by the attendee to set as the value of the AppointmentStartWhole property for the single-instance Meeting object or Exception object. 
        /// </summary>
        /// <remarks>
        ///     The value is specified in UTC.
        ///     2.2.4.10.5 PidTagRecipientProposedStartTime Property
        /// </remarks>
        public DateTime? RecipientProposedStartTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagRecipientProposedStartTime);
            }

            set
            {
                this.SetTime(Constants.PidTagRecipientProposedStartTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets  the value requested by the attendee to set as the value of the AppointmentStartWhole property for the single-instance Meeting object or Exception object. 
        /// </summary>
        /// <remarks>
        ///     The value is specified in UTC.
        ///     <para>
        ///         2.2.4.10.6 PidTagRecipientProposedEndTime Property
        ///     </para>
        /// </remarks>
        public DateTime? RecipientProposedEndTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagRecipientProposedEndTime);
            }

            set
            {
                this.SetTime(Constants.PidTagRecipientProposedEndTime, value);
            }
        }

        #endregion

        
    }
}
