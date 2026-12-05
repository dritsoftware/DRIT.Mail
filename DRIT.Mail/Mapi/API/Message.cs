using System.IO;
using DRIT.Mail.Mapi.Structures.OXCDATA;

namespace DRIT.Mail.Mapi.API
{
    using System;
    using System.Globalization;
    using System.Text;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.Algorithms;
    using DRIT.Mail.Mapi.API.Messages;
    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Extensions;
    using DRIT.Mail.Pst.Shared.IO;

    /// <summary>
    ///     Base class for all MAPI item types (email messages, appointments, contacts, tasks).
    ///     Provides access to common MAPI properties defined in [MS-OXCMSG].
    /// </summary>
    public class Message
    {
        private MapiMessage _mapiMessage;

        
        /// <summary>
        ///     Initialises a new instance of <see cref="Message"/> backed by the given MAPI message node.
        /// </summary>
        /// <param name="mapiMessage">The underlying MAPI message property accessor.</param>
        public Message(MapiMessage mapiMessage)
        {
            this._mapiMessage = mapiMessage;
        }

        /// <summary>
        ///     Creates a new <see cref="Message"/> wrapping the given MAPI message node.
        /// </summary>
        /// <param name="mapiMessage">The underlying MAPI message property accessor.</param>
        /// <returns>A new <see cref="Message"/> instance.</returns>
        public static Message Create(MapiMessage mapiMessage)
        {
            var message = new Message(mapiMessage);
            
            return message;
        }

        /// <summary>
        /// Sets the default values.
        /// </summary>
        protected virtual void SetDefaultValues()
        {
            this._mapiMessage.AlternateRecipientAllowed = true;
            this.Importance = Messages.Importance.Normal;
            this._mapiMessage.SetBoolean(Constants.PidTagOriginatorDeliveryReportRequested, false);
            this.Priority = Messages.Priority.Normal;
            this._mapiMessage.SetBoolean(Constants.PidTagReadReceiptRequested, false);
            this.Sensitivity = Messages.Sensitivity.Normal;
            this._mapiMessage.SetTime(Constants.PidTagClientSubmitTime, DateTime.Now);
            //TODO PidTagConversationIndex
            


            this.SentRepresentingSearchKey = "UNKNOWN:UNKNOWN";
            var sentRepresentingEntry = new OneOffRecipientEntryId();
            sentRepresentingEntry.AddressType = "UNKNOWN";
            sentRepresentingEntry.DisplayName = "Unknown";
            sentRepresentingEntry.EmailAddress = "Unknown";
            sentRepresentingEntry.Flags = 0;
            sentRepresentingEntry.Flags2 = 0;
            sentRepresentingEntry.ProviderUID = new Guid("a41f2b81-a3be-1910-9d6e-00dd010f5402");

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                sentRepresentingEntry.Write(writer);

                this._mapiMessage.SentRepresentingEntryId = stream.ToArray();
            }

            this._mapiMessage.SentRepresentingName = "Unknown";
            this._mapiMessage.SentRepresentingAddressType = "UNKNOWN";
            this._mapiMessage.SentRepresentingEmailAddress = "Unknown";

            var senderEntry = new OneOffRecipientEntryId();
            senderEntry.AddressType = "UNKNOWN";
            senderEntry.DisplayName = "Unknown";
            senderEntry.EmailAddress = "Unknown";
            senderEntry.Flags = 0;
            senderEntry.Flags2 = 0;
            senderEntry.ProviderUID = new Guid("a41f2b81-a3be-1910-9d6e-00dd010f5402");

            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                senderEntry.Write(writer);

                this._mapiMessage.SenderEntryId = stream.ToArray();
            }

            this._mapiMessage.SenderName = "Unknown";
            this._mapiMessage.SenderAddressType = "UNKNOWN";
            this._mapiMessage.SenderEmailAddress = "Unknown";

            this._mapiMessage.SetBoolean(Constants.PidTagDeleteAfterSubmit, false);
            this._mapiMessage.SetTime(Constants.PidTagMessageDeliveryTime, DateTime.Now);
            this._mapiMessage.MessageFlags = 1;
            this._mapiMessage.InternetCodepage = 28591;
            this._mapiMessage.MessageLocaleId = 1033;

            this._mapiMessage.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderSet, false);
            this._mapiMessage.SetTime(PropertySetIdentifier.Common, Constants.PidLidValidFlagStringProof, DateTime.Now);

            this._mapiMessage.CurrentVersion = 147157;
            this._mapiMessage.CurrentVersionName = "14.0";
            this._mapiMessage.Private = false;
            this._mapiMessage.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidReminderDelta, 0);
            this._mapiMessage.AgingDontAgeMe = false;
            this._mapiMessage.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidTaskMode, 0);
        }

        /// <summary>
        ///     Gets or sets whether the sender permits the message to be autoforwarded.      
        /// </summary>
        /// <remarks>
        ///     This property is set to True if autoforwarding is allowed.
        ///     <para>
        ///         Reference: 
        ///             MS-OXCMSG 2.2.1.36 PidTagAlternateRecipientAllowed Property
        ///             Outlook 2013 > Outlook 2013 developer reference > MailItem.AlternateRecipientAllowed Property 
        ///     </para>
        /// </remarks>
        public bool? AlternateRecipientAllowed
        {
            get
            {
                return this._mapiMessage.AlternateRecipientAllowed;
            }

            set
            {
                this._mapiMessage.AlternateRecipientAllowed = value;
            }
        }

        /// <summary>
        ///     Gets or sets whether this message has been automatically generated or automatically forwarded.      
        /// </summary>
        /// <remarks>
        ///     If this property is unset, a default value of 0x00 is assumed.
        ///     <para>
        ///         Reference: 
        ///             MS-OXCMSG 2.2.1.20 PidTagAutoForwarded Property
        ///             Outlook 2013 > Outlook 2013 developer reference > MailItem.AutoForwarded Property
        ///     </para>
        /// </remarks>
        public bool? AutoForwarded
        {
            get
            {
                return this._mapiMessage.AutoForwarded;
            }

            set
            {
                this._mapiMessage.AutoForwarded = value;
            }
        }

        //TODO AutoResolvedWinner?

        /// <summary>
        ///     Get or sets unformatted text, which is the text/plain MIME format as specified in [RFC1521] section 7.1.2.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.56.1 PidTagBody Property
        /// </remarks>
        public string Body
        {
            get
            {
                return this._mapiMessage.Body;
            }

            set
            {
                this._mapiMessage.Body = value;
            }
        }

        private BodyFormat _bodyFormat;
        /// <summary>
        ///     Get or sets the best available format for storing the message body.
        /// </summary>
        /// <remarks>
        ///     The value of this property is limited to one of the property values shown in the following table.
        ///     <para>    
        ///         Reference: 2.2.1.56.2 PidTagNativeBody Property
        ///     </para>
        /// </remarks>
        public BodyFormat BodyFormat
        {
            get
            {
                if (this._bodyFormat ==null)
                {
                    this._bodyFormat = new BodyFormat(this._mapiMessage);
                }
                return this._bodyFormat;
            }   
        }

        /// <summary>
        /// Gets or sets the body as RTF (stored compressed, in PidTagRtfCompressed); null or an empty string removes it.
        /// </summary>
        /// <exception cref="ArgumentException">The value has a character that is not in ISO-8859-1 (RTF writes it as an escape).</exception>
        public String BodyRtf
        {
            get
            {
                byte[] rtfCompressedBytes = this._mapiMessage.RtfCompressed;

                if (rtfCompressedBytes == null || rtfCompressedBytes.Length == 0)
                {
                    return null;
                }

                // RTF is 7-bit text, but a byte above 127 (from a message that was not made by Outlook) is kept as it is.
                var rtfBytes = CLZF.DecompressRTF(rtfCompressedBytes);
                return RtfEncoding.GetString(rtfBytes);
            }

            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this._mapiMessage.RtfCompressed = null;
                    return;
                }

                foreach (var character in value)
                {
                    if (character > 0xFF)
                    {
                        throw new ArgumentException("RTF is 7-bit text: a character beyond ISO-8859-1 has to be written as an escape (backslash, u and the number).", nameof(value));
                    }
                }

                this._mapiMessage.RtfCompressed = CLZF.CompressRTF(RtfEncoding.GetBytes(value));
            }
        }

        private static readonly Encoding RtfEncoding = Encoding.GetEncoding("iso-8859-1");

        /// <summary>
        ///     Gets or sets the array of text labels assigned to this Message object.
        /// </summary>
        /// <remarks>     
        ///     Reference: MS-OXCMSG 2.2.1.22 PidLidCategories Property
        /// </remarks> 
        public string[] Categories
        {
            get
            {
                return this._mapiMessage.Categories;
            }

            set
            {
                this._mapiMessage.Categories = value;
            }
        }

        /// <summary>
        ///     Gets or sets the logical item type of this message, derived from <see cref="MessageClass"/>.
        /// </summary>
        /// <seealso cref="MessageClass"/>
        public Class? Class
        {
            get
            {
                return ClassConverter.ConvertFromClass(this.MessageClass);
            }

            set
            {
                this.MessageClass = ClassConverter.ConvertToClass(value);
            }
        }
        


        /// <summary>
        ///     Gets the code page used to encode the non-Unicode string properties on this Message object.
        /// </summary>
        /// <remarks>
        ///     The Folder object code page is used if this property is set to 0x0000.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.4 PidTagMessageCodepage Property
        ///     </para>
        /// </remarks>
        public int? Codepage
        {
            get
            {
                return this._mapiMessage.MessageCodepage;
            }

            set
            {
                this._mapiMessage.MessageCodepage = value;
            }
        }

        /// <summary>
        ///     Gets or sets the list of company names associated with this message.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG PidLidCompanies Property
        /// </remarks>
        public string[] Companies
        {
            get
            {
                return this._mapiMessage.Companies;
            }

            set
            {
                this._mapiMessage.Companies = value;
            }
        }

        /// <summary>
        ///     Gets or sets the time that the object was created in Coordinated Universal Time (UTC). 
        /// </summary>
        /// <remarks>
        ///     This property is read-only for clients.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.4 PidTagCreationTime Property
        ///     </para>
        /// </remarks>
        public DateTime? CreationTime
        {
            get
            {
                return this._mapiMessage.CreationTime;
            }

            private set
            {
                this._mapiMessage.CreationTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets the locale culture information for the message, derived from <see cref="LocaleId"/>.
        /// </summary>
        public CultureInfo CultureInfo
        {
            get
            {
                if (!this.LocaleId.HasValue)
                {
                    return null;
                }

                return new CultureInfo(this.LocaleId.Value);
            }

            set
            {
                this.LocaleId = value.LCID;
            }
        }

        /// <summary>
        ///     Gets or sets the text encoding for the non-Unicode string properties, derived from <see cref="Codepage"/>.
        /// </summary>
        public Encoding Encoding
        {
            get
            {
                return TextEncodings.Get(this.Codepage.Value);
            }

            set
            {
                this.Codepage = value.CodePage;
            }
        }

        /// <summary>
        ///     Gets a a unique binary-comparable identifier for a specific object.
        /// </summary>
        /// <remarks>
        ///     Whenever a copy of an object is created, the server generates a new identifier for the copied object. 
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.8 PidTagRecordKey Property
        ///     </para>
        /// </remarks>
        public string EntryID
        {
            get
            {
                return new Guid(this._mapiMessage.RecordKey).ToString();
            }
        }

        private MessageFlags _messageFlags;

        /// <summary>
        ///     Gets a strongly typed view of the message status flags (PidTagMessageFlags).
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.6 PidTagMessageFlags Property
        /// </remarks>
        public MessageFlags Flags
        {
            get
            {
                if (this._messageFlags == null)
                {
                    this._messageFlags = new MessageFlags(this._mapiMessage);
                }

                return this._messageFlags;
            }
        }

        /// <summary>
        ///     Gets or sets the HTML body of the message.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.56.3 PidTagBodyHtml Property
        /// </remarks>
        public String HtmlBody
        {
            get
            {
                return this._mapiMessage.BodyHtml;
            }

            set
            {
                this._mapiMessage.BodyHtml = value;
            }
        }

        /// <summary>
        ///     Gets or sets the level of importance assigned by the end user to the Message object.      
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.11 PidTagImportance Property
        ///     </para>
        /// </remarks>
        public Importance? Importance
        {
            get
            {
                var value = this._mapiMessage.Importance;
                return value.HasValue ? (Importance?)(Importance)value.Value : null;
            }

            set
            {
                this._mapiMessage.Importance = value.HasValue ? (int?)(int)value.Value : null;
            }
        }

        /// <summary>
        ///     Gets or sets the code page used for the Body property or the BodyHtml property.     
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.56.6 PidTagInternetCodepage Property
        /// </remarks>
        public int? InternetCodepage
        {
            get
            {
                return this._mapiMessage.InternetCodepage;
            }

            set
            {
                this._mapiMessage.InternetCodepage = value;
            }
        }

        /// <summary>
        ///     Gets or sets the time of the last modification to the object in UTC.
        /// </summary>
        /// <remarks>
        ///     This property is read-only for clients.
        ///     <para>
        ///         Reference: MS-OXCPRPT 2.2.1.6 PidTagLastModificationTime Property
        ///     </para>
        /// </remarks>
        public DateTime? LastModificationTime
        {
            get
            {
                return this._mapiMessage.LastModificationTime;
            }

            set
            {
                this._mapiMessage.LastModificationTime = value;
            }
        }

        /// <summary>
        ///     Gets or sets the language code identifier (LCID) of the end-user who created this message. For 
        ///     more details see [MS-LCID].
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.5 PidTagMessageLocaleId Property
        /// </remarks>
        public int? LocaleId
        {
            get
            {
                return this._mapiMessage.MessageLocaleId;
            }

            set
            {
                this._mapiMessage.MessageLocaleId = value;
            }
        }

        /// <summary>
        ///     Gets or sets the message class string that identifies the type of the message object
        ///     (e.g. <c>IPM.Note</c>, <c>IPM.Appointment</c>).
        /// </summary>
        /// <remarks>
        ///     Must be 1–256 ASCII characters in the range 0x20–0x7F, and must not end with a period.
        ///     Reference: MS-OXCMSG 2.2.1.3 PidTagMessageClass Property
        /// </remarks>
        /// <exception cref="ArgumentException">Thrown when the value is empty, longer than 256 characters, contains non-ASCII characters, or ends with a period.</exception>
        public string MessageClass
        {
            get
            {
                return this._mapiMessage.MessageClass;
            }

            internal set
            {
                if (string.IsNullOrEmpty(value) || value.Length > 256)
                {
                    throw new ArgumentException("MessageClass length must be greater than zero and less than 256 characters.");
                }

                for (int i = 0; i < value.Length; i++)
                {
                    if (value[i] < 0x20 || value[i] > 0x7F)
                    {
                        throw new ArgumentException("MessageClass MUST be from the ASCII characters 0x20 through 0x7F.");
                    }
                }

                if (value[value.Length - 1] == 0x2E)
                {
                    throw new ArgumentException("MessageClass MUST not end with a period.");
                }

                this._mapiMessage.MessageClass = value;
            }
        }

        /// <summary>
        ///     Gets or sets the mileage information that is associated with an item.
        /// </summary>
        /// <remarks>
        ///     Reference: Outlook 2013 MAPI Reference > Reference > Properties > PidLidMileage Canonical Property
        /// </remarks>
        public string Mileage
        {
            get
            {
                return this._mapiMessage.Mileage;
            }

            set
            {
                this._mapiMessage.Mileage = value;
            }
        }

        /// <summary>
        ///     Gets or sets whether the message is to be automatically archived.      
        /// </summary>
        /// <remarks>
        ///     This property is set to True if the message will not be automatically archived; otherwise, False.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.33 PidLidAgingDontAgeMe Property
        ///     </para>
        /// </remarks>
        public bool? NoAging
        {
            get
            {
                return this._mapiMessage.AgingDontAgeMe;
            }

            set
            {
                this._mapiMessage.AgingDontAgeMe = value;
            }
        }

        // Move to class keep only important ones
        #region Message Status

        /// <summary>
        ///     This is a conflict resolve message as specified in [MS-OXCFXICS] section 3.1.5.6.2.1. 
        ///     This is a read-only value for the client.
        /// </summary>
        /// <returns></returns>
        public bool IsConflict
        {
            get
            {
                return (this._mapiMessage.MessageStatus & 0x00000800) != 0;
            }

            set
            {
                this.SetMessageStatusValue(value, 0x00000800);
            }
        }

        /// <summary>
        ///     The message has been marked for downloading from the remote message store to the local client.
        /// </summary>
        /// <returns></returns>
        public bool MarkForDownload
        {
            get
            {
                return (this._mapiMessage.MessageStatus & 0x1000) != 0;
            }

            set
            {
                this.SetMessageStatusValue(value, 0x1000);
            }
        }

        /// <summary>
        ///     The message has been marked for deletion at the remote message store without downloading to the local client.
        /// </summary>
        /// <returns></returns>
        public bool IsRemoteDeletionMarked
        {
            get
            {
                return (this._mapiMessage.MessageStatus & 0x2000) != 0;
            }

            set
            {
                this.SetMessageStatusValue(value, 0x2000);
            }
        }

        private void SetMessageStatusValue(bool value, int flag)
        {
            if (value)
            {
                this._mapiMessage.MessageStatus |= flag;
            }
            else
            {
                this._mapiMessage.MessageStatus &= ~flag;
            }
        }
        #endregion

        //TODO Subject logic

        

        /// <summary>
        ///     Gets or sets the client's request for the priority at which the message is to be sent by the messaging system.      
        /// </summary>
        /// <remarks>     
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.12 PidTagPriority Property
        ///     </para>
        /// </remarks>
        public Priority? Priority
        {
            get
            {
                var value = this._mapiMessage.Priority;
                return value.HasValue ? (Priority?)unchecked((Priority)(uint)value.Value) : null;
            }

            set
            {
                this._mapiMessage.Priority = value.HasValue ? (int?)unchecked((int)(uint)value.Value) : null;
            }
        }

        /// <summary>
        ///     Gets or sets a value which is set to True if the end user wants this Message object to be hidden from other users who have access to the Message object.
        /// </summary>
        /// <remarks>     
        ///     Reference: MS-OXCMSG 2.2.1.15 PidLidPrivate Property
        /// </remarks>
        public bool? Private
        {
            get
            {
                return this._mapiMessage.Private;
            }

            set
            {
                this._mapiMessage.Private = value;
            }
        }

        private Reminder _reminder;

        /// <summary>
        ///     Gets the reminder settings for this message.
        /// </summary>
        public Reminder Reminder
        {
            get
            {
                if (this._reminder == null)
                {
                    this._reminder = new Reminder(new MapiReminder(this._mapiMessage.MapiPropertyReader,this._mapiMessage.MapiPropertyWriter));
                }

                return this._reminder;
            }
        }

        /// <summary>
        ///     Gets or sets the the date when the Message expires.
        /// </summary>
        public DateTime? RetentionExpirationDate
        {
            get
            {
                return this._mapiMessage.RetentionDate;
            }

            set
            {
                this._mapiMessage.RetentionDate = value;
            }
        }

        /// <summary>
        ///     Sets the sender address, using <paramref name="emailAddress"/> as both the display name and address.
        /// </summary>
        /// <param name="emailAddress">The sender's SMTP e-mail address.</param>
        public void SetSender(string emailAddress)
        {
            this.SetSender(emailAddress,emailAddress);
        }

        /// <summary>
        ///     Sets the sender display name and address.
        /// </summary>
        /// <param name="name">The display name of the sender.</param>
        /// <param name="emailAddress">The SMTP e-mail address of the sender.</param>
        public void SetSender(string name, string emailAddress)
        {
            this._mapiMessage.SenderAddressType = "SMTP";
            this._mapiMessage.SenderName = name;
            this._mapiMessage.SenderEmailAddress = emailAddress;

            //TODO Entry Id, Search key
        }

        /// <summary>
        ///     Sets the sent-representing display name and address (the on-behalf-of user).
        /// </summary>
        /// <param name="name">The display name of the on-behalf-of user.</param>
        /// <param name="emailAddress">The SMTP e-mail address of the on-behalf-of user.</param>
        public void SetSentRepresenting(string name, string emailAddress)
        {
            this._mapiMessage.SentRepresentingAddressType = "SMTP";
            this._mapiMessage.SentRepresentingName = name;
            this._mapiMessage.SentRepresentingEmailAddress = emailAddress;

            //TODO Entry Id, Search key
        }

        internal OneOffRecipientEntryId SenderEntry
        {
            get
            {
                var value = this._mapiMessage.SenderEntryId;

                var result = new OneOffRecipientEntryId();
                if (value != null)
                {
                    result.Read(value);
                }
                return result;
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
        public virtual Sensitivity? Sensitivity
        {
            get
            {
                if (!this._mapiMessage.Sensitivity.HasValue)
                {
                    return null;
                }
                return (Sensitivity)this._mapiMessage.Sensitivity;
            }

            set
            {
                if (!value.HasValue)
                {
                    this._mapiMessage.Sensitivity = null;
                    return;
                }
                this._mapiMessage.Sensitivity = (int)value.Value;
            }
        }

        internal OneOffRecipientEntryId SentRepresentingEntry
        {
            get
            {
                var value = this._mapiMessage.SentRepresentingEntryId;

                var result = new OneOffRecipientEntryId();
                if (value != null)
                {
                    result.Read(value);
                }
                return result;
            }
        }

        internal string SentRepresentingSearchKey
        {
            get
            {
                var key = this._mapiMessage.SentRepresentingSearchKey;
                if (key == null)
                {
                    return null;
                }
                return key.ReadNullTerminatedASCIIString();
            }

            set
            {
                var bytes = Encoding.ASCII.GetBytes(value);
                var valueToSet = bytes.Merge(new byte[] {0});
                this._mapiMessage.SentRepresentingSearchKey = valueToSet;
            }
        }
        /// <summary>
        ///     Gets or sets the size in bytes consumed by the Message object on the server.
        /// </summary>
        /// <remarks>
        ///     This property is read-only for the client.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.7 PidTagMessageSize Property
        ///     </para>
        /// </remarks>
        public int? Size
        {
            get
            {
                return this._mapiMessage.MessageSize;
            }

            internal set
            {
                this._mapiMessage.MessageSize = value;
            }
        }

        /// <summary>
        ///     Gets or sets the subject of the message, stripping any control-character prefix bytes
        ///     that encode the subject prefix (e.g. "RE:").
        /// </summary>
        /// <remarks>
        ///     The getter delegates to <see cref="MapiMessage.Subject"/>, which strips
        ///     the MAPI control-code prefix. The setter writes the prefix so that
        ///     MSG files produced by DRIT.Mail match the Outlook encoding.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.46 PidTagSubject Property
        ///     </para>
        /// </remarks>
        public string Subject
        {
            get
            {
                return this._mapiMessage.Subject;
            }

            set
            {
                if (value == null)
                {
                    // No subject: nothing of it is stored.
                    this._mapiMessage.SetString(Constants.PidTagSubject, null);
                    this._mapiMessage.SetString(Constants.PidTagConversationTopic, null);
                    this._mapiMessage.NormalizedSubject = null;
                    return;
                }

                var bytes = Encoding.Unicode.GetBytes(value);
                var controlCodes = new byte[] {0x01, 0x00,0x01,0x00};
                var valueToSet = controlCodes.Merge(bytes);
                this._mapiMessage.SetValue(Constants.PidTagSubject,PropertyType.PtypString,valueToSet);

                this._mapiMessage.SetString(Constants.PidTagConversationTopic,value);
                this._mapiMessage.NormalizedSubject = value;
            }
        }

        /// <summary>
        ///     Gets a typed, case-insensitive collection of the Internet message headers
        ///     parsed from the message's transport headers
        ///     (<c>PidTagTransportMessageHeaders</c>).
        /// </summary>
        /// <remarks>
        ///     The collection is lazily parsed on first access. Mutating the collection
        ///     (adding, removing, or changing a header value) rebuilds the header block and
        ///     writes it back to the underlying MAPI property. RFC 2047 encoded words are
        ///     preserved in <see cref="MailHeader.Value"/> and exposed decoded through
        ///     <see cref="MailHeader.DecodedValue"/>.
        /// </remarks>
        public MailHeaderCollection Headers
        {
            get
            {
                return this._mapiMessage.Headers;
            }
        }
        /// <summary>
        ///     Gets a value indicating whether this message has not yet been read.
        /// </summary>
        public bool UnRead
        {
            get
            {
                return !this.Flags.IsRead;
            }
        }

        /// <summary>
        ///     Gets or sets the flags that specify which standard operations should be suppressed
        ///     for this message as it passes through the server.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG PidLidSideEffects Property
        /// </remarks>
        public SideEffects? SideEffects
        {
            get
            {
                if (!this._mapiMessage.SideEffects.HasValue)
                {
                    return null;
                }

                return (SideEffects)this._mapiMessage.SideEffects;
            }

            set
            {
                if (value == null)
                {
                    this._mapiMessage.SideEffects = null;
                    return;
                }

                this._mapiMessage.SideEffects = (int)value.Value;
            }
        }

        /// <summary>
        ///     Stamps <see cref="CreationTime"/> (if not already set) and updates <see cref="LastModificationTime"/> to the current UTC time.
        /// </summary>
        public virtual void Save()
        {
            if (!this.CreationTime.HasValue)
            {
                this.CreationTime = DateTime.Now;
            }
            this.LastModificationTime = DateTime.Now;
        }
    }
}
