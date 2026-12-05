namespace DRIT.Mail.Mapi.API
{
    using System.Security.Cryptography;
    using System;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Mapi.Structures.OXCDATA;
    using DRIT.Mail.Mapi.Structures.OXOMSG;
    using DRIT.Mail.Pst.Shared.Encodings;
    using DRIT.Mail.Pst.Shared.Security;
    using DRIT.Mail.Mapi.API.Messages;

    /// <summary>
    ///     Represents an e-mail message (IPM.Note) item, extending <see cref="Message"/> with
    ///     e-mail-specific properties defined in [MS-OXOMSG].
    /// </summary>
    public class EmailMessage  : Message
    {
        private MapiEmailMessage _mapiEmailMessage;

        /// <summary>
        ///     Initialises a new instance of <see cref="EmailMessage"/> backed by the given MAPI email message node.
        /// </summary>
        /// <param name="mapiEmailMessage">The underlying MAPI email message property accessor.</param>
        public EmailMessage(MapiEmailMessage mapiEmailMessage):base(mapiEmailMessage)
        {
            this._mapiEmailMessage = mapiEmailMessage;
        }

        /// <summary>
        ///     Gets a list of Bcc recipient
        ///     display names, separated by semicolons, if an e-mail message has Bcc recipients. Otherwise, this
        ///     property contains an empty string, as specified in [MS-OXCMSG] section 3.2.5.2.
        /// </summary>
        /// <remarks>
        ///     2.2.1.7 PidTagDisplayBcc Property
        /// </remarks>
        public string Bcc
        {
            get
            {
                return this.MapiEmailMessage.DisplayBcc;
            }
        }

        

        /// <summary>
        ///     Gets a list of Cc recipient display names, separated by semicolons, if an e-mail message has Cc recipients.
        ///     Otherwise, this property contains an empty string, as specified in [MS-OXCMSG] section 3.2.5.2.
        /// </summary>
        /// <remarks>
        ///     2.2.1.8 PidTagDisplayCc Property
        /// </remarks>
        public string Cc
        {
            get
            {
                return this.MapiEmailMessage.DisplayCc;
            }
        }

        /// <summary>
        ///     Gets a computed value,
        ///     derived from other conversation-related properties, that identifies a message as belonging to a
        ///     specific conversation. This property is computed by the application, server or client.
        /// </summary>
        /// <remarks>
        ///     2.2.1.2 PidTagConversationId Property
        /// </remarks>
        public string ConversationId
        {
            get
            {
                if (this.MapiEmailMessage.ConversationIndexTracking.HasValue
                    && this.MapiEmailMessage.ConversationIndexTracking.Value)
                {
                    if (this.MapiEmailMessage.ConversationIndex != null)
                    {
                        if (this.MapiEmailMessage.ConversationIndex.Length >= 22
                            && this.MapiEmailMessage.ConversationIndex[0] == 0x01)
                        {
                            var conversationIndex = new PidTagConversationIndex();
                            conversationIndex.Read(this.MapiEmailMessage.ConversationIndex);
                            return conversationIndex.GUID.ToString();
                        }
                    }
                }

                if (this.MapiEmailMessage.ConversationId != null)
                {
                    return this.MapiEmailMessage.ConversationId.ToHexString0x();
                }
                return null;
            }
        }

        internal static string CalculateConversationIdStringFromConversationIndex(bool? conversationIndexTracking,byte[] conversationIndex)
        {
            return BitConverter.ToString(CalculateConversationIdFromConversationIndex(conversationIndexTracking, conversationIndex)).ToLower().Replace("-", "");
        }

        internal static byte[] CalculateConversationIdFromConversationIndex(bool? conversationIndexTracking, byte[] conversationIndex)
        {
            //if (conversationIndexTracking.HasValue
            //        && conversationIndexTracking.Value)
            //{
                if (conversationIndex != null)
                {
                    if (conversationIndex.Length >= 22
                        && conversationIndex[0] == 0x01)
                    {
                        var conversationIndexStructure = new PidTagConversationIndex();
                        conversationIndexStructure.Read(conversationIndex);
                        return conversationIndexStructure.GUID.ToByteArray();
                    }
                }
            //}

            return null;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     The application MUST use up to 255 of the first nonzero characters of the little-endian UTF-16 representation of the PidTagConversationTopic property.
        ///     The application MUST convert the characters to their upper-case forms, always mapping "i" to "I" regardless of the user's locale.
        ///     The application MUST perform an MD5 hash, as specified in [RFC1321], on the characters and use the resulting 16-byte hash as the value of the PidTagConversationId property.
        /// </remarks>
        /// <returns></returns>
        private string CalculateConversationIdFromTopic()
        {
            return CalculateConversationIdStringFromTopic(this.ConversationTopic);
        }

        internal static string CalculateConversationIdStringFromTopic(string topic)
        {
            string first255 = topic;
            if (first255.Length > 255)
            {
                first255 = first255.Substring(0, 255);
            }
            var upperCasedTopic = first255.ToUpper();
            return Md5Hasher.GetMd5HexHash(upperCasedTopic);
        }

        internal static byte[] CalculateConversationIdFromTopic(string topic)
        {
            
            string first255 = topic;
            if (first255.Length > 255)
            {
                first255 = first255.Substring(0, 255);
            }
            var upperCasedTopic = first255.ToUpper();
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] hash = md5.ComputeHash(System.Text.Encoding.ASCII.GetBytes(upperCasedTopic));
            return hash;
        }

        internal static byte[] CalculateConversationId(AbstractMapiItem item)
        {
            bool? conversationIndexTracking = item.GetNullableBoolean(Constants.PidTagConversationIndexTracking);
            byte[] conversationIndex = item.GetBinary(Constants.PidTagConversationIndex);

            //if (conversationIndexTracking.HasValue && conversationIndex!=null && conversationIndex.Length > 0)
            if (conversationIndex != null && conversationIndex.Length > 0)
            {
                return CalculateConversationIdFromConversationIndex(conversationIndexTracking, conversationIndex);
            }
            else
            {
                string conversationTopic = item.GetString(Constants.PidTagConversationTopic);
                if (!String.IsNullOrEmpty(conversationTopic))
                {
                    return CalculateConversationIdFromTopic(conversationTopic);
                }
                else
                {
                    return null;
                }
            }
        }

        internal static string CalculateConversationIdString(AbstractMapiItem item)
        {
            bool? conversationIndexTracking = item.GetNullableBoolean(Constants.PidTagConversationIndexTracking);
            byte[] conversationIndex = item.GetBinary(Constants.PidTagConversationIndex);

            if (conversationIndexTracking.HasValue && conversationIndex.Length > 0)
            {
                return CalculateConversationIdStringFromConversationIndex(conversationIndexTracking, conversationIndex);
            }
            else
            {
                return CalculateConversationIdStringFromTopic(item.GetString(Constants.PidTagConversationTopic));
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
                return this.MapiEmailMessage.ConversationTopic;
            }
        }


        /// <summary>
        ///     Gets or sets the date and time, in UTC, at which the sender prefers the message to be delivered.
        /// </summary>
        /// <remarks>
        ///     Reference 2.2.1.6 PidTagDeferredDeliveryTime Property
        /// </remarks>
        public DateTime? DeferredDeliveryTime
        {
            get
            {
                return this.MapiEmailMessage.DeferredDeliveryTime;
            }

            set
            {
                this.MapiEmailMessage.DeferredDeliveryTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets whether the original message MUST be deleted after the message is sent.
        /// </summary>
        /// <remarks>
        ///     If the property is not present, the server uses the value 0x00.
        ///     <para>
        ///         Reference: MS-OXOMSG 2.2.3.8 PidTagDeleteAfterSubmit Property
        ///     </para>
        /// </remarks>
        public bool? DeleteAfterSubmit
        {
            get
            {
                return this.MapiEmailMessage.DeleteAfterSubmit;
            }

            set
            {
                this.MapiEmailMessage.DeleteAfterSubmit = value;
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
                return this.MapiEmailMessage.ExpiryTime;
            }
            //TODO Calculation
            set
            {
                this.MapiEmailMessage.ExpiryTime = value;
            }
        }

        private MapiEmailMessageOriginalSenderRecipient _originalSender;

        /// <summary>
        /// Gets or sets the original sender value.
        /// </summary>
        public IRecipient OriginalSender
        {
            get
            {
                if (this._originalSender == null)
                {
                    this._originalSender = new MapiEmailMessageOriginalSenderRecipient(this.MapiEmailMessage);
                }

                return this._originalSender;
            }
        }

        private MapiEmailMessageOriginalSentRepresentingRecipient _originalSentRepresenting;

        /// <summary>
        /// Gets or sets the original sent representing value.
        /// </summary>
        public IRecipient OriginalSentRepresenting
        {
            get
            {
                if (this._originalSentRepresenting == null)
                {
                    this._originalSentRepresenting = new MapiEmailMessageOriginalSentRepresentingRecipient(this.MapiEmailMessage);
                }

                return this._originalSentRepresenting;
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
                return this.MapiEmailMessage.OriginatorDeliveryReportRequested;
            }

            set
            {
                this.MapiEmailMessage.OriginatorDeliveryReportRequested = value;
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
                return this.MapiEmailMessage.ReadReceiptRequested;
            }

            set
            {
                this.MapiEmailMessage.ReadReceiptRequested = value;
            }
        }

        private MapiEmailMessageReceivedByRecipient _receivedBy;

        /// <summary>
        /// Receives messages from the specified source.
        /// </summary>
        public IRecipient ReceivedBy
        {
            get
            {
                if (this._receivedBy == null)
                {
                    this._receivedBy = new MapiEmailMessageReceivedByRecipient(this.MapiEmailMessage);
                }

                return this._receivedBy;
            }
        }

        /// <summary>
        /// Sets the received by.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="emailAddress">The email address used by the operation.</param>
        public void SetReceivedBy(string name, string emailAddress)
        {
            this.ReceivedBy.AddressType = "SMTP";
            this.ReceivedBy.DisplayName = name;
            this.ReceivedBy.EmailAddress = emailAddress;
            //TODO Entry Id, Search key
        }

        private MapiEmailMessageReceivedRepresentingRecipient _receivedRepresenting;

        /// <summary>
        /// Receives messages from the specified source.
        /// </summary>
        public IRecipient ReceivedRepresenting
        {
            get
            {
                if (this._receivedRepresenting == null)
                {
                    this._receivedRepresenting = new MapiEmailMessageReceivedRepresentingRecipient(this.MapiEmailMessage);
                }

                return this._receivedRepresenting;
            }
        }

        /// <summary>
        /// Sets the received representing.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="emailAddress">The email address used by the operation.</param>
        public void SetReceivedRepresenting(string name, string emailAddress)
        {
            this.ReceivedRepresenting.AddressType = "SMTP";
            this.ReceivedRepresenting.DisplayName = name;
            this.ReceivedRepresenting.EmailAddress = emailAddress;
            //TODO Entry Id, Search key
        }

        private AddressBookEntryId _receivedOnBehalfOfEntryId;

        /// <summary>
        ///     Gets an address book EntryID that contains the e-mail message receiver of the E-mail object.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.38 PidTagReceivedByEntryId Property
        /// </remarks>
        public AddressBookEntryId ReceivedOnBehalfOfEntryID
        {
            get
            {
                if (this._receivedOnBehalfOfEntryId == null)
                {
                    this._receivedOnBehalfOfEntryId = new AddressBookEntryId();

                    var value = this.MapiEmailMessage.ReceivedRepresentingEntryId;
                    if (value != null)
                    {
                        this._receivedOnBehalfOfEntryId.Read(value);
                    }
                    
                }

                return this._receivedOnBehalfOfEntryId;
            }
        }

        /// <summary>
        ///     Gets the display name for the end user represented by the receiving mailbox owner, as specified by the
        ///     DisplayName field of the RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.26 PidTagReceivedRepresentingName Property
        /// </remarks>
        public string ReceivedOnBehalfOfName
        {
            get
            {
                return this.MapiEmailMessage.ReceivedRepresentingName;
            }
        }

        /// <summary>
        ///     Gets a value indicating whether this message has been forwarded.
        /// </summary>
        /// <remarks>
        ///     Derived from the PidTagLastVerbExecuted property: returns <see langword="true"/> when bit 0x8 is set.
        /// </remarks>
        public bool HasForwarded
        {
            get
            {
                return (this.MapiEmailMessage.LastVerbExecuted & 0x8) > 0;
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
        public virtual DateTime? ReceivedTime
        {
            get
            {
                return this.MapiEmailMessage.MessageDeliveryTime;
            }
        }

        /// <summary>
        ///     Gets whether adding additional or different recipients (1), when forwarding the message, is prohibited for
        ///     the e-mail message.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.42 PidTagRecipientReassignmentProhibited Property
        /// </remarks>
        public bool? RecipientReassignmentProhibited
        {
            get
            {
                return this.MapiEmailMessage.RecipientReassignmentProhibited;
            }
             
            set
            {
                this.MapiEmailMessage.RecipientReassignmentProhibited = value;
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
                return this.MapiEmailMessage.ReplyRecipientNames;
            }
        }

        
        private MapiEmailMessageSenderRecipient _sender;

        /// <summary>
        /// Gets or sets the sender value.
        /// </summary>
        public IRecipient Sender
        {
            get
            {
                if (this._sender == null)
                {
                    this._sender = new MapiEmailMessageSenderRecipient(this.MapiEmailMessage);
                }

                return this._sender;
            }
        }

        private MapiEmailMessageSentRepresentingRecipient _sentRepresenting;

        /// <summary>
        /// Gets or sets the sent representing value.
        /// </summary>
        public IRecipient SentRepresenting
        {
            get
            {
                if (this._sentRepresenting == null)
                {
                    this._sentRepresenting = new MapiEmailMessageSentRepresentingRecipient(this.MapiEmailMessage);
                }

                return this._sentRepresenting;
            }
        }

        /// <summary>
        ///     Gets or sets the sender's assessment of the sensitivity of the Message object.      
        /// </summary>
        /// <remarks>     
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.13 PidTagSensitivity Property
        ///     </para>
        /// </remarks>
        public override Sensitivity? Sensitivity
        {
            get
            {
                return base.Sensitivity;
            }

            set
            {
                base.Sensitivity = value;

                if (!value.HasValue)
                {
                    this.RecipientReassignmentProhibited = null;
                    return;
                }

                if (value.Value == Messages.Sensitivity.Normal
                    || value.Value == Messages.Sensitivity.Confidential)
                {
                    this.RecipientReassignmentProhibited = false;
                }
                else
                {
                    this.RecipientReassignmentProhibited = true;
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object has replied.
        /// </summary>
        public bool HasReplied
        {
            get
            {
                return (this.MapiEmailMessage.LastVerbExecuted & 0x4) > 0;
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
        public virtual DateTime? SentOn
        {
            get
            {
                return this.MapiEmailMessage.ClientSubmitTime;
            }
        }


        


        /// <summary>
        ///     Gets a list of the primary
        ///     recipient display names, separated by semicolons, if an e-mail message has primary recipients.
        ///     Otherwise, this property contains an empty string.
        /// </summary>
        /// <remarks>
        ///     2.2.1.9 PidTagDisplayTo Property
        /// </remarks>
        public string To
        {
            get
            {
                return this.MapiEmailMessage.DisplayTo;
            }
        }

        /// <summary>
        /// Gets or sets the voting response value.
        /// </summary>
        public string VotingResponse
        {
            get
            {
                return this.MapiEmailMessage.VerbResponse;
            }

        }

        /// <summary>
        /// Gets or sets the mapi email message value.
        /// </summary>
        public MapiEmailMessage MapiEmailMessage
        {
            get { return _mapiEmailMessage; }
        }
    }
}
