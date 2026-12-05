namespace DRIT.Mail.Mapi
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.Shared.Linq;

    /// <summary>
    ///     Represents a Message Object which is representation of end-users' data that store properties and are persisted in a 
    ///     folder hierarchy within a message store.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXCMSG Message and Attachment Object Protocol
    /// </remarks>
    public class MapiMessage : AbstractMapiItem
    {
        private IList<MapiAttachment> attachments;

        private IList<IMapiRecipient> recipients;

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMessage"/> class.
        /// </summary>
        public MapiMessage()
            : this(new StubMapiPropertyReaderWriter())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMessage"/> class.
        /// </summary>
        /// <param name="mapiPropertyReaderWriter">The mapi property reader writer used by the operation.</param>
        internal MapiMessage(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : this(mapiPropertyReaderWriter, mapiPropertyReaderWriter)
        {
            //this._readerWriter = mapiPropertyReaderWriter;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMessage"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">
        /// The mapi property reader.
        /// </param>
        /// <param name="mapiPropertyWriter">
        /// The mapi property writer.
        /// </param>
        internal MapiMessage(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
            this.attachments = new List<MapiAttachment>();
            this.recipients = new List<IMapiRecipient>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiMessage"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        /// <param name="mapiPropertyWriter">The mapi property writer used by the operation.</param>
        /// <param name="attachments">Specifies the attachments value.</param>
        /// <param name="recipients">Specifies the recipients value.</param>
        internal MapiMessage(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter, IList<MapiAttachment> attachments, IList<IMapiRecipient> recipients)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
            this.attachments = attachments;
            this.recipients = recipients;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <remarks>
        ///     Clones properties from other message.
        ///     Clone recipients.
        /// </remarks>
        public virtual void From(MapiMessage other)
        {
            if (other.Attachments != null && other.Attachments.Count > 0)
            {
                foreach (var attachment in other.Attachments)
                {
                    if (attachment == null) continue;
                    this.AddAttachmentFrom(attachment);
                }
            }
            if (other.Recipients != null && other.Recipients.Count > 0)
            {
                foreach (var recipient in other.Recipients)
                {
                    if (recipient == null) continue;
                    this.Recipients.Add(CloneRecipient(recipient));
                }
            }
            base.From(other);
        }

        /// <summary>
        ///     Adds a deep copy of the specified attachment to this message.
        ///     Override in backends to create storage-backed attachment entries.
        /// </summary>
        /// <param name="source">The source of the data.</param>
        protected virtual void AddAttachmentFrom(MapiAttachment source)
        {
            var copy = new MapiAttachment();
            copy.From(source);
            if (source.IsEmbeddedMessage && source.EmbeddedMessage != null)
            {
                var embeddedCopy = new MapiMessage();
                embeddedCopy.From(source.EmbeddedMessage);
                copy.EmbeddedMessage = embeddedCopy;
            }
            this.attachments.Add(copy);
        }

        private static IMapiRecipient CloneRecipient(IMapiRecipient recipient)
        {
            // Copy every kind of recipient (a PST table row, an MSG recipient or a caller's own type), so the copy does
            // not stay tied to the storage of the source message.
            var copy = new MapiRecipient();
            copy.From(recipient);
            return copy;
        }
        #region Message Object Properties

        /// <summary>
        ///     Gets or sets whether the Message object contains at least one attachment. 
        /// </summary>
        /// <remarks>
        ///     This property is read-only for the client.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.2 PidTagHasAttachments Property
        ///     </para>
        /// </remarks>
        public bool? HasAttachments
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagHasAttachments);
            }

            set
            {
                this.SetBoolean(Constants.PidTagHasAttachments, value);
            }
        }

        /// <summary>
        ///     Gets or sets the specific type of the Message object. It determines the set of properties defined for the message, the kind of information the message conveys, and how to handle the message.
        /// </summary>
        /// <remarks>
        ///     All characters in this property MUST be from the ASCII characters 0x20 through 0x7F. 
        ///     It MUST NOT end with a period (ASCII character 0x2E), and its length MUST be greater than zero and less than 256 characters. 
        ///     Furthermore, its length SHOULD be fewer than 128 characters because some operations require extending the value of the MessageClass property.
        ///     Any equality or matching operations performed against the value of this property MUST be case-insensitive.
        ///     The value of this property is interpreted in groups of characters separated by periods ("."). 
        ///     Each group specifies a type of object. A message class of "IPM.Note" denotes a standard Message object, and a message class of "Remote.IPM.Note" indicates a header message object. 
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.3 PidTagMessageClass Property
        ///     </para>
        /// </remarks>
        public virtual string MessageClass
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
        ///     Gets the code page used to encode the non-Unicode string properties on this Message object.
        /// </summary>
        /// <remarks>
        ///     The Folder object code page is used if this property is set to 0x0000.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.4 PidTagMessageCodepage Property
        ///     </para>
        /// </remarks>
        public int? MessageCodepage
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagMessageCodepage);
            }

            set
            {
                this.SetInteger32(Constants.PidTagMessageCodepage,value);
            }
        }

        /// <summary>
        ///     Gets or sets the language code identifier (LCID) of the end-user who created this message. For 
        ///     more details see [MS-LCID].
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.5 PidTagMessageLocaleId Property
        /// </remarks>
        public int? MessageLocaleId
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagMessageLocaleId);
            }

            set
            {
                this.SetInteger32(Constants.PidTagMessageLocaleId,value);
            }
        }

        /// <summary>
        ///     Gets or sets the status of the Message object.      
        /// </summary>
        /// <remarks>
        ///     Set to zero or to a bitwise OR of one or more of the values from the following tables.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>mfRead</term>
        ///             <term>0x00000001</term>
        ///             <term>The message is marked as having been read.</term>
        ///         </item>
        ///         <item>
        ///             <term>mfUnmodified</term>
        ///             <term>0x00000002</term>
        ///             <term>The message has not been modified since it was first saved (if unsent) or it was delivered (if sent).</term>
        ///         </item>
        ///         <item>
        ///             <term>mfSubmitted</term>
        ///             <term>0x00000004</term>
        ///             <term>The message is marked for sending as a result of a call to the RopSubmitMessage ROP</term>
        ///         </item>
        ///         <item>
        ///             <term>mfUnsent</term>
        ///             <term>0x00000008</term>
        ///             <term>
        ///                 The message is still being composed and is treated as a Draft Message 
        ///                 object. This bit is cleared by the server when responding to the 
        ///                 RopSubmitMessage ROP ([MS-OXCROPS] section 2.2.7.1) with a success 
        ///                 code.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>mfHasAttach</term>
        ///             <term>0x00000010</term>
        ///             <term>
        ///                 The message has at least one attachment. This flag corresponds to 
        ///                 the message's PidTagHasAttachments property (section 2.2.1.2).
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>mfFromMe</term>
        ///             <term>0x00000020</term>
        ///             <term>The user receiving the message was also the user who sent the message.</term>
        ///         </item>
        ///         <item>
        ///             <term>mfFAI</term>
        ///             <term>0x00000040</term>
        ///             <term>The message is an FAI message.</term>
        ///         </item>
        ///         <item>
        ///             <term>mfResend</term>
        ///             <term>0x00000080</term>
        ///             <term>The message includes a request for a resend operation with a non-delivery 
        ///                 report. For more details, see [MS-OXOMSG] section 3.2.4.5.</term>
        ///         </item>
        ///         <item>
        ///             <term>mfNotifyRead</term>
        ///             <term>0x00000100</term>
        ///             <term>The user who sent the message has requested notification when a recipient (1) first reads it. </term>
        ///         </item>
        ///         <item>
        ///             <term>mfNotifyUnread</term>
        ///             <term>0x00000200</term>
        ///             <term>The user who sent the message has requested notification when a recipient (1) deletes it before reading or the Message object expires.</term>
        ///         </item>
        ///         <item>
        ///             <term>mfEverRead</term>
        ///             <term>0x00000400</term>
        ///             <term>The message has been read at least once. This flag is set or cleared 
        ///                   by the server whenever the mfRead flag is set or cleared. Clients 
        ///                     SHOULD ignore this flag.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>mfInternet</term>
        ///             <term>0x00002000</term>
        ///             <term>
        ///                 The incoming message arrived over the Internet and originated either 
        ///                 outside the organization or from a source the gateway does not 
        ///                 consider trusted.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>mfUntrusted</term>
        ///             <term>0x00008000</term>
        ///             <term>
        ///                 The incoming message arrived over an external link other than X.400 
        ///                 or the Internet. It originated either outside the organization or from a 
        ///                 source the gateway does not consider trusted.
        ///             </term>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.6 PidTagMessageFlags Property
        ///     </para>
        /// </remarks>
        public int? MessageFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagMessageFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagMessageFlags, value);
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
        public int? MessageSize
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagMessageSize);
            }

            set
            {
                this.SetInteger32(Constants.PidTagMessageSize, value);
            }
        }

        /// <summary>
        ///     Gets or sets the status of a message in a contents table.
        /// </summary>
        /// <remarks>
        ///     Contains a bitwise OR of zero or more of the following values.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>msRemoteDownload</term>
        ///             <term>0x00001000</term>
        ///             <term>The message has been marked for downloading from the remote message store to the local client.</term>
        ///         </item>
        ///         <item>
        ///             <term>msInConflict</term>
        ///             <term>0x00000800</term>
        ///             <term>This is a conflict resolve message as specified in [MS-OXCFXICS] section 3.1.5.6.2.1. This is a read-only value for the client.</term>
        ///         </item>
        ///         <item>
        ///             <term>msRemoteDelete</term>
        ///             <term>0x00002000</term>
        ///             <term>The message has been marked for deletion at the remote message store without downloading to the local client. </term>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.8 PidTagMessageStatus Property
        ///     </para>
        /// </remarks>
        public int? MessageStatus
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagMessageStatus);
            }

            set
            {
                this.SetInteger32(Constants.PidTagMessageStatus, value);
            }
        }

        /// <summary>
        ///     Gets or sets the prefix for the subject of the message.
        /// </summary>
        /// <remarks>
        ///     This property is set by the client but can be an empty string if there is no subject. 
        ///     The sum of the lengths of the NormalizedSubject property and the SubjectPrefix property MUST be less than 254 characters.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.9 PidTagSubjectPrefix Property
        ///     </para>
        /// </remarks>
        public virtual string SubjectPrefix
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
        ///     Gets or sets the normalized subject of the message, as specified in [MS-OXCMAIL] section 2.2.3.2.6.1.      
        /// </summary>
        /// <remarks>
        ///     This property is set by the client but can be an empty string if there is no subject. 
        ///     The sum of the lengths of the NormalizedSubject property and the SubjectPrefix property MUST be less than 254 characters.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.10 PidTagNormalizedSubject Property
        ///     </para>
        /// </remarks>
        public string NormalizedSubject
        {
            get
            {
                return this.GetString(Constants.PidTagNormalizedSubject);
            }

            set
            {
                this.SetString(Constants.PidTagNormalizedSubject, value);
            }
        }

        /// <summary>
        ///     Gets or sets the level of importance assigned by the end user to the Message object.      
        /// </summary>
        /// <remarks>
        ///     This property MUST be set to one of the following values.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Low importance.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Normal importance.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>High importance.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.11 PidTagImportance Property
        ///     </para>
        /// </remarks>
        public int? Importance
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagImportance);
            }

            set
            {
                this.SetInteger32(Constants.PidTagImportance, value);
            }
        }

        /// <summary>
        ///     Gets or sets the client's request for the priority at which the message is to be sent by the messaging system.      
        /// </summary>
        /// <remarks>     
        ///     This property is set to one of the following values.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Urgent</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Normal</description>
        ///         </item>
        ///         <item>
        ///             <term>0xFFFFFFFF</term>
        ///             <description>Not urgent</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.12 PidTagPriority Property
        ///     </para>
        /// </remarks>
        public int? Priority
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagPriority);
            }

            set
            {
                this.SetInteger32(Constants.PidTagPriority, value);
            }
        }

        /// <summary>
        ///     Gets or sets the sender's assessment of the sensitivity of the Message object.      
        /// </summary>
        /// <remarks>     
        ///     The value of this property is one of the following.
        ///     <list type="table"> 
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Normal</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Personal</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Private</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>Confidential</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.13 PidTagSensitivity Property
        ///     </para>
        /// </remarks>
        public int? Sensitivity
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagSensitivity);
            }

            set
            {
                this.SetInteger32(Constants.PidTagSensitivity, value);
            }
        }


        /// <summary>
        ///     Gets or sets a value which is set to True if the Message object has no attachments that are visible to the end user. 
        ///     If this property is unset, a default value of False is used.
        /// </summary>
        /// <remarks>     
        ///     Reference: MS-OXCMSG 2.2.1.14 PidLidSmartNoAttach Property
        /// </remarks>
        public bool? SmartNoAttach
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidSmartNoAttach);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidSmartNoAttach, value);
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
                return this.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidPrivate);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidPrivate, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that controls how a Message object is handled by the client in relation to
        ///     certain user interface actions by the user, such as deleting a message. 
        /// </summary>
        /// <remarks>
        ///     This property is set to a bitwise OR of zero or more of the following flags.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>seOpenToDelete</term>
        ///             <term>0x00000001</term>
        ///             <term>The client opens the Message object when deleting.</term>
        ///         </item>
        ///         <item>
        ///             <term>seNoFrame</term>
        ///             <term>0x00000008</term>
        ///             <term>No UI is associated with the Message object.</term>
        ///         </item>
        ///         <item>
        ///             <term>seCoerceToInbox</term>
        ///             <term>0x00000010</term>
        ///             <term>The client moves the Message object to the Inbox folder when 
        ///                 moving or copying to a Folder object with the 
        ///                 ContainerClass property set to "IPF.Note".
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>seOpenToCopy</term>
        ///             <term>0x00000020</term>
        ///             <term>The client opens the Message object when copying to another folder.</term>
        ///         </item>
        ///         <item>
        ///             <term>seOpenToMove</term>
        ///             <term>0x00000040</term>
        ///             <term>The client opens the Message object when moving to another folder.</term>
        ///         </item>
        ///         <item>
        ///             <term>seOpenForCtxMenu</term>
        ///             <term>0x00000100</term>
        ///             <term>The client opens the Message object when displaying contextsensitive commands, such as a context menu, to the end user.</term>
        ///         </item>
        ///         <item>
        ///             <term>seCannotUndoDelete</term>
        ///             <term>0x00000400</term>
        ///             <term>The client cannot undo a delete operation; this flag MUST NOT be set unless the seOpenToDelete flag is set.</term>
        ///         </item>
        ///         <item>
        ///             <term>seCannotUndoCopy</term>
        ///             <term>0x00000800</term>
        ///             <term>The client cannot undo a copy operation; this flag MUST NOT be set unless the seOpenToCopy flag is set.</term>
        ///         </item>
        ///         <item>
        ///             <term>seCannotUndoMove</term>
        ///             <term>0x00001000</term>
        ///             <term>The client cannot undo a move operation; this flag MUST NOT be set unless the seOpenToMove flag is set.</term>
        ///         </item>
        ///         <item>
        ///             <term>seHasScript</term>
        ///             <term>0x00002000</term>
        ///             <term>The Message object contains end-user script.</term>
        ///         </item>
        ///         <item>
        ///             <term>seOpenToPermDelete</term>
        ///             <term>0x00004000</term>
        ///             <term>The client opens the Message object to permanently delete it.</term>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.16 PidLidSideEffects Property
        ///     </para>
        /// </remarks>
        public virtual int? SideEffects
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidSideEffects);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidSideEffects,value);
            }
        }

        /// <summary>
        ///     Gets or sets keywords or categories for the Message object.      
        /// </summary>
        /// <remarks>
        ///     The length of each string within the multivalue string is less than 256 characters.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.17 PidNameKeywords Property
        ///     </para>
        /// </remarks>
        public virtual string[] Keywords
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
        ///     Gets or sets the start time for the Message object.      
        /// </summary>
        /// <remarks>
        ///     The value of this property is less than or equal to the value of the CommonEnd property. 
        ///     This time is interpreted as Coordinated Universal Time (UTC).
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.18 PidLidCommonStart Property
        ///     </para>
        /// </remarks>
        public virtual DateTime? CommonStart
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Common, Constants.PidLidCommonStart);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Common, Constants.PidLidCommonStart,value);
            }
        }

        /// <summary>
        ///     Gets or sets the end time for the Message object.      
        /// </summary>
        /// <remarks>
        ///     The value of this property MUST be greater than or equal to the value of the CommonStart property.
        ///     This time is interpreted as UTC.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.19 PidLidCommonEnd Property
        ///     </para>
        /// </remarks>
        public virtual DateTime? CommonEnd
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
        ///     Gets or sets whether this message has been automatically generated or automatically forwarded.      
        /// </summary>
        /// <remarks>
        ///     If this property is unset, a default value of 0x00 is assumed.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.20 PidTagAutoForwarded Property
        ///     </para>
        /// </remarks>
        public bool? AutoForwarded
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagAutoForwarded);
            }

            set
            {
                this.SetBoolean(Constants.PidTagAutoForwarded, value);
            }
        }

        /// <summary>
        ///     Gets or sets a comment added by the autoforwarding agent.
        /// </summary>
        /// <remarks>     
        ///     Reference: MS-OXCMSG 2.2.1.21 PidTagAutoForwardComment Property
        /// </remarks>
        public string AutoForwardComment
        {
            get
            {
                return this.GetString(Constants.PidTagAutoForwardComment);
            }

            set
            {
                this.SetString(Constants.PidTagAutoForwardComment, value);
            }
        }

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
                return this.GetMultipleString(PropertySetIdentifier.PublicStrings, Constants.PidLidCategories);
            }

            set
            {
                this.SetMultipleString(PropertySetIdentifier.PublicStrings, Constants.PidLidCategories, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of the classification categories to which this Message object has been assigned.
        /// </summary>
        /// <remarks>     
        ///     Reference: MS-OXCMSG 2.2.1.23 PidLidClassification
        /// </remarks>
        public string Classification
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidClassification);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidClassification, value);
            }
        }

        /// <summary>
        ///     Gets or sets a human-readable summary of each of the classification categories included in the Classification property.
        /// </summary>
        /// <remarks>     
        ///     Reference: MS-OXCMSG 2.2.1.24 PidLidClassificationDescription Property
        /// </remarks>
        public string ClassificationDescription
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidClassificationDescription);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidClassificationDescription, value);    
            }
        }

        /// <summary>
        ///     Gets or sets whether the contents of a message are regarded as classified information.
        /// </summary>
        /// <remarks>     
        ///     Reference: MS-OXCMSG 2.2.1.25 PidLidClassified Property
        /// </remarks>
        public bool? Classified
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidClassified);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidClassified, value);
            }
        }

        /// <summary>
        ///     Gets or sets a list of message IDs (MIDs), as specified in [MS-OXCDATA] section 2.2.1.2, 
        ///     that specify the messages to which this reply is related.      
        /// </summary>
        /// <remarks>
        ///     The format of this property is specified in [RFC2822].
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.26 PidTagInternetReferences Property
        ///     </para>
        /// </remarks>
        public string InternetReferences
        {
            get
            {
                return this.GetString(Constants.PidTagInternetReferences);
            }

            set
            {
                this.SetString(Constants.PidTagInternetReferences, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the form associated with this message, if one exists.      
        /// </summary>
        /// <remarks>
        ///     The relationship between this property and the Content-Class MIME header (2) is specified in [MS-OXCMAIL] sections 2.1.3.2.2 and 2.2.3.2.15.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.27 PidLidInfoPathFormName Property
        ///     </para>     
        /// </remarks>
        public string InfoPathFormName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidInfoPathFormName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidInfoPathFormName,value);
            }
        }

        /// <summary>
        ///     Gets or sets all the top level MIME message headers, all MIME message body part headers,
        ///     and body part content that is not already converted to Message object properties, including attachments.
        /// </summary>
        /// <remarks>
        ///     The use of the MimeSkeleton property for converting between MIME messages and Message object format is specified in [MS-OXCMAIL] section 2.4.3.1.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.28 PidTagMimeSkeleton Property
        ///     </para>
        /// </remarks>
        public byte[] MimeSkeleton
        {
            get
            {
                return this.GetBinary(Constants.PidTagMimeSkeleton);
            }

            set
            {
                this.SetBinary(Constants.PidTagMimeSkeleton, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that correlates a Transport Neutral Encapsulation Format (TNEF) attachment with a message.
        /// </summary>
        /// <remarks>
        ///     This property determines whether or not an inbound TNEF file belongs to the message it is attached to. 
        ///     It is used primarily by transport providers and gateways.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.29 PidTagTnefCorrelationKey Property
        ///     </para>
        /// </remarks>
        public byte[] TnefCorrelationKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagTnefCorrelationKey);
            }

            set
            {
                this.SetBinary(Constants.PidTagTnefCorrelationKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the printable string version of the display name.      
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.30 PidTagAddressBookDisplayNamePrintable Property
        /// </remarks>
        public string AddressBookDisplayNamePrintable
        {
            get
            {
                return this.GetString(Constants.PidTagAddressBookDisplayNamePrintable);
            }

            set
            {
                this.SetString(Constants.PidTagAddressBookDisplayNamePrintable, value);
            }
        }

        /// <summary>
        ///     Gets or sets the original author of the message according to their address book EntryID.
        /// </summary>
        /// <remarks>
        ///     The format of an address book EntryID data type is specified in [MS-OXCDATA] section 2.2.5.2.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.31 PidTagCreatorEntryId Property
        ///     </para>
        /// </remarks>
        public byte[] CreatorEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagCreatorEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagCreatorEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the last user to modify the contents of the message according to their address book EntryID.
        /// </summary>
        /// <remarks>
        ///     The format of an address book EntryID data type is specified in [MS-OXCDATA] section 2.2.5.2.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.32 PidTagLastModifierEntryId Property
        ///     </para> 
        /// </remarks>
        public byte[] LastModifierEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagLastModifierEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagLastModifierEntryId, value);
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
        public bool? AgingDontAgeMe
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Common, Constants.PidLidAgingDontAgeMe);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidAgingDontAgeMe, value);
            }
        }

        /// <summary>
        ///     Gets or sets the build number of the client application that sent the message..      
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXCMSG 2.2.1.34 PidLidCurrentVersion Property
        /// </remarks>
        public int? CurrentVersion
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Common, Constants.PidLidCurrentVersion);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidCurrentVersion,value);
            }
    }

        /// <summary>
        ///     Gets or sets the name of the client application that sent the message.      
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXCMSG 2.2.1.35 PidLidCurrentVersionName Property
        /// </remarks>
        public string CurrentVersionName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidCurrentVersionName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidCurrentVersionName, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the sender permits the message to be autoforwarded.      
        /// </summary>
        /// <remarks>
        ///     This property is set to True if autoforwarding is allowed.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.36 PidTagAlternateRecipientAllowed Property
        ///     </para>
        /// </remarks>
        public bool? AlternateRecipientAllowed
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagAlternateRecipientAllowed);
            }

            set
            {
                this.SetBoolean(Constants.PidTagAlternateRecipientAllowed, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether another mail agent has ensured that the message will be delivered.      
        /// </summary>
        /// <remarks>
        ///     This property is set to True if another agent has accepted responsibility; otherwise, False.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.37 PidTagResponsibility Property
        ///     </para>
        /// </remarks>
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
        ///     Gets or sets a unique identifier for a recipient in the message's recipient table..      
        /// </summary>
        /// <remarks>
        ///     This is a temporary identifier that is valid only for the life of the Table object.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.38 PidTagRowid Property
        ///     </para>
        /// </remarks>
        public int? Rowid
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRowid);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRowid, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether whether this Message object supports named properties.      
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXCMSG 2.2.1.39 PidTagHasNamedProperties Property
        /// </remarks>
        public bool? HasNamedProperties
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagHasNamedProperties);
            }

            set
            {
                this.SetBoolean(Constants.PidTagHasNamedProperties,value);
            }
        }

        /// <summary>
        ///     Gets or sets the location of the current recipient in the recipient table.      
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXCMSG 2.2.1.40 PidTagRecipientOrder Property
        /// </remarks>
        public int? RecipientOrder
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRecipientOrder);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRecipientOrder,value);
            }
        }

        /// <summary>
        ///     Gets or sets the value of the Content-Base header, which defines the base Uniform Resource Identifier (URI) for resolving relative URLs contained within the message body.      
        /// </summary>
        /// <remarks> 
        ///     Reference: MS-OXCMSG 2.2.1.41 PidNameContentBase Property
        /// </remarks>
        public string ContentBase
        {
            get
            {
                return this.GetString(Constants.PidNameContentBase);
            }

            set
            {
                this.SetString(Constants.PidNameContentBase, value);
            }
        }

        /// <summary>
        ///     Gets or sets the value of the Accept-Language header (2), which defines the natural languages in which the sender prefers to receive a response.      
        /// </summary>
        /// <remarks> 
        ///     The format of this property is specified in [RFC3282] section 3. 
        ///     The relationship between this property and the Accept-Language header is specified in [MS-OXCMAIL] sections 2.1.3.2.16 and 2.2.3.2.11.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.42 PidNameAcceptLanguage Property
        ///     </para>
        /// </remarks>
        public string AcceptLanguage
        {
            get
            {
                return this.GetString(Constants.PidNameAcceptLanguage);
            }

            set
            {
                this.SetString(Constants.PidNameAcceptLanguage, value);
            }
        }

        /// <summary>
        ///     Gets or sets the domain name of the last sender responsible for transmitting the current message.      
        /// </summary>
        /// <remarks>      
        ///     Reference: MS-OXCMSG 2.2.1.43 PidTagPurportedSenderDomain Property
        /// </remarks>
        public string PurportedSenderDomain
        {
            get
            {
                return this.GetString(Constants.PidTagPurportedSenderDomain);
            }

            set
            {
                this.SetString(Constants.PidTagPurportedSenderDomain,value);
            }
        }

        /// <summary>
        ///     Gets or sets the the unique EntryID of the message store where an object resides.      
        /// </summary>
        /// <remarks>      
        ///     The format of this property is specified in [MS-OXCDATA] section 2.2.4.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.44 PidTagStoreEntryId Property
        ///     </para>
        /// </remarks>
        public byte[] StoreEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagStoreEntryId);
            }

            set
            {
                this.SetBinary(Constants.PidTagStoreEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the message was delivered through a trusted transport channel.      
        /// </summary>
        /// <remarks>      
        ///     This property is a Boolean integer. Valid values are given in the following table.
        ///     <list type="table"> 
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Message was not delivered through a trusted transport channel.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Message was delivered through a trusted transport channel.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.45 PidTagTrustSender
        ///     </para>
        /// </remarks>
        public int? TrustSender
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagTrustSender);
            }

            set
            {
                this.SetInteger32(Constants.PidTagTrustSender, value);    
            }
        }

        /// <summary>
        ///     Gets or sets the full subject of an e-mail message.
        /// </summary>
        /// <remarks>
        ///     The full subject is a concatenation of the subject prefix, as identified by the SubjectPrefix property,
        ///     and the normalized subject, as identified by the NormalizedSubject property. If the SubjectPrefix property is not set or is set to an empty string,
        ///     then the values of the Subject and NormalizedSubject properties are equal.
        ///     <para>
        ///         When the raw PidTagSubject property contains the MAPI control-code prefix
        ///         (0x01 0x01) that encodes the subject prefix (e.g. "RE:"), the getter strips
        ///         it so callers always receive the human-readable subject.
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.46 PidTagSubject Property
        ///     </para>
        /// </remarks>
        public string Subject
        {
            get
            {
                var value = this.GetBinary(Constants.PidTagSubject);
                if (value == null)
                {
                    return null;
                }

                var subject = this.GetString(Constants.PidTagSubject);
                if (value.Length > 0 && value[0] == 0x01)
                {
                    return subject.Length <= 2 ? string.Empty : subject.Substring(2);
                }

                return subject;
            }

            set
            {
                this.SetString(Constants.PidTagSubject, value);
            }
        }

        private MailHeaderCollection _headers;

        /// <summary>
        ///     Invalidates the cached header collection so it is re-parsed on next access.
        /// </summary>
        protected void InvalidateHeadersCache()
        {
            this._headers = null;
        }

        /// <summary>
        ///     Gets a typed, case-insensitive collection of the Internet message headers
        ///     parsed from <c>PidTagTransportMessageHeaders</c>.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The collection is lazily parsed on first access and cached. Mutating the
        ///         collection (adding, removing, or changing a header value) rebuilds the
        ///         header block and writes it back to the underlying MAPI property.
        ///     </para>
        ///     <para>
        ///         Header folding (RFC 5322 §2.2.3) is unfolded on parse. RFC 2047 encoded
        ///         words are preserved in <see cref="MailHeader.Value"/> and exposed decoded
        ///         through <see cref="MailHeader.DecodedValue"/>.
        ///     </para>
        ///     <para>
        ///         On <see cref="MapiEmailMessage"/> the underlying property is exposed
        ///         through <see cref="MapiEmailMessage.TransportMessageHeaders"/>; setting
        ///         that property invalidates this collection's cache.
        ///     </para>
        /// </remarks>
        public MailHeaderCollection Headers
        {
            get
            {
                if (this._headers == null)
                {
                    this._headers = MailHeaderCollection.Parse(
                        this.GetString(Constants.PidTagTransportMessageHeaders),
                        value => this.SetString(Constants.PidTagTransportMessageHeaders, value));
                }

                return this._headers;
            }
        }

        /// <summary>
        ///     Gets or sets a restriction table that can be used to find all messages containing the recipients in a contents table.      
        /// </summary>
        /// <remarks>
        ///     <para>      
        ///         The restriction is a SubObjectRestriction structure, as specified in [MS-OXCDATA] section 2.12.10.     
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.47 PidTagMessageRecipients Property
        ///     </para>
        /// </remarks>
        public byte[] MessageRecipients
        {
            get
            {
                return this.GetBinary(Constants.PidTagMessageRecipients);
            }

            set
            {
                this.SetObject(Constants.PidTagMessageRecipients, value);    
            }
        }

        /// <summary>
        ///     Gets or sets a string that identifies the type of content of a Message object.      
        /// </summary>
        /// <remarks> 
        ///     The value of this property is as follows:
        ///     <list type="bullet">
        ///         <item>
        ///             <description>For an E-mail object, the value is as specified in [MS-OXCMAIL] section 2.2.3.2.15.</description>
        ///         </item>
        ///         <item>
        ///             <description>For other Message objects, the value is as specified in the technical document that defines the particular Message object.</description>
        ///         </item>
        ///         <item>
        ///             <description>For the Web Distributed Authoring and Versioning Protocol (WebDAV), the value is as specified in the technical document that specifies the particular WebDAV extension.</description>     
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.48 PidNameContentClass Property
        ///     </para>
        /// </remarks>
        public string ContentClass
        {
            get
            {
                return this.GetString(Constants.PidNameContentClass);
            }

            set
            {
                this.SetString(Constants.PidNameContentClass, value);
            }
        }

        /// <summary>
        ///     Gets or sets the time, in UTC, that the message was last changed.      
        /// </summary>
        /// <remarks> 
        ///     <para>
        ///         The changes include any change to the read state of the message.   
        ///     </para>  
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.49 PidTagLocalCommitTime Property
        ///     </para>
        /// </remarks>
        public DateTime? LocalCommitTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagLocalCommitTime);
            }

            set
            {
                this.SetTime(Constants.PidTagLocalCommitTime,value);
            }
        }

        /// <summary>
        ///     Gets or sets the value of the Content-Type header (2), which defines the type of the body part's content.      
        /// </summary>
        /// <remarks> 
        ///     For details about the Content-Type header (2), see [MS-OXCMAIL].     
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.50 PidNameContentType Property
        ///     </para>
        /// </remarks>
        public string ContentType
        {
            get
            {
                return this.GetString(Constants.PidNameContentType);
            }

            set
            {
                this.SetString(Constants.PidNameContentType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the Message object's creator.      
        /// </summary>
        /// <remarks>      
        ///     Reference: MS-OXCMSG 2.2.1.51 PidTagCreatorName Property
        /// </remarks>
        public string CreatorName
        {
            get
            {
                return this.GetString(Constants.PidTagCreatorName);
            }

            set
            {
                this.SetString(Constants.PidTagCreatorName,value);
            }
        }

        /// <summary>
        ///     Gets or sets identifiers that correspond to a message's attachments.      
        /// </summary>
        /// <remarks>      
        ///     Reference: MS-OXCMSG 2.2.1.52 PidTagMessageAttachments Property
        /// </remarks>
        public byte[] MessageAttachments
        {
            get
            {
                return this.GetBinary(Constants.PidTagMessageAttachments);
            }

            set
            {
                this.SetObject(Constants.PidTagMessageAttachments, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether a message has been read.      
        /// </summary>
        /// <remarks>      
        ///     Reference: MS-OXCMSG 2.2.1.53 PidTagRead Property
        /// </remarks>
        public bool? Read
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagRead);
            }

            set
            {
                this.SetBoolean(Constants.PidTagRead, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name of a recipient.      
        /// </summary>
        /// <remarks>      
        ///     Reference: MS-OXCMSG 2.2.1.54 PidTagRecipientDisplayName Property
        /// </remarks>
        public string RecipientDisplayName
        {
            get
            {
                return this.GetString(Constants.PidTagRecipientDisplayName);
            }

            set
            {
                this.SetString(Constants.PidTagRecipientDisplayName,value);
            }
        }

        /// <summary>
        ///     Gets or sets an EntryID that identifies the Address Book object associated with a recipient.      
        /// </summary>
        /// <remarks>      
        ///     Reference: MS-OXCMSG 2.2.1.55 PidTagRecipientEntryId Property
        /// </remarks>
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

        #endregion


        #region Body Properties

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
                return this.GetString(Constants.PidTagBody);
            }

            set
            {
                this.SetString(Constants.PidTagBody, value);
            }
        }

        /// <summary>
        ///     Get or sets the best available format for storing the message body.
        /// </summary>
        /// <remarks>
        ///     The value of this property is limited to one of the property values shown in the following table.
        ///     <para>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>Undefined body</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>Plain text body</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>Rich Text Format (RTF) compressed body</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>HTML body</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>Clear-signed body</description>
        ///         </item>
        ///     </list>
        ///     </para>
        ///     <para>    
        ///         Reference: 2.2.1.56.2 PidTagNativeBody Property
        ///     </para>
        /// </remarks>
        public int? NativeBody
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagNativeBody);
            }

            set
            {
                this.SetInteger32(Constants.PidTagNativeBody, value);
            }
        }

        /// <summary>
        ///     Gets or sets the HTML body as specified in [RFC2822] section 2.3.     
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.56.3 PidTagBodyHtml Property
        /// </remarks>
        /// <remarks>
        ///     The number of the property is 0x1013 for both the string (PidTagBodyHtml) and the binary (PidTagHtml) form, and
        ///     Outlook writes the binary one: the bytes are text in the code page of PidTagInternetCodepage (UTF-8 when there
        ///     is none). The getter reads either form. The setter writes the binary form as UTF-8 and sets the code page to
        ///     65001; null removes the property.
        /// </remarks>
        public string BodyHtml
        {
            get
            {
                var type = this.GetStoredPropertyType(Constants.PidTagBodyHtml);
                if (type != PropertyType.PtypBinary)
                {
                    return this.GetString(Constants.PidTagBodyHtml);
                }

                var bytes = this.GetBinary(Constants.PidTagBodyHtml);
                if (bytes == null)
                {
                    return null;
                }

                return DecodeHtml(bytes, this.InternetCodepage);
            }

            set
            {
                if (value == null)
                {
                    this.SetBinary(Constants.PidTagBodyHtml, null);
                    return;
                }

                this.SetBinary(Constants.PidTagBodyHtml, new System.Text.UTF8Encoding(false).GetBytes(value));
                this.InternetCodepage = 65001;
            }
        }

        private static string DecodeHtml(byte[] bytes, int? codepage)
        {
            System.Text.Encoding encoding;
            try
            {
                encoding = codepage.HasValue && codepage.Value > 0 ? TextEncodings.Get(codepage.Value) : new System.Text.UTF8Encoding(false);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException)
            {
                // A code page that this runtime does not have.
                encoding = new System.Text.UTF8Encoding(false);
            }

            // A byte order mark is not part of the text.
            var preamble = encoding.GetPreamble();
            int skip = 0;
            if (preamble.Length > 0 && bytes.Length >= preamble.Length)
            {
                skip = preamble.Length;
                for (int i = 0; i < preamble.Length; i++)
                {
                    if (bytes[i] != preamble[i])
                    {
                        skip = 0;
                        break;
                    }
                }
            }

            return encoding.GetString(bytes, skip, bytes.Length - skip);
        }

        /// <summary>
        ///     Gets or sets an RTF body compressed as specified in [MS-OXRTFCP].     
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.56.4 PidTagRtfCompressed Property
        /// </remarks>
        public byte[] RtfCompressed
        {
            get
            {
                return this.GetBinary(Constants.PidTagRtfCompressed);
            }

            set
            {
                this.SetBinary(Constants.PidTagRtfCompressed, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether the RTF body has been synchronized with the contents in the PidTagBody property     
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.56.5 PidTagRtfInSync Property
        /// </remarks>
        public bool? RtfInSync
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagRtfInSync);
            }

            set
            {
                this.SetBoolean(Constants.PidTagRtfInSync, value);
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
                return this.GetNullableInteger32(Constants.PidTagInternetCodepage);
            }

            set
            {
                this.SetInteger32(Constants.PidTagInternetCodepage, value);
            }
        }

        /// <summary>
        ///     Gets or sets a GUID corresponding to the current message body.     
        /// </summary>
        /// <remarks>
        ///     This property corresponds to the Content-ID header. The relationship between this property and the Content-ID header is further specified in [MS-OXCMAIL] sections 2.1.3.4.2.3 and 2.2.3.2.24.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.56.7 PidTagBodyContentId Property
        ///     </para>
        /// </remarks>
        public string BodyContentId
        {
            get
            {
                return this.GetString(Constants.PidTagBodyContentId);
            }

            set
            {
                this.SetString(Constants.PidTagBodyContentId, value);
            }
        }

        /// <summary>
        ///     Gets or sets a a globally unique URI that serves as a label for the current message body. The URI can be either absolute or relative.     
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         This property corresponds to the Content-Location header (2). The relationship between this property and the Content-Location header (2) is further specified in [MS-OXCMAIL] sections 2.1.3.4.2.3 and 2.2.3.2.26. The format of this property is further specified in [RFC2110].
        ///     </para>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.56.8 PidTagBodyContentLocation Property
        ///     </para>
        /// </remarks>
        public string BodyContentLocation
        {
            get
            {
                return this.GetString(Constants.PidTagBodyContentLocation);
            }

            set
            {
                this.SetString(Constants.PidTagBodyContentLocation, value);
            }
        }

        /// <summary>
        ///     Gets or sets the message body text in HTML format.     
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.56.9 PidTagHtml Property
        /// </remarks>
        public byte[] Html
        {
            get
            {
                return this.GetBinary(Constants.PidTagHtml);
            }

            set
            {
                this.SetBinary(Constants.PidTagHtml, value);
            }
        }

        #endregion

        #region Contact Linking Properties

        /// <summary>
        ///     Gets or sets the list of address book EntryIDs linked to by this Message object.     
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCMSG 2.2.1.57.1 PidLidContactLinkEntry Property
        /// </remarks>
        public byte[] ContactLinkEntry
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Common, Constants.PidLidContactLinkEntry);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Common, Constants.PidLidContactLinkEntry, value);
            }
        }

        /// <summary>
        /// Gets or sets the companies value.
        /// </summary>
        public string[] Companies
        {
            get
            {
                return this.GetMultipleString(PropertySetIdentifier.Common, Constants.PidLidCompanies);
            }

            set
            {
                this.SetMultipleString(PropertySetIdentifier.Common, Constants.PidLidCompanies, value);
            }
        }

        /// <summary>
        ///     Gets or sets the DisplayName property of each address book EntryID referenced in the value of the ContactLinkEntry property.     
        /// </summary>
        /// <remarks>
        ///     This property can also include names not referenced in the ContactLinkEntry property.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.57.2 PidLidContacts Property
        ///     </para>
        /// </remarks>
        public string[] Contacts
        {
            get
            {
                return this.GetMultipleString(PropertySetIdentifier.Common, Constants.PidLidContacts);
            }

            set
            {
                this.SetMultipleString(PropertySetIdentifier.Common, Constants.PidLidContacts, value);
            }
        }

        /// <summary>
        ///     Gets or sets the DisplayName property of each address book EntryID referenced in the value of the ContactLinkEntry property (section 2.2.1.57.1).     
        /// </summary>
        /// <remarks>
        ///     This property can also include names not referenced in the PidLidContactLinkEntry property.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.57.2 PidLidContacts Property
        ///     </para>
        /// </remarks>
        public string ContactLinkName
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidContactLinkName);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidContactLinkName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the list of search keys for the Contact object linked to by this Message object.     
        /// </summary>
        /// <remarks>
        ///     Search keys are used to find related objects. Search keys for address book data are further specified by the PidTagSearchKey property ([MS-OXCPRPT] section 2.2.1.9).
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.57.4 PidLidContactLinkSearchKey Property
        ///     </para>
        /// </remarks>
        public byte[] ContactLinkSearchKey
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Common, Constants.PidLidContactLinkSearchKey);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Common, Constants.PidLidContactLinkSearchKey, value);
            }
        }


        #endregion

        #region Retention and Archive Properties

        /// <summary>
        ///     Gets or sets the GUID of an archive tag.     
        /// </summary>
        /// <remarks>
        ///     The ArchiveTag property can be present on both Message objects and folders and can be set by both client and server.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.1 PidTagArchiveTag Property
        ///     </para>
        /// </remarks>
        public byte[] ArchiveTag
        {
            get
            {
                return this.GetBinary(Constants.PidTagArchiveTag);
            }

            set
            {
                this.SetBinary(Constants.PidTagArchiveTag, value);
            }
        }

        /// <summary>
        ///     Gets or sets the GUID of an retention tag.     
        /// </summary>
        /// <remarks>
        ///     The PolicyTag property can be present on both Message objects and folders and can be set by both client and server.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.2 PidTagPolicyTag Property
        ///     </para>
        /// </remarks>
        public byte[] PolicyTag
        {
            get
            {
                return this.GetBinary(Constants.PidTagPolicyTag);
            }

            set
            {
                this.SetBinary(Constants.PidTagPolicyTag, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number of days that a Message object can be retained.      
        /// </summary>
        /// <remarks>
        ///     The PidTagRetentionPeriod property can be present on both Message objects and folders and can be set by both client and server.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.3 PidTagRetentionPeriod Property
        ///     </para>
        /// </remarks>
        public int? RetentionPeriod
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRetentionPeriod);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRetentionPeriod, value);
            }
        }

        /// <summary>
        ///     Gets or sets the default retention period.
        ///     or
        ///     Gets or sets The date, in UTC, from which the age of the Message object is calculated.  
        /// </summary>
        /// <remarks>
        ///     The PidTagRetentionPeriod property can be present on both Message objects and folders and can be set by both client and server.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.4 PidTagStartDateEtc Property
        ///     </para>
        /// </remarks>
        public byte[] StartDateEtc
        {
            get
            {
                return this.GetBinary(Constants.PidTagStartDateEtc);
            }

            set
            {
                this.SetBinary(Constants.PidTagStartDateEtc, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date, in UTC, after which a Message object is expired by the server.       
        /// </summary>
        /// <remarks>
        ///     The RetentionDate property can be resent only on Message objects, not on folders. 
        ///     If the property is not present, the Message object never expires. The RetentionDate property can be set by both client and server.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.5 PidTagRetentionDate Property
        ///     </para>
        /// </remarks>
        public DateTime? RetentionDate
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagRetentionDate);
            }

            set
            {
                this.SetTime(Constants.PidTagRetentionDate, value);
            }
        }

        /// <summary>
        ///     Gets or sets flags that specify the status or nature of an item's retention tag or archive tag.      
        /// </summary>
        /// <remarks>
        ///     The value of the PidTagRetentionFlags property is a bitwise OR of zero or more of the values from the following table.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>ExplicitTag</term>
        ///             <term>0x00000001</term>
        ///             <term>The retention tag on the folder is explicitly set.</term>
        ///         </item>
        ///         <item>
        ///             <term>UserOverride</term>
        ///             <term>0x00000002</term>
        ///             <term>The retention tag was not changed by the end user.</term>
        ///         </item>
        ///         <item>
        ///             <term>AutoTag</term>
        ///             <term>0x00000004</term>
        ///             <term>The retention tag on the Message object is an autotag, which is predicted by the system.</term>
        ///         </item>
        ///         <item>
        ///             <term>PersonalTag</term>
        ///             <term>0x00000008</term>
        ///             <term>
        ///                 The retention tag on the folder is of a personal type and can be
        ///                 made available to the end user.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>ExplicitArchiveTag</term>
        ///             <term>0x00000010</term>
        ///             <term>
        ///                 The archive tag on the folder is explicitly set.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>KeepInPlace</term>
        ///             <term>0x00000020</term>
        ///             <term>The Message object remains in place and is not archived.</term>
        ///         </item>
        ///         <item>
        ///             <term>SystemData</term>
        ///             <term>0x00000040</term>
        ///             <term>The Message object or folder is system data.</term>
        ///         </item>
        ///         <item>
        ///             <term>NeedsRescan</term>
        ///             <term>0x00000080</term>
        ///             <term>The folder needs to be rescanned.</term>
        ///         </item>
        ///         <item>
        ///             <term>PendingRescan</term>
        ///             <term>0x00000100</term>
        ///             <term>The folder is being rescanned.</term>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.3 PidTagRetentionPeriod Property
        ///     </para>
        /// </remarks>
        public int? RetentionFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRetentionFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRetentionFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number of days that a Message object can remain unarchived.      
        /// </summary>
        /// <remarks>
        ///     The presence of the ArchivePeriod property on a Message object indicates that the archive
        ///     tag on that Message object was explicitly applied by the end user. If the value of
        ///     ArchivePeriod is 0, the Message object is never archived by the server.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.7 PidTagArchivePeriod Property
        ///     </para>
        /// </remarks>
        public int? ArchivePeriod
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagArchivePeriod);
            }

            set
            {
                this.SetInteger32(Constants.PidTagArchivePeriod, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date, in UTC, after which a Message object is archived by the server.       
        /// </summary>
        /// <remarks>
        ///     If the ArchiveDate property is not present, the Message object is never archived by the server.
        ///     <para>
        ///         Reference: MS-OXCMSG 2.2.1.58.8 PidTagArchiveDate Property
        ///     </para>
        /// </remarks>
        public DateTime? ArchiveDate
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagArchiveDate);
            }

            set
            {
                this.SetTime(Constants.PidTagArchiveDate, value);
            }
        }
        #endregion

        #region Rich Text Format auxiliary properties

        /// <summary>
        ///    Gets or sets the cyclical redundancy check (CRC) computed for the message text.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The RTFSync function computes the CRC by using only the characters that it considers to be significant to the message. For example, some white space and other ignorable characters are omitted from the CRC.
        ///     </para>
        ///     <para>
        ///         This property is a Rich Text Format (RTF) auxiliary property. These properties are used by the RTFSync function and are not intended to be used directly by client applications.
        ///     </para>
        ///     <para>
        ///         Reference: Outlook 2013 MAPI Reference > Reference > Properties > PidTagRtfSyncBodyCrc Canonical Property
        ///     </para>
        /// </remarks>
        public int? RtfSyncBodyCrc
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRtfSyncBodyCrc);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRtfSyncBodyCrc,value);
            }
        }

        /// <summary>
        ///    Gets or sets a count of the significant characters of the message text.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The RTFSync function computes the count of characters in the text using only those that it considers to be significant to the message. For example, some white space and other ignorable characters are omitted from the count.
        ///     </para>
        ///     <para>
        ///         This property is a Rich Text Format (RTF) auxiliary property. These properties are used by the RTFSync function and are not intended to be used directly by client applications.
        ///     </para>
        ///     <para>
        ///         Reference: Outlook 2013 MAPI Reference > Reference > Properties > PidTagRtfSyncBodyCount Canonical Property
        ///     </para>
        /// </remarks>
        public int? RtfSyncBodyCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRtfSyncBodyCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRtfSyncBodyCount,value);
            }
        }

        /// <summary>
        ///     Gets or sets significant characters that appear at the beginning of the message text.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The RTFSync function uses the text tag to indicate the beginning of the message text. When the text is modified, the tag is used to find the beginning of the previous text.
        ///     </para>
        ///     <para>
        ///         These properties are Rich Text Format auxiliary properties. They are used by the RTFSync function and are not intended to be used directly by client applications.
        ///     </para>
        ///     <para>
        ///         Reference: Outlook 2013 MAPI Reference > Reference > Properties > PidTagRtfSyncBodyTag Canonical Property
        ///     </para>
        /// </remarks>
        public string RtfSyncBodyTag
        {
            get
            {
                return this.GetString(Constants.PidTagRtfSyncBodyTag);
            }

            set
            {
                this.SetString(Constants.PidTagRtfSyncBodyTag,value);
            }
        }

        /// <summary>
        ///     Gets or sets a count of the ignorable characters that appear before the significant characters of the message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The count of prefix characters does not include white space.
        ///     </para>
        ///     <para>
        ///         This property is a Rich Text Format (RTF) auxiliary property. RTF auxiliary properties are used by the RTFSync function and are not intended to be used directly by client applications.
        ///     </para>
        ///     <para>
        ///         Reference: Outlook 2013 MAPI Reference > Reference > Properties > PidTagRtfSyncPrefixCount Canonical Property
        ///     </para>
        /// </remarks>
        public int? RtfSyncPrefixCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRtfSyncPrefixCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRtfSyncPrefixCount,value);
            }
        }

        /// <summary>
        ///     Gets or sets a count of the ignorable characters that appear after the significant characters of the message.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         This property is a Rich Text Format (RFT) auxiliary property. These properties are used by the RTFSync function and are not intended to be used directly by client applications.
        ///     </para>
        ///     <para>
        ///         Reference: Outlook 2013 MAPI Reference > Reference > Properties > PidTagRtfSyncTrailingCount Canonical Property
        ///     </para>
        /// </remarks>
        public int? RtfSyncTrailingCount
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagRtfSyncTrailingCount);
            }

            set
            {
                this.SetInteger32(Constants.PidTagRtfSyncTrailingCount,value);
            }
        }

        #endregion

        #region MS-OXOMSG

        /// <summary>
        ///     Gets or sets the sending mailbox owner's e-mail address type, as specified by the AddressType field of the
        ///     RecipientRow structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.48 PidTagSenderAddressType Property
        /// </remarks>
        public string SenderAddressType
        {
            get
            {
                return this.GetString(Constants.PidTagSenderAddressType);
            }
            set
            {
                this.SetString(Constants.PidTagSenderAddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets the sending mailbox owner's e-mail address, as specified by the EmailAddress field of the RecipientRow
        ///     structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.49 PidTagSenderEmailAddress Property
        /// </remarks>
        public virtual string SenderEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagSenderEmailAddress);
            }
            set
            {
                this.SetString(Constants.PidTagSenderEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book EntryID that contains the sending mailbox owner's address book EntryID, as specified
        ///     by the address book EntryID.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.50 PidTagSenderEntryId Property
        /// </remarks>
        public byte[] SenderEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagSenderEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagSenderEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the sending mailbox owner's display name, as specified by the DisplayName field of the RecipientRow
        ///     structure.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.51 PidTagSenderName Property
        /// </remarks>
        public virtual string SenderName
        {
            get
            {
                return this.GetString(Constants.PidTagSenderName);
            }
            set
            {
                this.SetString(Constants.PidTagSenderName, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book search key that contains a binary-comparable key computed by concatenating the value
        ///     of
        ///     the sending mailbox owner's AddressType property and EmailAddress property with a colon in between (for example,
        ///     &lt;TYPE&gt;:&lt;E_MAIL ADDRESS&gt;),
        ///     as specified by the SearchKey field of the RecipientRow structure ([MS-OXCDATA] section 2.8.3.2)..
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.52 PidTagSenderSearchKey Property
        /// </remarks>
        public byte[] SenderSearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagSenderSearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagSenderSearchKey, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Simple Mail Transfer Protocol (SMTP) e-mail address format of the e-mail address of the sending
        ///     mailbox owner.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.53 PidTagSenderSmtpAddress Property
        /// </remarks>
        public string SenderSmtpAddress
        {
            get
            {
                return this.GetString(Constants.PidTagSenderSmtpAddress);
            }
            set
            {
                this.SetString(Constants.PidTagSenderSmtpAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an e-mail address type for the end user represented by the sending mailbox owner.
        /// </summary>
        /// <remarks>
        ///     If the sending mailbox owner is sending on his or her own behalf, this property MUST be set to the value of the
        ///     SenderAddressType property (section 2.2.1.48).
        ///     Reference: MS-OXOMSG 2.2.1.54 PidTagSentRepresentingAddressType Property
        /// </remarks>
        public string SentRepresentingAddressType
        {
            get
            {
                return this.GetString(Constants.PidTagSentRepresentingAddressType);
            }
            set
            {
                this.SetString(Constants.PidTagSentRepresentingAddressType, value);
            }
        }

        /// <summary>
        ///     Gets or sets an an e-mail address, as specified by the EmailAddress field of the RecipientRow structure,
        ///     for the end user who is represented by the sending mailbox owner.
        /// </summary>
        /// <remarks>
        ///     If a sending mailbox owner is sending on his or her own behalf, this property is set to the value of the
        ///     SenderEmailAddress property.
        ///     Reference: MS-OXOMSG 2.2.1.55 PidTagSentRepresentingEmailAddress Property
        /// </remarks>
        public virtual string SentRepresentingEmailAddress
        {
            get
            {
                return this.GetString(Constants.PidTagSentRepresentingEmailAddress);
            }
            set
            {
                this.SetString(Constants.PidTagSentRepresentingEmailAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an e-mail address, as specified by the EmailAddress field of the RecipientRow structure,
        ///     for the end user who is represented by the sending mailbox owner.
        /// </summary>
        /// <remarks>
        ///     If a sending mailbox owner is sending on his or her own behalf, this property is set to the value of the
        ///     SenderEmailAddress property.
        ///     Reference: MS-OXOMSG 2.2.1.56 PidTagSentRepresentingEntryId Property
        /// </remarks>
        public byte[] SentRepresentingEntryId
        {
            get
            {
                return this.GetBinary(Constants.PidTagSentRepresentingEntryId);
            }
            set
            {
                this.SetBinary(Constants.PidTagSentRepresentingEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name for the end user who is represented by the sending mailbox owner.
        /// </summary>
        /// <remarks>
        ///     If a sending mailbox owner is sending on his or her own behalf, this property MUST be set to the value of the
        ///     SenderName property.
        ///     Reference: MS-OXOMSG 2.2.1.57 PidTagSentRepresentingName Property
        /// </remarks>
        public virtual string SentRepresentingName
        {
            get
            {
                return this.GetString(Constants.PidTagSentRepresentingName);
            }
            set
            {
                this.SetString(Constants.PidTagSentRepresentingName, value);
            }
        }



        /// <summary>
        ///     Gets or sets the SMTP e-mail address of the end user who is represented by the sending mailbox owner.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOMSG 2.2.1.59 PidTagSentRepresentingSmtpAddress Property
        /// </remarks>
        public string SentRepresentingSmtpAddress
        {
            get
            {
                return this.GetString(Constants.PidTagSentRepresentingSmtpAddress);
            }
            set
            {
                this.SetString(Constants.PidTagSentRepresentingSmtpAddress, value);
            }
        }

        /// <summary>
        ///     Gets or sets an address book search key, as specified by the SearchKey field of the RecipientRow structure,
        ///     that contains a binary-comparable key that represents the end user who is represented by the sending mailbox owner.
        /// </summary>
        /// <remarks>
        ///     If a sending mailbox owner sends on his or her own behalf, this property is set to the value of the SenderSearchKey
        ///     property.
        ///     Reference: MS-OXOMSG 2.2.1.58 PidTagSentRepresentingSearchKey Property
        /// </remarks>
        public byte[] SentRepresentingSearchKey
        {
            get
            {
                return this.GetBinary(Constants.PidTagSentRepresentingSearchKey);
            }
            set
            {
                this.SetBinary(Constants.PidTagSentRepresentingSearchKey, value);
            }
        }

        

        #endregion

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
                return this.GetString(PropertySetIdentifier.Common, Constants.PidLidMileage);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Common, Constants.PidLidMileage, value);
            }
        }

        /// <summary>
        /// Gets or sets the attachments value.
        /// </summary>
        public virtual IList<MapiAttachment> Attachments
        {
            get
            {
                return this.attachments;
            }
            
        }

        /// <summary>
        /// Gets or sets the recipients value.
        /// </summary>
        public virtual IList<IMapiRecipient> Recipients
        {
            get
            {
                return this.recipients;
            }
            
        }
    }
}
