namespace DRIT.Mail.Pst.API
{
    using System;

    using DRIT.Mail.Mapi.Property;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Structures;

    /// <summary>
    ///     Provides a high-level view of the PST message store node, exposing display name, record key,
    ///     password hash, and folder entry-ID properties.
    /// </summary>
    public class MessageStore
    {
        /// <summary>
        ///     The default display name used for a new PST message store.
        /// </summary>
        public const string DefaultDisplayName = "Outlook Data File";

        /// <summary>
        ///     Value written to <see cref="PstPropertyTag.PidTagLatestPstEnsure"/> (0x66FA)
        ///     when creating a new message store. Reference: MS-PST 2.4.3 Message Store.
        /// </summary>
        private const int DefaultPstEnsureValue = 917521;

        /// <summary>
        ///     Value written to <see cref="PstPropertyTag.PidTagPstEnsure"/> (0x66FC)
        ///     when creating a new message store. The exact semantics are undocumented;
        ///     the value matches what Outlook writes and is required for compatibility.
        ///     Reference: MS-PST 2.4.3 Message Store.
        /// </summary>
        private const int DefaultPstEnsure2Value = 154481;

        private AbstractPstMessageStore _pstMessageStore;

        /// <summary>
        ///     Initialises a new instance of <see cref="MessageStore"/> wrapping the given low-level message store node.
        /// </summary>
        /// <param name="pstMessageStore">The underlying PST message store node.</param>
        public MessageStore(AbstractPstMessageStore pstMessageStore)
        {
            this._pstMessageStore = pstMessageStore;
        }

        /// <summary>
        ///     Creates a new Message Store on the specified PST Message Store.
        /// </summary>
        /// <param name="pstMessageStore">The underlying PST message store node to initialise.</param>
        /// <returns>A new <see cref="MessageStore"/> wrapping the initialised store.</returns>
        public static MessageStore Create(AbstractPstMessageStore pstMessageStore)
        {
            var messageStore = new MessageStore(pstMessageStore);
            messageStore._pstMessageStore.PropertyContextMapiPropertyReaderWriter.SetValue(Constants.PidTagReplVersionHistory,PropertyType.PtypBinary, Convert.FromBase64String("AQAAAN8TBxJ5up9GlRTYz93BeecBAAAA"));
            messageStore._pstMessageStore.PropertyContextMapiPropertyReaderWriter.SetInteger32(Constants.PidTagReplFlags,0);
            messageStore.DisplayName = DefaultDisplayName;
            messageStore.RecordKey = Guid.NewGuid();
            messageStore._pstMessageStore.PropertyContextMapiPropertyReaderWriter.SetInteger32(Constants.PidTagValidFolderMask, 201);
            messageStore.RootMailboxFolderNid = SpecialInternalNid.NID_IPM_SUBTREE;
            messageStore.SearchFolderNid = SpecialInternalNid.NID_FINDER;
            messageStore.DeletedItemsFolderNid = SpecialInternalNid.NID_IPM_WASTEBASKET;
            messageStore.CommonViewsNid = SpecialInternalNid.NID_COMMON_VIEWS;
            messageStore.PasswordHash = 0;
            messageStore._pstMessageStore.PropertyContextMapiPropertyReaderWriter.SetBoolean((ushort)PstPropertyTag.PidTagPstLrNoRestrictions, true);
            messageStore._pstMessageStore.PropertyContextMapiPropertyReaderWriter.SetInteger32((ushort)PstPropertyTag.PidTagLatestPstEnsure, DefaultPstEnsureValue);
            messageStore._pstMessageStore.PropertyContextMapiPropertyReaderWriter.SetInteger32((ushort)PstPropertyTag.PidTagPstEnsure, DefaultPstEnsure2Value);
            return messageStore;
        }

        /// <summary>
        ///     Copies all message store properties from <paramref name="otherPstMessageStore"/> into
        ///     <paramref name="thisPstMessageStore"/> and returns a <see cref="MessageStore"/> over the result.
        /// </summary>
        /// <param name="thisPstMessageStore">The destination message store node to write into.</param>
        /// <param name="otherPstMessageStore">The source message store node to copy from.</param>
        /// <returns>A new <see cref="MessageStore"/> wrapping the updated destination node.</returns>
        public static MessageStore From(AbstractPstMessageStore thisPstMessageStore, AbstractPstMessageStore otherPstMessageStore)
        {
            thisPstMessageStore.PropertyContextMapiPropertyReaderWriter.From(otherPstMessageStore.PropertyContextMapiPropertyReaderWriter);
            var messageStore = new MessageStore(thisPstMessageStore);
            return messageStore;
        }

        internal NodeID DeletedItemsFolderNid
        {
            get
            {
                return new PstEntryId(this.PstMessageStore.IpmWastebasketEntryId).Nid;
            }

            set
            {
                var entryId = new PstEntryId(this.EnsureRecordKey(), value);
                this.PstMessageStore.IpmWastebasketEntryId = entryId.ToByteArray();
            }
        }


        /// <summary>
        ///     Display name of PST
        /// </summary>
        public string DisplayName
        {
            get
            {
                return this.PstMessageStore.DisplayName;
            }

            set
            {
                this.PstMessageStore.DisplayName = value;
            }
        }

        internal NodeID CommonViewsNid
        {
            get
            {
                return new PstEntryId(this.PstMessageStore.CommonViewsEntryId).Nid;
            }

            set
            {
                var entryId = new PstEntryId(this.EnsureRecordKey(), value);
                this.PstMessageStore.CommonViewsEntryId = entryId.ToByteArray();
            }
        }

        /// <summary>
        ///     Gets or sets the CRC-32 password hash stored in the message store.
        ///     Set to <c>0</c> for no password.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-PST 2.4.3 Message Store — PidTagPstPassword (PR_PST_PASSWORD)
        /// </remarks>
        public int? PasswordHash
        {
            get
            {
                return this.PstMessageStore.PstPassword;
            }

            set
            {
                this.PstMessageStore.PstPassword = value;
            }
        }

        /// <summary>
        ///     Gets or sets the GUID that uniquely identifies this message store.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXCPRPT 2.2.1.8 PidTagRecordKey Property
        /// </remarks>
        public Guid? RecordKey
        {
            get
            {
                var value = this.PstMessageStore.RecordKey;
                if (value == null)
                {
                    return null;
                }

                return new Guid(value); 
            }

            set
            {
                this.PstMessageStore.RecordKey = value.Value.ToByteArray();
            }
        }

        /// <summary>
        ///     Returns the existing <see cref="RecordKey"/>, or generates and persists a new one if it is not yet set.
        /// </summary>
        /// <returns>The current or newly generated record key <see cref="Guid"/>.</returns>
        public Guid EnsureRecordKey()
        {
            if (!this.RecordKey.HasValue)
            {
                this.RecordKey = Guid.NewGuid();
            }

            return this.RecordKey.Value;
        }

        internal NodeID RootMailboxFolderNid
        {
            get
            {
                return new PstEntryId(this.PstMessageStore.IpmSubTreeEntryId).Nid;
            }

            set
            {
                var entryId = new PstEntryId(this.EnsureRecordKey(), value);
                this.PstMessageStore.IpmSubTreeEntryId = entryId.ToByteArray();
            }
        }

        internal NodeID SearchFolderNid
        {
            get
            {
                return new PstEntryId(this.PstMessageStore.FinderEntryId).Nid;
            }

            set
            {
                var entryId = new PstEntryId(this.EnsureRecordKey(), value);
                this.PstMessageStore.FinderEntryId = entryId.ToByteArray();
            }
        }

        internal PstEntryId SubTreeEntryId
        {
            get
            {
                var value = this.PstMessageStore.IpmSubTreeEntryId;
                if (value == null)
                {
                    return null;
                }
                return new PstEntryId(this.PstMessageStore.IpmSubTreeEntryId);
            }
        }

        internal AbstractPstMessageStore PstMessageStore
        {
            get { return this._pstMessageStore; }
        }

        /// <summary>
        ///     Persists the message store properties to the underlying PST.
        /// </summary>
        public void Write()
        {
            this.PstMessageStore.Write();
        }
    }
}
