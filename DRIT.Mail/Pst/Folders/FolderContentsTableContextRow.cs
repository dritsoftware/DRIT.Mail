namespace DRIT.Mail.Pst.Folders
{
    using System;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents a row in the Contents Table
    /// </summary>
    /// <remarks>     
    ///     Reference: 2.4.4.5.1 Contents Table Template
    /// </remarks>
    internal class FolderContentsTableContextRow : AbstractTableContextRow
    {

        public FolderContentsTableContextRow(TableContextReaderWriter tableContext, TableRow tableRow)
            : base(tableContext,tableRow)
        {

        }

        /// <summary>
        ///     Gets or sets a value which is set by the server to the current time (in UTC) when the e-mail message is submitted.
        /// </summary>
        /// <remarks>
        ///     <para>Reference: MS-OXOMSG 2.2.3.11 PidTagClientSubmitTime Property</para>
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
        ///     Gets or sets an unchanging copy of the original subject.
        ///     The property is set to the same value as the NormalizedSubject property on an E-mail object when it is submitted. 
        /// </summary>
        /// <remarks>
        ///      This is basically the subject from which Fwd:, Re, etc. has been removed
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
        ///     Gets or sets a list of Cc recipient display names, separated by semicolons, if an e-mail message has Cc recipients. 
        ///     Otherwise, this property contains an empty string, as specified in [MS-OXCMSG] section 3.2.5.2.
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
        ///     Gets or sets a list of the primary recipient display names, separated by semicolons, if an e-mail message has primary recipients. 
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
        ///     Gets or sets the importance value.
        /// </summary>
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
        ///     Gets or sets the temporary flags.
        /// </summary>
        public int? ItemTemporaryFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagItemTemporaryFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagItemTemporaryFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the last modification time of message.
        /// </summary>
        public DateTime? LastModificationTime
        {
            get
            {
                return this.GetNullableTime(Constants.PidTagLastModificationTime);
            }

            set
            {
                this.SetTime(Constants.PidTagLastModificationTime, value);
            }
        }

        /// <summary>
        ///   Gets or sets the ltp row id value.
        /// </summary>
        public int? LtpRowId
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagLtpRowId);
            }

            set
            {
                this.SetInteger32(Constants.PidTagLtpRowId, value);
            }
        }

        /// <summary>
        ///   Gets or sets the LTP Row Version..  
        /// </summary>
        public int? LtpRowVer
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagLtpRowVer);
            }

            set
            {
                this.SetInteger32(Constants.PidTagLtpRowVer, value);
            }
        }

        /// <summary>
        ///    Gets or sets a value indicating that the receiving mailbox owner is a Cc recipient of an e-mail message.
        /// </summary>
        /// <remarks>
        ///     If this property is present, it is set to either 0x01, in which case the receiving mailbox owner is specifically named as a 
        ///     Cc recipient of an e-mail message and is not part of a distribution list; or 0x00, in which case the 
        ///     receiving mailbox owner is not a Cc recipient of an e-mail message. The default is 0x00.
        ///     <para>Reference: 2.2.1.18 MS-OXOMSG PidTagMessageCcMe Property</para>    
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
        ///     Gets or sets the message class value.
        /// </summary>
        public string MessageClass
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
        ///     Gets or sets a value which is set by the server to the current time (in UTC) when it receives a message.
        /// </summary>
        /// <remarks>
        ///     <para>Reference: MS-OXOMSG 2.2.3.9 PidTagMessageDeliveryTime Property</para>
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
        ///     Gets or sets a value indicating that the receiving mailbox owner is one of the primary recipients of an e -mail message.
        /// </summary>
        /// <remarks>
        ///     If this property is present, it is set to either 0x01, in which case, the receiving mailbox owner is 
        ///     specifically named as a primary recipient of an e-mail message and is not part of a distribution 
        ///     list; or 0x00, in which case the receiving mailbox owner is not a primary recipient of an e-mail 
        ///     message. The default is 0x00.
        ///     <para>
        ///         Reference: 2.2.1.17 PidTagMessageToMe Property
        ///     </para>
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
        ///     Gets or sets the Replication Change Number.
        /// </summary>
        public long? ReplChangenum
        {
            get
            {
                return this.GetNullableInteger64(Constants.PidTagReplChangenum);
            }

            set
            {
                this.SetInteger64(Constants.PidTagReplChangenum, value);
            }
        }

        /// <summary>
        ///     Gets or sets the replication item ID information.
        /// </summary>
        public byte[] ReplCopiedfromItemid
        {
            get
            {
                return this.GetBinary(Constants.PidTagReplCopiedfromItemid);
            }

            set
            {
                this.SetBinary(Constants.PidTagReplCopiedfromItemid, value);
            }
        }

        /// <summary>
        ///     Gets or sets the replication version information.
        /// </summary>
        public byte[] ReplCopiedfromVersionhistory
        {
            get
            {
                return this.GetBinary(Constants.PidTagReplCopiedfromVersionhistory);
            }

            set
            {
                this.SetBinary(Constants.PidTagReplCopiedfromVersionhistory, value);
            }
        }

        /// <summary>
        ///     Gets or sets the replication flags.
        /// </summary>
        public int? ReplFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagReplFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagReplFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Replication Item ID.
        /// </summary>
        public int? ReplItemid
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagReplItemid);
            }

            set
            {
                this.SetInteger32(Constants.PidTagReplItemid, value);
            }
        }

        /// <summary>
        ///     Gets or sets the Replication Version History.
        /// </summary>
        public byte[] ReplVersionHistory
        {
            get
            {
                return this.GetBinary(Constants.PidTagReplVersionHistory);
            }

            set
            {
                this.SetBinary(Constants.PidTagReplVersionHistory, value);
            }
        }

        /// <summary>
        ///     Gets or sets the secure submit flags value.
        /// </summary>
        public int? SecureSubmitFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagSecureSubmitFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagSecureSubmitFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the display name for the end user who is represented by the sending mailbox owner.
        /// </summary>
        /// <remarks>
        ///     If a sending mailbox owner is sending on his or her own behalf, this property MUST be set to the value of the SenderName property.
        ///     
        ///     Reference: MS-OXOMSG 2.2.1.57 PidTagSentRepresentingName Property
        /// </remarks>
        public string SentRepresentingName
        {
            get
            {
                return this.GetString(Constants.PidTagSentRepresentingName);
            }

            set
            {
                this.SetString(Constants.PidTagSentRepresentingName,value);
            }
        }

        /// <summary>
        ///     Gets or sets the sensitivity value.
        /// </summary>
        public int? Sensitivity
        {
            get
            {
                return this.GetInteger32(Constants.PidTagSensitivity);
            }

            set
            {
                this.SetInteger32(Constants.PidTagSensitivity, value);
            }
        }

        /// <summary>
        ///     Gets or sets the subject value.
        /// </summary>
        public string Subject
        {
            get
            {
                
                return this.GetString(Constants.PidTagSubject);
            }

            set
            {
                this.SetString(Constants.PidTagSubject, value);
            }
        }
    }
}
