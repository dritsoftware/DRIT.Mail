namespace DRIT.Mail.Pst.Folders
{
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represents a row in the Associated Contents Table
    /// </summary>
    /// <remarks>     
    ///     Reference: 2.4.4.6.1 FAI Contents Table Template
    /// </remarks>
    internal class FolderAssociatedContentsTableContextRow : AbstractTableContextRow
    {

        public FolderAssociatedContentsTableContextRow(TableContextReaderWriter tableContext, TableRow tableRow)
            : base(tableContext, tableRow)
        {

        }

        /// <summary>
        ///     Gets or sets the display name of sub-Folder object.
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
        ///     Gets or sets the offline address book name value.
        /// </summary>
        public string OfflineAddressBookName
        {
            get
            {
                return this.GetString(Constants.PidTagOfflineAddressBookName);
            }

            set
            {
                this.SetString(Constants.PidTagOfflineAddressBookName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the offline address book truncated properties value.
        /// </summary>
        public int[] OfflineAddressBookTruncatedProperties
        {
            get
            {
                return this.GetMultipleInteger32(Constants.PidTagOfflineAddressBookTruncatedProperties);
            }

            set
            {
                this.SetMultipleInteger32(Constants.PidTagOfflineAddressBookTruncatedProperties, value);
            }
        }

        /// <summary>
        ///     Gets or sets whether to send recall report.
        /// </summary>
        public bool? SendOutlookRecallReport
        {
            get
            {
                return this.GetNullableBoolean(Constants.PidTagSendOutlookRecallReport);
            }

            set
            {
                this.SetBoolean(Constants.PidTagSendOutlookRecallReport, value);
            }
        }

        /// <summary>
        ///     Gets or sets the view descriptor flags value.
        /// </summary>
        public int? ViewDescriptorFlags
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagViewDescriptorFlags);
            }

            set
            {
                this.SetInteger32(Constants.PidTagViewDescriptorFlags, value);
            }
        }

        /// <summary>
        ///     Gets or sets the view descriptor link.
        /// </summary>
        public byte[] ViewDescriptorLinkTo
        {
            get
            {
                return this.GetBinary(Constants.PidTagViewDescriptorLinkTo);
            }

            set
            {
                this.SetBinary(Constants.PidTagViewDescriptorLinkTo, value);
            }
        }

        /// <summary>
        ///     Gets or sets the view descriptor name value.
        /// </summary>
        public string ViewDescriptorName
        {
            get
            {
                return this.GetString(Constants.PidTagViewDescriptorName);
            }

            set
            {
                this.SetString(Constants.PidTagViewDescriptorName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the view descriptor version value.
        /// </summary>
        public int? ViewDescriptorVersion
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagViewDescriptorVersion);
            }

            set
            {
                this.SetInteger32(Constants.PidTagViewDescriptorVersion, value);
            }
        }

        /// <summary>
        ///     Gets or sets the view descriptor folder object.
        /// </summary>
        public byte[] ViewDescriptorViewFolder
        {
            get
            {
                return this.GetBinary(Constants.PidTagViewDescriptorViewFolder);
            }

            set
            {
                this.SetBinary(Constants.PidTagViewDescriptorViewFolder, value);
            }
        }
    }
}
