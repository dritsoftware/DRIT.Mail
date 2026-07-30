namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
///     Abstract base class for PST message store implementations, providing access to the
///     store-level properties (display name, special folder entry IDs, password hash, etc.).
/// </summary>
public abstract class AbstractPstMessageStore
    {
        private AbstractPropertyContextMapiPropertyReaderWriter _propertyContextMapiPropertyReaderWriter;

        /// <summary>
        ///     Gets or sets the entry identifier of the Common Views special folder.
        /// </summary>
        public byte[] CommonViewsEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(Constants.PidTagCommonViewsEntryId);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagCommonViewsEntryId, value);
            }
        }

        /// <summary>
        ///     Display name of PST
        /// </summary>
        public string DisplayName
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetString(Constants.PidTagDisplayName);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetString(Constants.PidTagDisplayName, value);
            }
        }

        /// <summary>
        ///     Gets or sets the entry identifier for the folder where search results are typically created.
        /// </summary>
        /// <remarks>
        ///     Reference: Outlook 2013 MAPI Reference PidTagFinderEntryId Canonical Property
        /// </remarks>
        public byte[] FinderEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(Constants.PidTagFinderEntryId);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagFinderEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the entry identifier of the Inbox special folder.
        ///     [MS-PST] §2.4.3 — PR_IPM_INBOX_ENTRYID (0x35E1).
        /// </summary>
        public byte[] IpmInboxEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(Constants.PidTagIpmInboxEntryId);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagIpmInboxEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the entry identifier of the Outbox special folder.
        ///     [MS-PST] §2.4.3 — PR_IPM_OUTBOX_ENTRYID (0x35E2).
        /// </summary>
        public byte[] IpmOutboxEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(Constants.PidTagIpmOutboxEntryId);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagIpmOutboxEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the entry identifier of the root of the interpersonal message (IPM) folder subtree in the message store's folder tree.
        /// </summary>
        /// <remarks>
        ///     Reference: Outlook 2013 MAPI Reference PidTagIpmSubtreeEntryId Canonical Property
        /// </remarks>
        public byte[] IpmSubTreeEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(Constants.PidTagIpmSubTreeEntryId);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagIpmSubTreeEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the entry identifier of the standard interpersonal message (IPM) Deleted ByCanonicalName folder.
        /// </summary>
        /// <remarks>
        ///     Reference: Outlook 2013 MAPI Reference PidTagIpmWastebasketEntryId Canonical Property
        /// </remarks>
        public byte[] IpmWastebasketEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(Constants.PidTagIpmWastebasketEntryId);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagIpmWastebasketEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the entry identifier of the Sent Items special folder.
        ///     [MS-PST] §2.4.3 — PR_IPM_SENTMAIL_ENTRYID (0x35E4).
        /// </summary>
        public byte[] IpmSentMailEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(Constants.PidTagIpmSentMailEntryId);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagIpmSentMailEntryId, value);
            }
        }

        /// <summary>
        ///     Gets or sets the bitmask indicating which standard special folders exist in the PST.
        ///     [MS-PST] §2.4.3 — PR_VALID_FOLDER_MASK (0x35DF).
        /// </summary>
        public int? ValidFolderMask
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetInteger32(Constants.PidTagValidFolderMask);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetInteger32(Constants.PidTagValidFolderMask, value);
            }
        }

        /// <summary>
        ///     Gets or sets the property tag of the preferred body format for messages in this store.
        ///     [MS-PST] §2.4.3 — PR_PST_BEST_BODY_PROPTAG (0x661D).
        /// </summary>
        public int? PstBestBodyProptag
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetInteger32((ushort)PstPropertyTag.PidTagPstBestBodyProptag);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetInteger32((ushort)PstPropertyTag.PidTagPstBestBodyProptag, value);
            }
        }

        /// <summary>
        ///     Gets or sets the entry identifier of this store's own entry.
        /// </summary>
        public byte[] OwnStoreEntryId
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetBinary(MapiPropertyNames.PR_OWN_STORE_ENTRYID);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(MapiPropertyNames.PR_OWN_STORE_ENTRYID, value);
            }
        }

        /// <summary>
        ///     Gets or sets the CRC-32 password hash stored on the message store.
        ///     Set to <c>null</c> or <c>0</c> for no password.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-PST 2.4.3 — PidTagPstPassword (PR_PST_PASSWORD).
        /// </remarks>
        public int? PstPassword
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetInteger32((ushort) PstPropertyTag.PidTagPstPassword);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetInteger32((ushort)PstPropertyTag.PidTagPstPassword,value);
            }
        }

        /// <summary>
        ///     Record key. This is the Provider UID of this PST.
        /// </summary>
        public byte[] RecordKey
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter.GetValue(Constants.PidTagRecordKey);
            }

            set
            {
                this._propertyContextMapiPropertyReaderWriter.SetBinary(Constants.PidTagRecordKey, value);
            }
        }

        internal AbstractPropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get { return _propertyContextMapiPropertyReaderWriter; }
            set { _propertyContextMapiPropertyReaderWriter = value; }
        }

        /// <summary>
        ///     Persists the message store properties to the underlying PST.
        /// </summary>
        public void Write()
        {
            this._propertyContextMapiPropertyReaderWriter.Write();
        }
    }
}
