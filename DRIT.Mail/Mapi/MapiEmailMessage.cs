namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOMSG
    /// </remarks>
    public class MapiEmailMessage : MapiMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessage"/> class.
        /// </summary>
        public MapiEmailMessage()
            : this(new StubMapiPropertyReaderWriter())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessage"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiEmailMessage(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : this(mapiPropertyReaderWriter, mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiEmailMessage"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        internal MapiEmailMessage(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        #region E-Mail Object Properties

        /// <summary>
        ///     Gets or sets the user's preference for viewing external content (such as links to images on a Hypertext Transfer
        ///     Protocol (HTTP)server) in the message body.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.1 PidTagBlockStatus Property
        /// </remarks>
        public int? BlockStatus
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagBlockStatus);
            }
            set
            {
                this.SetInteger32(Constants.PidTagBlockStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets a computed value,
        ///     derived from other conversation-related properties, that identifies a message as belonging to a
        ///     specific conversation. This property is computed by the application, server or client.
        /// </summary>
        /// <remarks>
        ///     2.2.1.2 PidTagConversationId Property
        /// </remarks>
        public byte[] ConversationId
        {
            get
            {
                return this.GetBinary(Constants.PidTagConversationId);
            }
            set
            {
                this.SetBinary(Constants.PidTagConversationId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the relative position of this message within a conversation thread.
        /// </summary>
        public byte[] ConversationIndex
        {
            get
            {
                return this.GetBinary(Constants.PidTagConversationIndex);
            }
            set
            {
                this.SetBinary(Constants.PidTagConversationIndex, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is is set to TRUE
        ///     if the GUID portion of the value of the PidTagConversationIndex property (section 2.2.1.3) will
        ///     be used to compute the value of the PidTagConversationId property (section 2.2.1.2), assuming
        ///     the client or server application implements the PidTagConversationId property. Otherwise, this
        ///     property is set to FALSE.
        /// </summary>
        /// <remarks>
        ///     2.2.1.4 PidTagConversationIndexTracking Property
        /// </remarks>
        public bool? ConversationIndexTracking
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagConversationIndexTracking);
            }
            set
            {
                this.SetBoolean(Constants.PidTagConversationIndexTracking, value);
            }
        }

        /// <summary>
        ///     Gets or sets  an unchanging
        ///     copy of the original subject. The property is set to the same value as the
        ///     PidTagNormalizedSubject property ([MS-OXCMSG] section 2.2.1.10) on an E-mail object when it
        ///     is submitted.
        /// </summary>
        /// <remarks>
        ///     This is basically the subject from which Fwd:, Re, etc. has been removed
        /// </remarks>
        public string ConversationTopic
        {
            get
            {
                return this.GetString(Constants.PidTagConversationTopic);
            }
            set
            {
                this.SetString(Constants.PidTagConversationTopic, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date and time, in UTC, at which the sender prefers the message to be delivered.
        /// </summary>
        /// <remarks>
        ///     This property MAY be included in the response. If the property is absent, the message is delivered as soon as
        ///     possible. If
        ///     it is present, the property SHOULD have the same value as the PidTagDeferredSendTime
        ///     property (section 2.2.3.4).
        ///     Reference 2.2.1.6 PidTagDeferredDeliveryTime Property
        /// </remarks>
        public DateTime? DeferredDeliveryTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagDeferredDeliveryTime);
            }
            set
            {
                this.SetTime(Constants.PidTagDeferredDeliveryTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of Bcc recipient
        ///     display names, separated by semicolons, if an e-mail message has Bcc recipients. Otherwise, this
        ///     property contains an empty string, as specified in [MS-OXCMSG] section 3.2.5.2.
        /// </summary>
        /// <remarks>
        ///     2.2.1.7 PidTagDisplayBcc Property
        /// </remarks>
        public string DisplayBcc
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayBcc);
            }
            set
            {
                this.SetString(Constants.PidTagDisplayBcc, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of Cc recipient display
        ///     names, separated by semicolons, if an e-mail message has Cc recipients. Otherwise, this property
        ///     contains an empty string, as specified in [MS-OXCMSG] section 3.2.5.2.
        /// </summary>
        /// <remarks>
        ///     2.2.1.8 PidTagDisplayCc Property
        /// </remarks>
        public string DisplayCc
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayCc);
            }
            set
            {
                this.SetString(Constants.PidTagDisplayCc, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of the primary
        ///     recipient display names, separated by semicolons, if an e-mail message has primary recipients.
        ///     Otherwise, this property contains an empty string, as specified in [MS-OXCMSG] section 3.2.5.2.
        /// </summary>
        /// <remarks>
        ///     2.2.1.9 PidTagDisplayTo Property
        /// </remarks>
        public string DisplayTo
        {
            get
            {
                return this.GetString(Constants.PidTagDisplayTo);
            }

            set
            {
                this.SetString(Constants.PidTagDisplayTo, value);
            }
        }

        /// <summary>
        ///     Gets or sets the icon to be used by the user interface when displaying a group of E-mail objects.
        /// </summary>
        /// <remarks>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Mail item state</term>
        ///             <term>Mail item icon index</term>
        ///         </listheader>
        ///         <item>
        ///             <term>New mail</term>
        ///             <term>0xFFFFFFFF</term>
        ///         </item>
        ///         <item>
        ///             <term>Read mail</term>
        ///             <term>0x00000100</term>
        ///         </item>
        ///         <item>
        ///             <term>Unread mail</term>
        ///             <term>0x00000101</term>
        ///         </item>
        ///         <item>
        ///             <term>Submitted mail</term>
        ///             <term>0x00000102</term>
        ///         </item>
        ///         <item>
        ///             <term>Unsent mail</term>
        ///             <term>0x00000103</term>
        ///         </item>
        ///         <item>
        ///             <term>Receipt mail</term>
        ///             <term>0x00000104</term>
        ///         </item>
        ///         <item>
        ///             <term>Replied mail</term>
        ///             <term>0x00000105</term>
        ///         </item>
        ///         <item>
        ///             <term>Forwarded mail</term>
        ///             <term>0x00000106</term>
        ///         </item>
        ///         <item>
        ///             <term>Remote mail</term>
        ///             <term>0x00000107</term>
        ///         </item>
        ///         <item>
        ///             <term>Delivery receipt</term>
        ///             <term>0x00000108</term>
        ///         </item>
        ///         <item>
        ///             <term>Read receipt</term>
        ///             <term>0x00000109</term>
        ///         </item>
        ///         <item>
        ///             <term>Non-delivery report</term>
        ///             <term>0x0000010A</term>
        ///         </item>
        ///         <item>
        ///             <term>Non-read receipt</term>
        ///             <term>0x0000010B</term>
        ///         </item>
        ///         <item>
        ///             <term>Recall_S mails</term>
        ///             <term>0x0000010C</term>
        ///         </item>
        ///         <item>
        ///             <term>Recall_F mail</term>
        ///             <term>0x0000010D</term>
        ///         </item>
        ///         <item>
        ///             <term>Tracking mail</term>
        ///             <term>0x0000010E</term>
        ///         </item>
        ///         <item>
        ///             <term>Out of Office mail</term>
        ///             <term>0x0000011B</term>
        ///         </item>
        ///         <item>
        ///             <term>Recall mail</term>
        ///             <term>0x0000011C</term>
        ///         </item>
        ///         <item>
        ///             <term>Tracked mail</term>
        ///             <term>0x00000130</term>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.10 PidTagIconIndex Property
        ///     </para>
        /// </remarks>
        public virtual int? IconIndex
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
        ///     Gets or sets the encoding method and Hypertext Markup Language (HTML) inclusion for attachments and
        ///     SHOULD be set on an outgoing e-mail message.
        /// </summary>
        /// <remarks>
        ///     2.2.1.11 PidTagInternetMailOverrideFormat Property
        /// </remarks>
        public virtual int? InternetMailOverrideFormat
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagInternetMailOverrideFormat);
            }
            set
            {
                this.SetInteger32(Constants.PidTagInternetMailOverrideFormat, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that corresponds to the Message-id field, as specified in [RFC2822].
        /// </summary>
        /// <remarks>
        ///     This property SHOULD be present on all e-mail
        ///     messages. More details about the conversion between this property and the Message-id field are
        ///     specified in [MS-OXCMAIL] section 2.1.3.2.11.
        ///     Reference: 2.2.1.12 PidTagInternetMessageId Property
        /// </remarks>
        public string InternetMessageId
        {
            get
            {
                return this.GetString(Constants.PidTagInternetMessageId);
            }
            set
            {
                this.SetString(Constants.PidTagInternetMessageId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the in-reply-to field, as specified in [RFC2822], and contains the value of the original message's
        ///     PidTagInternetMessageId property (section 2.2.1.12).
        /// </summary>
        /// <remarks>
        ///     This property is set on all message replies.
        ///     2.2.1.13 PidTagInReplyToId Property
        /// </remarks>
        public string InReplyToId
        {
            get
            {
                return this.GetString(Constants.PidTagInReplyToId);
            }
            set
            {
                this.SetString(Constants.PidTagInReplyToId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the last verb executed for the message item to which it is related.
        /// </summary>
        /// <remarks>
        ///     This property is used by the client to display the last operation performed on the item.
        ///     2.2.1.14 PidTagLastVerbExecuted Property
        /// </remarks>
        public int? LastVerbExecuted
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagLastVerbExecuted);
            }
            set
            {
                this.SetInteger32(Constants.PidTagLastVerbExecuted, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date and time, in UTC, during which the operation represented by the value of the
        ///     PidTagLastVerbExecuted property (section 2.2.1.14) took place.
        /// </summary>
        /// <remarks>
        ///     2.2.1.15 PidTagLastVerbExecutionTime Property
        /// </remarks>
        public DateTime? LastVerbExecutionTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagLastVerbExecutionTime);
            }
            set
            {
                this.SetTime(Constants.PidTagLastVerbExecutionTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating that the receiving mailbox owner is one of the primary recipients of an e -mail
        ///     message.
        /// </summary>
        /// <remarks>
        ///     If this property is present, it is set to either 0x01, in which case, the receiving mailbox owner is
        ///     specifically named as a primary recipient of an e-mail message and is not part of a distribution
        ///     list; or 0x00, in which case the receiving mailbox owner is not a primary recipient of an e-mail
        ///     message. The default is 0x00.
        ///     Reference: 2.2.1.17 PidTagMessageToMe Property
        /// </remarks>
        public bool? MessageToMe
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagMessageToMe);
            }
            set
            {
                this.SetBoolean(Constants.PidTagMessageToMe, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating that the receiving mailbox owner is a Cc recipient of an e-mail message.
        /// </summary>
        /// <remarks>
        ///     If this property is present, it is set to either 0x01, in which case the receiving mailbox owner is specifically
        ///     named as a
        ///     Cc recipient of an e-mail message and is not part of a distribution list; or 0x00, in which case the
        ///     receiving mailbox owner is not a Cc recipient of an e-mail message. The default is 0x00.
        ///     Reference: 2.2.1.18 MS-OXOMSG PidTagMessageCcMe Property
        /// </remarks>
        public bool? MessageCcMe
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagMessageCcMe);
            }
            set
            {
                this.SetBoolean(Constants.PidTagMessageCcMe, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicating that the receiving mailbox owner is a primary or a Cc recipient of an e-mail
        ///     message.
        /// </summary>
        /// <remarks>
        ///     If this property is present, it is set to either 0x01, in which case the receiving mailbox owner is
        ///     specifically named as a primary or a Cc recipient of an e-mail message and is not part of a
        ///     distribution list, or 0x00, in which case the receiving mailbox owner is not a primary and not a Cc
        ///     recipient of an e-mail message. The default is 0x00.
        ///     Reference: MS-OXOMSG 2.2.1.19 PidTagMessageRecipientMe Property
        /// </remarks>
        public bool? MessageRecipientMe
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagMessageRecipientMe);
            }
            set
            {
                this.SetBoolean(Constants.PidTagMessageRecipientMe, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether an e-mail sender requests an e-mail delivery receipt from an e-mail
        ///     client or server.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.20 PidTagOriginatorDeliveryReportRequested Property
        /// </remarks>
        public bool? OriginatorDeliveryReportRequested
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagOriginatorDeliveryReportRequested);
            }
            set
            {
                this.SetBoolean(Constants.PidTagOriginatorDeliveryReportRequested, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether an e-mail sender requests suppression of non-delivery reports.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.21 PidTagOriginatorNonDeliveryReportRequested Property
        /// </remarks>
        public bool? OriginatorNonDeliveryReportRequested
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagOriginatorNonDeliveryReportRequested);
            }
            set
            {
                this.SetBoolean(Constants.PidTagOriginatorNonDeliveryReportRequested, value);
            }
        }

        /// <summary>
        ///     Gets or sets  the sensitivity value of the original e-mail message.
        /// </summary>
        /// <remarks>
        ///     This property is set on replying and forwarding e-mail
        ///     messages by using the value of the PidTagSensitivity property ([MS-OXCMSG] section 2.2.1.13)
        ///     of the original message.
        ///     Reference: MS-OXOMSG 2.2.1.22 PidTagOriginalSensitivity Property
        /// </remarks>
        public int? OriginalSensitivity
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagOriginalSensitivity);
            }
            set
            {
                this.SetInteger32(Constants.PidTagOriginalSensitivity, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail address type for the end user represented by the receiving mailbox owner, as
        ///     specified in the AddressType field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     If the receiving mailbox owner receives the e-mail message on his or
        ///     her own behalf, this property is set to the value of the PidTagReceivedByAddressType property
        ///     (section 2.2.1.36).
        ///     Reference: MS-OXOMSG 2.2.1.23 PidTagReceivedRepresentingAddressType Property
        /// </remarks>
        public string ReceivedRepresentingAddressType
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedRepresentingAddressType);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedRepresentingAddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail address for the end user represented by the receiving mailbox owner, as
        ///     specified in the EmailAddress field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     If the receiving mailbox owner receives the e-mail message on his or her own behalf, this
        ///     property is set to the value of the ReceivedByEmailAddress property.
        ///     Reference: MS-OXOMSG 2.2.1.24 PidTagReceivedRepresentingEmailAddress Property
        /// </remarks>
        public string ReceivedRepresentingEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedRepresentingEmailAddress);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedRepresentingEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book EntryID that identifies the end user represented by the receiving mailbox owner, as
        ///     specified in the EntryID field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.25 PidTagReceivedRepresentingEntryId Property
        /// </remarks>
        public byte[] ReceivedRepresentingEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagReceivedRepresentingEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagReceivedRepresentingEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets  the display name for the end user represented by the receiving mailbox owner, as specified by the
        ///     DisplayName field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.26 PidTagReceivedRepresentingName Property
        /// </remarks>
        public string ReceivedRepresentingName
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedRepresentingName);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedRepresentingName, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book search key that contains a binary-comparable key of the end user represented by
        ///     the receiving mailbox owner, as specified by the SearchKey field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.27 PidTagReceivedRepresentingSearchKey Property
        /// </remarks>
        public byte[] ReceivedRepresentingSearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagReceivedRepresentingSearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagReceivedRepresentingSearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the SMTP email address of the user represented by the receiving mailbox owner.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.28  PidTagReceivedRepresentingSmtpAddress Property
        /// </remarks>
        public string ReceivedRepresentingSmtpAddress
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedRepresentingSmtpAddress);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedRepresentingSmtpAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the e-mail sender requests a read receipt from all recipients when this e-mail message is read
        ///     or
        ///     opened.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.29  PidTagReadReceiptRequested Property
        /// </remarks>
        public bool? ReadReceiptRequested
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagReadReceiptRequested);
            }

            set
            {
                this.SetBoolean(Constants.PidTagReadReceiptRequested, value);
            }
        }

        /// <summary>
        ///     Gets or sets the SMTP email address of the user to whom a read receipt is directed.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.30  PidTagReadReceiptSmtpAddress Property
        /// </remarks>
        public string ReadReceiptSmtpAddress
        {
            get
            {
                return this.GetString(Constants.PidTagReadReceiptSmtpAddress);
            }
            set
            {
                this.SetString(Constants.PidTagReadReceiptSmtpAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the e-mail sender requests a non-read receipt from all recipients if this message is
        ///     deleted without being read.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.31 PidTagNonReceiptNotificationRequested Property
        /// </remarks>
        public bool? NonReceiptNotificationRequested
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagNonReceiptNotificationRequested);
            }
            set
            {
                this.SetBoolean(Constants.PidTagNonReceiptNotificationRequested, value);
            }
        }

        /// <summary>
        ///     Gets or sets an Address Book EntryID structure and is defined in report messages to
        ///     identify the user who sent the original message.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.32 PidTagOriginalAuthorEntryId Property
        /// </remarks>
        public byte[] OriginalAuthorEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagOriginalAuthorEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagOriginalAuthorEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name of the sender of the original message referenced by a report message.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.33 PidTagOriginalAuthorName Property
        /// </remarks>
        public string OriginalAuthorName
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalAuthorName);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalAuthorName, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the original message was displayed to the user or deleted. It is only defined on report
        ///     messages.
        /// </summary>
        /// <remarks>
        ///     Valid values for this property are as follows.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Description</description>
        ///         </listheader>
        ///         <item>
        ///             <term>displayed</term>
        ///             <description>The message was viewed by the user.</description>
        ///         </item>
        ///         <item>
        ///             <term>deleted</term>
        ///             <description>The message was erased by the user without being read.</description>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOMSG 2.2.1.34 PidTagReportDisposition Property
        /// </remarks>
        public string ReportDisposition
        {
            get
            {
                return this.GetString(Constants.PidTagReportDisposition);
            }
            set
            {
                this.SetString(Constants.PidTagReportDisposition, value);
            }
        }

        /// <summary>
        ///     Gets or sets a description of the action that a client has performed on behalf of a user (report messages only).
        /// </summary>
        /// <remarks>
        ///     Valid values for this property are as follows.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Description</description>
        ///         </listheader>
        ///         <item>
        ///             <term>manual-action/ MDN-sentmanually</term>
        ///             <description>The client displayed a prompt to the user before sending the report message.</description>
        ///         </item>
        ///         <item>
        ///             <term>manual-action/ MDN-sentautomatically</term>
        ///             <description>The client did not display a prompt to the user before sending the report message.</description>
        ///         </item>
        ///     </list>
        ///     Reference: MS-OXOMSG 2.2.1.35 PidTagReportDispositionMode Property
        /// </remarks>
        public string ReportDispositionMode
        {
            get
            {
                return this.GetString(Constants.PidTagReportDispositionMode);
            }
            set
            {
                this.SetString(Constants.PidTagReportDispositionMode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail message receiver's e-mail address type, as specified by the AddressType field of the
        ///     RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.36 PidTagReceivedByAddressType Property
        /// </remarks>
        public string ReceivedByAddressType
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedByAddressType);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedByAddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail message receiver's e-mail address, as specified by the EmailAddress field of the
        ///     RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.37 PidTagReceivedByEmailAddress Property
        /// </remarks>
        public string ReceivedByEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedByEmailAddress);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedByEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book EntryID that contains the e-mail message receiver of the E-mail object.
        ///     The address book EntryID data format is specified by the EntryID field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.38 PidTagReceivedByEntryId Property
        /// </remarks>
        public byte[] ReceivedByEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagReceivedByEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagReceivedByEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail message receiver's display name, as specified by the DisplayName field of the RecipientRow
        ///     structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.39 PidTagReceivedByName Property
        /// </remarks>
        public string ReceivedByName
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedByName);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedByName, value);
            }
        }

        /// <summary>
        ///     Gets or sets an an address book search key that contains a binary-comparable key that is used to identify
        ///     correlated objects for a search.
        /// </summary>
        /// <remarks>
        ///     This property is computed and set by concatenating the message receiver's AddressType and EmailAddress with a colon
        ///     in between
        ///     (for example, &lt;TYPE&gt;:&lt;E-MAIL ADDRESS&gt;), as specified by the SearchKey field of the RecipientRow
        ///     structure.
        ///     Reference: MS-OXOMSG 2.2.1.40 PidTagReceivedBySearchKey Property
        /// </remarks>
        public byte[] ReceivedBySearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagReceivedBySearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagReceivedBySearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the email message receiver's SMTP email address.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.41 PidTagReceivedBySmtpAddress Property
        /// </remarks>
        public string ReceivedBySmtpAddress
        {
            get
            {
                return this.GetString(Constants.PidTagReceivedBySmtpAddress);
            }
            set
            {
                this.SetString(Constants.PidTagReceivedBySmtpAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether adding additional or different recipients (1), when forwarding the message, is prohibited for
        ///     the e-mail message.
        /// </summary>
        /// <remarks>
        ///     This property is set based on the value of the e-mail message's PidTagSensitivity property ([MS-OXCMSG] section
        ///     2.2.1.13). If the PidTagSensitivity property is set to 0x00000000 (normal) or 0x00000003 (confidential), this
        ///     property is set to 0x00 or is absent, meaning that adding additional or different recipients (1) to the e-mail
        ///     message is allowed. If the PidTagSensitivity property of the E-mail object is set to 0x00000001 (personal) or
        ///     0x00000002 (private), this property is set to 0x01 to prevent adding additional or different recipients (1) of this
        ///     e-mail message through forwarding.
        ///     Reference: MS-OXOMSG 2.2.1.42 PidTagRecipientReassignmentProhibited Property
        /// </remarks>
        public bool? RecipientReassignmentProhibited
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagRecipientReassignmentProhibited);
            }
            set
            {
                this.SetBoolean(Constants.PidTagRecipientReassignmentProhibited, value);
            }
        }

        /// <summary>
        ///     Gets or sets a FlatEntryList structured array of address book EntryIDs for recipients (2) that will receive a
        ///     reply.
        /// </summary>
        /// <remarks>
        ///     When the PidTagReplyRecipientEntries property and the PidTagReplyRecipientNames property (section 2.2.1.44) are
        ///     defined, the reply is sent to all the recipients (2) identified by these two properties. If this property is
        ///     absent, a reply is sent only to the user identified by the PidTagSenderEntryId property (section 2.2.1.50). If
        ///     present, the property is set to a FlatEntryList structure of recipient (2) EntryIDs, as specified in [MS-OXCDATA]
        ///     section 2.3.3.
        ///     The PidTagReplyRecipientEntries property and the PidTagReplyRecipientNames property MUST be set in a way that they
        ///     contain the same number of recipients (2) in the same order.
        ///     Reference: MS-OXOMSG 2.2.1.43 PidTagReplyRecipientEntries Property
        /// </remarks>
        public byte[] ReplyRecipientEntries
        {
            get
            {
                return this.GetBinary(Constants.PidTagReplyRecipientEntries);
            }

            set
            {
                this.SetBinary(Constants.PidTagReplyRecipientEntries, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of display names for recipients that are to get a reply.
        /// </summary>
        /// <remarks>
        ///     If this property is absent, a reply is sent only to the user identified by the PidTagSenderName property (section
        ///     2.2.1.51).
        ///     If present, the property is set to one string containing the address book entry's recipient (2) display names
        ///     separated by semicolons.
        ///     Reference: MS-OXOMSG 2.2.1.44 PidTagReplyRecipientNames Property
        /// </remarks>
        public string ReplyRecipientNames
        {
            get
            {
                return this.GetString(Constants.PidTagReplyRecipientNames);
            }

            set
            {
                this.SetString(Constants.PidTagReplyRecipientNames, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether a reply to the e-mail message is requested by the e-mail message's sender.
        /// </summary>
        /// <remarks>
        ///     If this property is absent, the reply to the e-mail message is not requested.
        ///     If the property is present, it is set to either 0x01 if an e-mail sender requests a reply to the e-mail from
        ///     recipients (1) or 0x00, which is the same handling as if the property is absent.
        ///     Reference: MS-OXOMSG 2.2.1.45 PidTagReplyRequested Property
        /// </remarks>
        public virtual bool? ReplyRequested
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

        /// <summary>
        ///     Gets or sets whether an e-mail sender requests a response to a meeting request, as specified in [MS-OXOCAL] section
        ///     2.2.1.36, or requests a voting response (section 2.2.1.75)..
        /// </summary>
        /// <remarks>
        ///     If present, this property is set to either 0x01, in which case the response to the e-mail message is requested, or
        ///     0x00, in which case the response to the e-mail message is not requested. The default is 0x00.
        ///     Reference: MS-OXOMSG 2.2.1.46 PidTagResponseRequested Property
        /// </remarks>
        public virtual bool? ResponseRequested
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
        ///     Gets or sets whether the sender can receive all message content, including Rich Text Format (RTF) and Object
        ///     Linking and Embedding (OLE) objects.
        /// </summary>
        /// <remarks>
        ///     If this property is present, this property is set to either 0x01, indicating that the sender can receive all
        ///     message contents, or 0x00, indicating that the sender of the e-mail message is using a different type of e-mail
        ///     client. The default is 0x00.
        ///     Reference: MS-OXOMSG 2.2.1.47 PidTagSendRichInfo Property
        /// </remarks>
        public virtual bool? SendRichInfo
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

        

        

       

        

        /// <summary>
        ///     Gets or sets an action on the e-mail message, such as "RE: " for replying and "FW: " for forwarding.
        ///     If this property is absent, there is no subject prefix for the e-mail message.
        /// </summary>
        /// <remarks>
        ///     On report messages, the value of the SubjectPrefix property is set as follows for the specified types of reports
        ///     and responses:
        ///     <list>
        ///         <item>
        ///             <description>Delivery receipts: "Delivered: "</description>
        ///         </item>
        ///         <item>
        ///             <description>Read receipts: "Read: "</description>
        ///         </item>
        ///         <item>
        ///             <description>Sender response on read receipt requests: "Approved: "</description>
        ///         </item>
        ///         <item>
        ///             <description>Non-delivery reports: "Undeliverable: "</description>
        ///         </item>
        ///         <item>
        ///             <description>Non-read receipts: "Not Read: " or "read: "</description>
        ///         </item>
        ///     </list>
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
        ///     Gets or sets the transport-specific message envelope information for e-mail, as specified in [RFC2821].
        /// </summary>
        /// <remarks>
        ///     For outgoing messages with recipients (1) who have an SMTP address type,
        ///     and for incoming messages from a sender who has an SMTP address type, the client and server respectively MUST set
        ///     this property to a copy of the beginning of the message stream as received from SMTP,
        ///     up to the first blank line (double CRLF, as specified in [RFC5234].).
        ///     Reference: MS-OXOMSG 2.2.1.61 PidTagTransportMessageHeaders Property
        /// </remarks>
        public string TransportMessageHeaders
        {
            get
            {
                return this.GetString(Constants.PidTagTransportMessageHeaders);
            }
            set
            {
                this.SetString(Constants.PidTagTransportMessageHeaders, value);
                this.InvalidateHeadersCache();
            }
        }

        /// <summary>
        ///     Gets or sets the user-visible e-mail account name through which the e-mail message is sent.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The format of this string is implementation-dependent.
        ///         This property can be used by the client to determine which server to direct the mail to but is optional and the
        ///         value has no meaning to the server.
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.62 PidLidInternetAccountName Property
        ///     </para>
        /// </remarks>
        public string InternetAccountName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidInternetAccountName);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidInternetAccountName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail account ID through which the e-mail message is sent.
        /// </summary>
        /// <remarks>
        ///     The format of this string is implementation-dependent. This property can be used by the client to
        ///     determine which server to direct the mail to but is optional and the value has no meaning to the server.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.63 PidLidInternetAccountStamp Property
        ///     </para>
        /// </remarks>
        public string InternetAccountStamp
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidInternetAccountStamp);
            }
            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidInternetAccountStamp, value);
            }
        }

        /// <summary>
        ///     Gets or sets the first server to be used by a client to send the mail with.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The format of this property is implementation-dependent.
        ///         This property can be used by the client to determine which server to direct the mail to but is optional and the
        ///         value has no meaning to the server.
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.64 PidTagPrimarySendAccount Property
        ///     </para>
        /// </remarks>
        public string PrimarySendAccount
        {
            get
            {
                return this.GetString(Constants.PidTagPrimarySendAccount);
            }
            set
            {
                this.SetString(Constants.PidTagPrimarySendAccount, value);
            }
        }

        /// <summary>
        ///     Gets or sets the server that a client is currently attempting to use to send mail..
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The format of this property is implementation-dependent.
        ///         This property can be used by the client to determine which server to direct the mail to but is optional and the
        ///         value has no meaning to the server.
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.65 PidTagNextSendAcct Property
        ///     </para>
        /// </remarks>
        public string NextSendAcct
        {
            get
            {
                return this.GetString(Constants.PidTagNextSendAcct);
            }
            set
            {
                this.SetString(Constants.PidTagNextSendAcct, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set to TRUE if Transport Neutral Encapsulation Format (TNEF) is included on a message
        ///     when the message is converted from TNEF to MIME or SMTP format.
        ///     Otherwise, this property is set to FALSE. If this property is absent, implementers of this protocol MUST NOT
        ///     include TNEF on the message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         This property is set by either the client or the server, depending on which one is performing the conversion.
        ///         For information about conversions involving TNEF and MIME, see [MS-OXTNEF] and [MS-OXCMAIL].
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.66 PidLidUseTnef Property
        ///     </para>
        /// </remarks>
        public bool? UseTnef
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidUseTnef);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidUseTnef, value);
            }
        }

        /// <summary>
        ///     Gets or sets the options used in the processing of voting and tracking for e-mail messages.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The property can be absent, in which case the default value of 0x00000000 is used. If set, this property is set
        ///         to one of the values in the following table.
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.73 PidLidAutoProcessState Property
        ///     </para>
        /// </remarks>
        public bool? AutoProcessState
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidAutoProcessState);
            }
            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidAutoProcessState, value);
            }
        }

        /// <summary>
        ///     Gets or sets what voting responses the user can make in response to the message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.74 PidLidVerbStream Property
        ///     </para>
        /// </remarks>
        public byte[] VerbStream
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Common, Constants.PidLidVerbStream);
            }
            set
            {
                this.SetBinary(PropertySetIdentifier.Common, Constants.PidLidVerbStream, value);
            }
        }

        /// <summary>
        ///     Gets or sets the voting option that a respondent has selected.
        /// </summary>
        /// <remarks>
        ///     Corresponds to one of the values of the DisplayName field in the VoteOption structure.
        ///     If present, this property MUST be set to the textual description of the user interface element selected by the
        ///     user.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.75 PidLidVerbResponse Property
        ///     </para>
        /// </remarks>
        public string VerbResponse
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidVerbResponse);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidVerbResponse, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value is used in conjunction with an optimizing send client.
        /// </summary>
        /// <remarks>
        ///     The semantics of an optimizing send are specified in section 3.2.4.4 and section 3.3.5.1.3.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.76 PidTagTargetEntryId Property
        ///     </para>
        /// </remarks>
        public byte[] TargetEntryId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Common, Constants.PidTagTargetEntryId);
            }
            set
            {
                this.SetBinary(PropertySetIdentifier.Common, Constants.PidTagTargetEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether a client or server application can forego sending automated replies in response to this
        ///     message.
        /// </summary>
        /// <remarks>
        ///     Valid values are given in the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>-1</term>
        ///             <description>Suppress all automatic replies.</description>
        ///         </item>
        ///         <item>
        ///             <term>0</term>
        ///             <description>Do not suppress any automatic replies.</description>
        ///         </item>
        ///          <item>
        ///             <term>Values greater than 0</term>
        ///             <description>Suppress those replies indicated by the bits set on this value, as specified in the following table.</description>
        ///         </item>
        ///     </list>
        ///         When the value of this property is greater than 0, it is interpreted as a bitwise OR of one or more of the following values.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Suppress delivery reports.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Suppress non-delivery reports.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>Suppress read notifications from clients that receive the message.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000008</term>
        ///             <description>Suppress non-read notifications from clients that receive the message.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000010</term>
        ///             <description>Suppress Out of Office (OOF) messages.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000020</term>
        ///             <description>Suppress all auto-reply messages other than OOF notifications.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.77 PidTagAutoResponseSuppress Property
        ///     </para>
        /// </remarks>
        public int? AutoResponseSuppress
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidTagAutoResponseSuppress);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidTagAutoResponseSuppress, value);
            }
        }

        /// <summary>
        ///     Gets or sets the format that an e-mail editor can use for editing the message body (2)..
        /// </summary>
        /// <remarks>
        ///     Valid values are listed in the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value name</term>
        ///             <term>Value</term>
        ///             <term>Meaning</term>
        ///         </listheader>
        ///         <item>
        ///             <term>EditorFormatDontKnow</term>
        ///             <term>0x00</term>
        ///             <term>The format for the editor to use is unknown.</term>
        ///         </item>
        ///         <item>
        ///             <term>EditorFormatPlainText</term>
        ///             <term>0x01</term>
        ///             <term>The optimal editing format is plain text.</term>
        ///         </item>
        ///         <item>
        ///             <term>EditorFormatHtml</term>
        ///             <term>0x02</term>
        ///             <term>The optimal editing format is HTML.</term>
        ///         </item>
        ///         <item>
        ///             <term>EditorFormatRtf</term>
        ///             <term>0x03</term>
        ///             <term>The optimal editing format is RTF.</term>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.78 PidTagMessageEditorFormat Property
        ///     </para>
        /// </remarks>
        public int? MessageEditorFormat
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidTagMessageEditorFormat);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidTagMessageEditorFormat, value);
            }
        }

        /// <summary>
        ///     Gets or sets a unique identifier that indicates where the message originated..
        /// </summary>
        /// <remarks>
        ///     This property is optionally set, at the implementer's discretion, by a message transfer agent (MTA).
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.79 PidTagMessageSubmissionId Property
        ///     </para>
        /// </remarks>
        public byte[] MessageSubmissionId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Common, Constants.PidTagMessageSubmissionId);
            }
            set
            {
                this.SetBinary(PropertySetIdentifier.Common, Constants.PidTagMessageSubmissionId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the results reported by the Sender ID agent, which compares the IP address of the message sender
        ///     against the domain (called the purported responsible domain) of the sender's e-mail address.
        /// </summary>
        /// <remarks>
        ///     The value of this property indicates the likelihood that the current message is spam.
        ///     Valid values are given in the following table..
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Neutral. The verification check was inconclusive.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Pass. The IP address and the purported responsible domain match.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>Fail. The IP address and the purported responsible domain do not match.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>Soft fail. It is possible that the IP address does not belong to the purported responsible
        ///                 domain. A soft fail indicates less confidence in the message's authenticity than a value of
        ///                 Neutral (0x00000001).</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000005</term>
        ///             <description>None. No data could be obtained from the Domain Name System (DNS).</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000006</term>
        ///             <description>Temporary error. There was a transient error (such as the unavailability of DNS) that prevented this value from being computed.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000007</term>
        ///             <description>Permanent error. There was an unrecoverable error that prevented this value from being computed.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.80 PidTagSenderIdStatus Property
        ///     </para>
        /// </remarks>
        public int? SenderIdStatus
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidTagSenderIdStatus);
            }
            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidTagSenderIdStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets a Uniform Resource Identifier (URI) that provides detailed help information for the mailing list from
        ///     which this e-mail message was sent.
        /// </summary>
        /// <remarks>
        ///     This property corresponds to the List-Help header (2) in MIME, which is specified in [RFC2369].
        ///     Conversion between this property and the List-Help header (2) is specified in [MS-OXCMAIL] section 2.1.3.2.15.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.81 PidTagListHelp Property
        ///     </para>
        /// </remarks>
        public string ListHelp
        {
            get
            {
                return this.GetString(Constants.PidTagListHelp);
            }
            set
            {
                this.SetString(Constants.PidTagListHelp, value);
            }
        }

        /// <summary>
        ///     Gets or sets the URI that subscribes a recipient (2) to the message's associated mailing list.
        /// </summary>
        /// <remarks>
        ///     This property corresponds to the List-Subscribe header (2) in MIME, which is specified in [RFC2369].
        ///     Conversion between this property and the List-Subscribe header (2) is specified in [MS-OXCMAIL] section 2.1.3.2.15.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.82 PidTagListSubscribe Property
        ///     </para>
        /// </remarks>
        public string ListSubscribe
        {
            get
            {
                return this.GetString(Constants.PidTagListSubscribe);
            }
            set
            {
                this.SetString(Constants.PidTagListSubscribe, value);
            }
        }

        /// <summary>
        ///     Gets or sets the URI that unsubscribes a recipient (2) from the message's associated mailing list.
        /// </summary>
        /// <remarks>
        ///     This property corresponds to the List-Unsubscribe header (2) in MIME, which is specified in [RFC2369].
        ///     Conversion between this property and the List-Unsubscribe header (2) is specified in [MS-OXCMAIL] section
        ///     2.1.3.2.15.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.83 PidTagListUnsubscribe Property
        ///     </para>
        /// </remarks>
        public string ListUnsubscribe
        {
            get
            {
                return this.GetString(Constants.PidTagListUnsubscribe);
            }
            set
            {
                this.SetString(Constants.PidTagListUnsubscribe, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the message was resent due to the triggering of a delegate rule.
        /// </summary>
        /// <remarks>
        ///     This property is set to TRUE if the message was resent; otherwise, it is set to FALSE.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.84 PidTagDelegatedByRule Property
        ///     </para>
        /// </remarks>
        public bool? DelegatedByRule
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagDelegatedByRule);
            }
            set
            {
                this.SetBoolean(Constants.PidTagDelegatedByRule, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is included in reply or resend messages to designate the message ID of the original
        ///     message..
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.85 PidTagOriginalMessageId Property
        ///     </para>
        /// </remarks>
        public string OriginalMessageId
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalMessageId);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalMessageId, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is included in reply or resend messages to designate the value of the MessageClass
        ///     property from the original message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.1.86 PidTagOriginalMessageClass Property
        ///     </para>
        /// </remarks>
        public string OriginalMessageClass
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalMessageClass);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalMessageClass, value);
            }
        }

        #endregion

        #region Message Status Reports Properties

        /// <summary>
        ///     Gets or sets a Message object class name.
        /// </summary>
        /// <remarks>
        ///     For report messages, the property is set to the value in the form "REPORT.X.&lt;receipt-type&gt;", where X is the
        ///     original message class name,
        ///     such as "IPM.NOTE" for an E-mail object, and &lt;receipt-type&gt; is one of the following receipt types:
        ///     <list>
        ///         <item>
        ///             <description>IPNRN: Read receipt</description>
        ///         </item>
        ///         <item>
        ///             <description>IPNNRN: Non-read receipt</description>
        ///         </item>
        ///         <item>
        ///             <description>DR: Delivery receipt</description>
        ///         </item>
        ///         <item>
        ///             <description>NDR: Non-delivery report</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.1 PidTagMessageClass Property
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
        ///     Gets or sets a value which is set on read receipt/non-read receipt objects or replying/forwarding Message objects
        ///     by using the value of
        ///     the MessageDeliveryTime property from the original message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.2 PidTagOriginalDeliveryTime Property
        ///     </para>
        /// </remarks>
        public DateTime? OriginalDeliveryTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagOriginalDeliveryTime);
            }
            set
            {
                this.SetTime(Constants.PidTagOriginalDeliveryTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set on report messages by using the value of the DisplayTo property from the original
        ///     message, if present.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.3 PidTagOriginalDisplayTo Property
        ///     </para>
        /// </remarks>
        public string OriginalDisplayTo
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalDisplayTo);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalDisplayTo, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set on report messages by using the value of the DisplayCc property
        ///     from the original message, if present.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.4 PidTagOriginalDisplayCc Property
        ///     </para>
        /// </remarks>
        public string OriginalDisplayCc
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalDisplayCc);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalDisplayCc, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set on report messages by using the value of the DisplayBcc property
        ///     from the original message, if present.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.5 PidTagOriginalDisplayBcc Property
        ///     </para>
        /// </remarks>
        public string OriginalDisplayBcc
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalDisplayBcc);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalDisplayBcc, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set on delivery report messages by using the value of the original message sender's
        ///     SenderAddressType property,
        ///     as specified by AddressType field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.6 PidTagOriginalSenderAddressType Property
        ///     </para>
        /// </remarks>
        public string OriginalSenderAddressType
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalSenderAddressType);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalSenderAddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set on delivery report messages to the value of the original message sender's
        ///     SenderEmailAddress property.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.7 PidTagOriginalSenderEmailAddress Property
        ///     </para>
        /// </remarks>
        public string OriginalSenderEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalSenderEmailAddress);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalSenderEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book EntryID that is set on delivery report messages to the value of the SenderEntryId
        ///     property from the original e-mail message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.8 PidTagOriginalSenderEntryId Property
        ///     </para>
        /// </remarks>
        public byte[] OriginalSenderEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagOriginalSenderEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagOriginalSenderEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set on delivery report messages to the value of the original message sender's
        ///     SenderName property.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.9 PidTagOriginalSenderName Property
        ///     </para>
        /// </remarks>
        public string OriginalSenderName
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalSenderName);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalSenderName, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book search key that is set on delivery report messages to the value of the SenderSearchKey
        ///     property of the original e-mail message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.10 PidTagOriginalSenderSearchKey Property
        ///     </para>
        /// </remarks>
        public byte[] OriginalSenderSearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagOriginalSenderSearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagOriginalSenderSearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the address type of the end user who is represented by the original e-mail message sender.
        ///     It is set to the value of the SentRepresentingAddressType property of the original e-mail message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.11 PidTagOriginalSentRepresentingAddressType Property
        ///     </para>
        /// </remarks>
        public string OriginalSentRepresentingAddressType
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalSentRepresentingAddressType);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalSentRepresentingAddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail address of the end user who is represented by the original e-mail message sender.
        ///     It is set to the value of the SentRepresentingEmailAddress property of the original e-mail message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.12 PidTagOriginalSentRepresentingEmailAddress Property
        ///     </para>
        /// </remarks>
        public string OriginalSentRepresentingEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalSentRepresentingEmailAddress);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalSentRepresentingEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book EntryID that contains the entry identifier of the end user who is represented by the
        ///     original message sender.
        ///     It is set to the value of the SentRepresentingEntryId property of the original message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.13 PidTagOriginalSentRepresentingEntryId Property
        ///     </para>
        /// </remarks>
        public byte[] OriginalSentRepresentingEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagOriginalSentRepresentingEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagOriginalSentRepresentingEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name of the end user who is represented by the original e-mail message sender;
        ///     set to the value of the SentRepresentingName property of the original e-mail message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.14 PidTagOriginalSentRepresentingName Property
        ///     </para>
        /// </remarks>
        public string OriginalSentRepresentingName
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalSentRepresentingName);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalSentRepresentingName, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book search key that contains the value of the SearchKey field of the RecipientRow
        ///     structure
        ///     for the end user who is represented by the original message sender.
        ///     It is set to the value of the SentRepresentingSearchKey property of the original message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.15 PidTagOriginalSentRepresentingSearchKey Property
        ///     </para>
        /// </remarks>
        public byte[] OriginalSentRepresentingSearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagOriginalSentRepresentingSearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagOriginalSentRepresentingSearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the subject of the original message and is set to the concatenated values of the SubjectPrefix
        ///     property and the NormalizedSubject property of the original message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.16 PidTagOriginalSubject Property
        ///     </para>
        /// </remarks>
        public string OriginalSubject
        {
            get
            {
                return this.GetString(Constants.PidTagOriginalSubject);
            }
            set
            {
                this.SetString(Constants.PidTagOriginalSubject, value);
            }
        }

        /// <summary>
        ///     Gets or sets the original e-mail message's submission date and time and is set to the value of the ClientSubmitTime
        ///     property.
        ///     The property is used in reports only, and once set, it MUST NOT be changed.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.17 PidTagOriginalSubmitTime Property
        ///     </para>
        /// </remarks>
        public DateTime? OriginalSubmitTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagOriginalSubmitTime);
            }
            set
            {
                this.SetTime(Constants.PidTagOriginalSubmitTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the search key that is used to correlate the original message and the reports about the original
        ///     message.
        ///     The server sets the property on the report message to the value of the SearchKey property of the original e-mail
        ///     message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.18 PidTagParentKey Property
        ///     </para>
        /// </remarks>
        public byte[] ParentKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagParentKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagParentKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is an optional property that can appear on a report message.
        ///     This property contains an address book EntryID, as specified in [MS-OXCDATA] section 2.2.5.2,
        ///     that represents the application that generated the report message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.19 PidTagReportEntryId Property
        ///     </para>
        /// </remarks>
        public byte[] ReportEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagReportEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagReportEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is an optional property that can appear on a report message.
        ///     This property contains the display name for the application that generated the report message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.20 PidTagReportName Property
        ///     </para>
        /// </remarks>
        public string ReportName
        {
            get
            {
                return this.GetString(Constants.PidTagReportName);
            }
            set
            {
                this.SetString(Constants.PidTagReportName, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is an optional property that can appear on a report message.
        ///     This property contains an address book search key, as specified in [MS-OXCDATA] section 2.8.3.2, representing the
        ///     application that generated the report message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.21 PidTagReportSearchKey Property
        ///     </para>
        /// </remarks>
        public byte[] ReportSearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagReportSearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagReportSearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the data that is used to correlate the report and the original message.
        /// </summary>
        /// <remarks>
        ///     The property can be absent if the sender does not request a reply or response to the original e-mail message.
        ///     If the original E-mail object has either the ResponseRequested property set to 0x01 or the ReplyRequested property
        ///     set to 0x01,
        ///     then the property is set on the original E-mail object by using the following format.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.22 PidTagReportTag Property
        ///     </para>
        /// </remarks>
        public byte[] ReportTag
        {
            get
            {
                return this.GetBinary(Constants.PidTagReportTag);
            }
            set
            {
                this.SetBinary(Constants.PidTagReportTag, value);
            }
        }

        /// <summary>
        ///     Gets or sets the optional text for a report message.
        ///     If this property is present, the server sets it to the user-readable text of the report message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.23 PidTagReportText Property
        ///     </para>
        /// </remarks>
        public string ReportText
        {
            get
            {
                return this.GetString(Constants.PidTagReportText);
            }
            set
            {
                this.SetString(Constants.PidTagReportText, value);
            }
        }

        /// <summary>
        ///     Gets or sets the e-mail address of the user to whom a read receipt is directed.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.25 PidTagReadReceiptEmailAddress Property
        ///     </para>
        /// </remarks>
        public string ReceiptEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagReadReceiptEmailAddress);
            }
            set
            {
                this.SetString(Constants.PidTagReadReceiptEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book EntryID, as specified in [MS-OXCDATA] section 2.2.5.2,
        ///     that represents the user to whom a read receipt is directed..
        /// </summary>
        /// <remarks>
        ///     This property is only used and validated if the ReadReceiptRequested property is set to 0x01.
        ///     This property can be absent, in which case, the value of the ReportEntryId property is used as an alternative
        ///     value.
        ///     If neither property is present, the value of the SenderEntryId property is used to identify the user who receives
        ///     the read receipt.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.26 PidTagReadReceiptEntryId Property
        ///     </para>
        /// </remarks>
        public byte[] ReadReceiptEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagReadReceiptEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagReadReceiptEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name for the end user to whom a read receipt is directed.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.27 PidTagReadReceiptName Property
        ///     </para>
        /// </remarks>
        public string ReadReceiptName
        {
            get
            {
                return this.GetString(Constants.PidTagReadReceiptName);
            }
            set
            {
                this.SetString(Constants.PidTagReadReceiptName, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book search key, as specified in [MS-OXCDATA] section 2.8.3.2,
        ///     that represents the user to whom a read receipt is directed.
        /// </summary>
        /// <remarks>
        ///     This property is only used and validated if the ReadReceiptRequested property is set to 0x01.
        ///     The property can be absent, in which case the ReportSearchKey property is used as an
        ///     alternative. If neither property is present, the SenderSearchKey property is used to identify the user who receives
        ///     the read receipt.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.28 PidTagReadReceiptSearchKey Property
        ///     </para>
        /// </remarks>
        public byte[] ReadReceiptSearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagReadReceiptSearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagReadReceiptSearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the delivery time for a report message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.29 PidTagDeliverTime Property
        ///     </para>
        /// </remarks>
        public DateTime? DeliverTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagDeliverTime);
            }
            set
            {
                this.SetTime(Constants.PidTagDeliverTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets a diagnostic code for a non-delivery report. For more details, see [MS-OXCMAIL] section 2.2.3.7.1.3.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.30 PidTagNonDeliveryReportDiagCode Property
        ///     </para>
        /// </remarks>
        public int? NonDeliveryReportDiagCode
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagNonDeliveryReportDiagCode);
            }
            set
            {
                this.SetInteger32(Constants.PidTagNonDeliveryReportDiagCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that provides information on the reason for a non-delivery report, as specified in
        ///     [MS-OXCMAIL] section 2.2.3.7.1.3.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.31 PidTagNonDeliveryReportReasonCode Property
        ///     </para>
        /// </remarks>
        public int? NonDeliveryReportReasonCode
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagNonDeliveryReportReasonCode);
            }
            set
            {
                this.SetInteger32(Constants.PidTagNonDeliveryReportReasonCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value derived from the Status header on a non-delivery report, as specified in [MS-OXCMAIL] section
        ///     2.2.3.7.1.3.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.32 PidTagNonDeliveryReportStatusCode Property
        ///     </para>
        /// </remarks>
        public int? NonDeliveryReportStatusCode
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagNonDeliveryReportStatusCode);
            }
            set
            {
                this.SetInteger32(Constants.PidTagNonDeliveryReportStatusCode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the sent time for a read receipt.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.33 PidTagReceiptTime Property
        ///     </para>
        /// </remarks>
        public DateTime? ReceiptTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagReceiptTime);
            }
            set
            {
                this.SetTime(Constants.PidTagReceiptTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the server that reported delivery status that resulted in a delivery receipt or
        ///     non-delivery report.
        ///     The value of this property corresponds to the value of the Remote-MTA header, as specified in [RFC3464].
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.34 PidTagRemoteMessageTransferAgent Property
        ///     </para>
        /// </remarks>
        public string RemoteMessageTransferAgent
        {
            get
            {
                return this.GetString(Constants.PidTagRemoteMessageTransferAgent);
            }
            set
            {
                this.SetString(Constants.PidTagRemoteMessageTransferAgent, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the name of the server that generated the delivery receipt or non-delivery report.
        ///     The value of this property corresponds to the value of the Reporting-MTA header, as specified in [RFC3464].
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.2.35 PidTagReportingMessageTransferAgent Property
        ///     </para>
        /// </remarks>
        public string ReportingMessageTransferAgent
        {
            get
            {
                return this.GetString(Constants.PidTagReportingMessageTransferAgent);
            }
            set
            {
                this.SetString(Constants.PidTagReportingMessageTransferAgent, value);
            }
        }

        #endregion

        #region E-Mail Submission Properties

        /// <summary>
        ///     Gets or sets the type of a recipient on the message. This property is set on each recipient.
        /// </summary>
        /// <remarks>
        ///     Valid values for this property are as follows.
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
        ///     Additionally, the following flags apply to a resend message. These flags can be combined with the values listed in
        ///     the previous table by using a bitwise OR.
        ///     For details about resending a message, see section 3.2.4.5.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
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
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.1 PidTagRecipientType Property
        ///     </para>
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
        ///     Gets or sets a value when sending a message is deferred, SHOULD be set along with the DeferredSendUnits property
        ///     if the DeferredSendTime property is absent.
        ///     The value is set between 0x00000000 and 0x000003E7 (0 and 999).
        /// </summary>
        /// <remarks>
        ///     The DeferredSendNumber property is used to compute the value of the DeferredSendTime property when the
        ///     DeferredSendTime property is not present.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.2 PidTagDeferredSendNumber Property
        ///     </para>
        /// </remarks>
        public int? DeferredSendNumber
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagDeferredSendNumber);
            }
            set
            {
                this.SetInteger32(Constants.PidTagDeferredSendNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets the unit of time by which the value of the DeferredSendNumber property is multiplied.
        /// </summary>
        /// <remarks>
        ///     If set, the DeferredSendUnits property has one of the values listed in the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Minutes; for example, 60 seconds.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Hours; for example, 60x60 seconds.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Day; for example, 24x60x60 seconds.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>Week; for example, 7x24x60x60 seconds.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.3 PidTagDeferredSendUnits Property
        ///     </para>
        /// </remarks>
        public int? DeferredSendUnits
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagDeferredSendUnits);
            }
            set
            {
                this.SetInteger32(Constants.PidTagDeferredSendUnits, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which can be present if a client would like to defer sending the message after a certain
        ///     amount of time..
        /// </summary>
        /// <remarks>
        ///     If the DeferredSendUnits property and the DeferredSendNumber property are present,
        ///     the value of this property is recomputed by using the following formula and the original value is ignored.
        ///     In this formula, TimeOf(DeferredSendUnits) converts the property into the appropriate multiplier based on its
        ///     value, as specified for the PidTagDeferredSendUnits property.
        ///     DeferredSendTime = ClientSubmitTime + DeferredSendNumber * TimeOf(DeferredSendUnits)
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.4 PidTagDeferredSendTime Property
        ///     </para>
        /// </remarks>
        public DateTime? DeferredSendTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagDeferredSendTime);
            }
            set
            {
                this.SetTime(Constants.PidTagDeferredSendTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is used with the ExpiryUnits property to define the expiry send time.
        /// </summary>
        /// <remarks>
        ///     If this property is present, the value is set between 0x00000000 and 0x000003E7 (0 and 999).
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.5 PidTagExpiryNumber Property
        ///     </para>
        /// </remarks>
        public int? ExpiryNumber
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagExpiryNumber);
            }
            set
            {
                this.SetInteger32(Constants.PidTagExpiryNumber, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is used to describe the unit of time that the value of the ExpiryNumber property
        ///     multiplies.
        /// </summary>
        /// <remarks>
        ///     If set, the following are the valid values of this property.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Minutes; for example, 60 seconds.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Hours; for example, 60x60 seconds.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Days; for example, 24x60x60 seconds.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>Weeks; for example, 7x24x60x60 seconds.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.6 PidTagExpiryUnits Property
        ///     </para>
        /// </remarks>
        public int? ExpiryUnits
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagExpiryUnits);
            }
            set
            {
                this.SetInteger32(Constants.PidTagExpiryUnits, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which can be present when a client requests to receive an expiry event if the message arrives
        ///     late.
        /// </summary>
        /// <remarks>
        ///     If the ExpiryNumber property and the ExpiryUnits property are both present,
        ///     the value of this property is recomputed by the following formula; the original value is ignored.
        ///     PidTagExpiryTime = PidTagClientSubmitTime + PidTagExpiryNumber * TimeOf(PidTagExpiryUnits)
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.7 PidTagExpiryTime Property
        ///     </para>
        /// </remarks>
        public DateTime? ExpiryTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagExpiryTime);
            }
            set
            {
                this.SetTime(Constants.PidTagExpiryTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the original message MUST be deleted after the message is sent.
        /// </summary>
        /// <remarks>
        ///     If the property is not present, the server uses the value 0x00.
        ///     The valid values for this property are specified in the following table.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.8 PidTagDeleteAfterSubmit Property
        ///     </para>
        /// </remarks>
        public bool? DeleteAfterSubmit
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagDeleteAfterSubmit);
            }

            set
            {
                this.SetBoolean(Constants.PidTagDeleteAfterSubmit, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set by the server to the current time (in UTC) when it receives a message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.9 PidTagMessageDeliveryTime Property
        ///     </para>
        /// </remarks>
        public virtual DateTime? MessageDeliveryTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagMessageDeliveryTime);
            }
            set
            {
                this.SetTime(Constants.PidTagMessageDeliveryTime, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that represents the Sent ByCanonicalName folder for the message.
        /// </summary>
        /// <remarks>
        ///     This folder MUST NOT be a search folder.
        ///     The server requires write permission on the folder so that the sent e-mail message can be copied to the Sent
        ///     ByCanonicalName folder.
        ///     If this property is present, a copy of the message is created in the specified folder after the message is sent.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.10 PidTagSentMailSvrEID Property
        ///     </para>
        /// </remarks>
        public virtual byte[] SentMailSvrEID
        {
            get
            {
                return this.GetBinary(Constants.PidTagSentMailSvrEID);
            }
            set
            {
                this.SetBinary(Constants.PidTagSentMailSvrEID, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set by the server to the current time (in UTC) when the e-mail message is submitted.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.11 PidTagClientSubmitTime Property
        ///     </para>
        /// </remarks>
        public virtual DateTime? ClientSubmitTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagClientSubmitTime);
            }
            set
            {
                this.SetTime(Constants.PidTagClientSubmitTime, value);
            }
        }

        #endregion
    }
}
