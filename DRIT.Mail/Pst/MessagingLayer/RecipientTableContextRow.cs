namespace DRIT.Mail.Pst.MessagingLayer
{
    using System;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents a row in the Recipient Table.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-PST 2.4.5.3.1 Recipient Table Template
    /// </remarks>
    internal class RecipientTableContextRow : AbstractTableContextRow, IMapiRecipient
    {

        public RecipientTableContextRow(TableContextReaderWriter tableContext, TableRow tableRow)
            : base(tableContext,tableRow)
        {

        }

        /// <summary>
        ///     Gets or sets the type of the recipient address
        /// </summary>
        public string AddressType
        {
            get
            {
                return this.GetString(Constants.PidTagAddressType);
            }

            set
            {
                this.SetString(Constants.PidTagAddressType,value);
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
        ///     Gets or sets the display name of the recipient. 
        /// </summary>
        public string DisplayName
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
        ///     Gets or sets the display type value.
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
        ///     Gets or sets the e-mail address of recipient.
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
        ///     Gets or sets the recipient object type.
        /// </summary>
        public int? ObjectType
        {
            get
            {
                return this.GetInteger32(Constants.PidTagObjectType);
            }

            set
            {
                this.SetInteger32(Constants.PidTagObjectType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the type of recipient.
        /// </summary>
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
        ///     Gets or sets the record key value.
        /// </summary>
        public byte[] RecordKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagRecordKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagRecordKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the recipient is handling responsibility.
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
        ///     Gets or sets the search key value.
        /// </summary>
        public byte[] SearchKey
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
        ///     Gets or sets whether to send rich info for recipient.
        /// </summary>
        public bool? SendRichInfo
        {
            get
            {
                return this.GetBoolean(Constants.PidTagSendRichInfo);
            }

            set
            {
                this.SetBoolean(Constants.PidTagSendRichInfo, value);
            }
        }

        

        /// <summary>
        ///     Gets or sets the 7-bit Display name.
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
