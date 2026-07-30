namespace DRIT.Mail.Pst.NDBLayer
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal enum SpecialInternalNid : uint
    {
        /// <summary>
        ///     Message store node (section 2.4.3).
        /// </summary>
        NID_MESSAGE_STORE = 0x21,

        /// <summary>
        ///     Named Properties Map (section 2.4.7).
        /// </summary>
        NID_NAME_TO_ID_MAP = 0x61,

        /// <summary>
        ///     Special template node for an empty Folder object.
        /// </summary>
        NID_NORMAL_FOLDER_TEMPLATE = 0xA1,

        /// <summary>
        ///     Special template node for an empty search Folder object.
        /// </summary>
        NID_SEARCH_FOLDER_TEMPLATE = 0xC1,

        /// <summary>
        ///     Root Mailbox Folder object of PST.
        /// </summary>
        NID_ROOT_FOLDER = 0x122,

        /// <summary>
        ///     Root Mailbox Folder (IPM_SUBTREE) — default special folder NID used when
        ///     creating a new message store. Reference: MS-PST 2.4.3 Message Store.
        /// </summary>
        NID_IPM_SUBTREE = 0x8022,

        /// <summary>
        ///     Search Root (Finder) folder — default special folder NID used when
        ///     creating a new message store. Reference: MS-PST 2.4.3 Message Store.
        /// </summary>
        NID_FINDER = 0x8042,

        /// <summary>
        ///     Deleted Items (IPM_WASTEBASKET) folder — default special folder NID used
        ///     when creating a new message store. Reference: MS-PST 2.4.3 Message Store.
        /// </summary>
        NID_IPM_WASTEBASKET = 0x8062,

        /// <summary>
        ///     Common Views folder — default special folder NID used when creating a
        ///     new message store. Reference: MS-PST 2.4.3 Message Store.
        /// </summary>
        NID_COMMON_VIEWS = 0x80C2,

        NID_ROOT_HIERARCHY_TABLE = 0x12D,

        NID_ROOT_CONTENTS_TABLE = 0x12E,

        NID_ROOT_ASSOC_CONTENTS_TABLE = 0x12F,

        /// <summary>
        ///     Queue of Pending Search-related updates.
        /// </summary>
        NID_SEARCH_MANAGEMENT_QUEUE = 0x1E1,

        /// <summary>
        ///     Folder object NIDs with active Search activity.
        /// </summary>
        NID_SEARCH_ACTIVITY_LIST = 0x201,

        NID_SEARCH_DOMAIN_ALTERNATIVE = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x12 << 5),

        /// <summary>
        ///     Global list of all Folder objects that are referenced by any Folder object's Search Criteria.
        /// </summary>
        NID_SEARCH_DOMAIN_OBJECT = 0x261,

        /// <summary>
        ///     Search Gatherer Queue (section 2.4.8.5.1).
        /// </summary>
        NID_SEARCH_GATHERER_QUEUE = 0x281,

        /// <summary>
        ///     Search Gatherer Descriptor (section 2.4.8.5.2).
        /// </summary>
        NID_SEARCH_GATHERER_DESCRIPTOR = 0x2A1,

        NID_TABLE_REBUILD_QUEUE = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x17 << 5),

        NID_JUNK_MAIL_PIHSL = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x18 << 5),

        NID_SEARCH_GATHERER_FOLDER_QUEUE = 0x321,

        NID_TC_SUB_PROPS = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x27 << 5),

        NID_INDEX_TEMPLATE = 0x30,

        NID_HIERARCHY_TABLE_TEMPLATE = (NidType.NID_TYPE_HIERARCHY_TABLE & NodeID.NidTypeMask) | (NID_INDEX_TEMPLATE << 5),

        NID_CONTENTS_TABLE_TEMPLATE = (NidType.NID_TYPE_CONTENTS_TABLE & NodeID.NidTypeMask) | (NID_INDEX_TEMPLATE << 5),

        NID_ASSOCIATED_CONTENTS_TABLE_TEMPLATE =
            (NidType.NID_TYPE_ASSOC_CONTENTS_TABLE & NodeID.NidTypeMask) | (NID_INDEX_TEMPLATE << 5),

        NID_SEARCH_CONTENTS_TABLE_TEMPLATE =
            (NidType.NID_TYPE_SEARCH_CONTENTS_TABLE & NodeID.NidTypeMask) | (NID_INDEX_TEMPLATE << 5),

        NID_SMP_TEMPLATE = (NidType.NID_TYPE_CONTENTS_SMP & NodeID.NidTypeMask) | (NID_INDEX_TEMPLATE << 5),

        NID_TOMBSTONE_TABLE_TEMPLATE = (NidType.NID_TYPE_TOMBSTONE_TABLE & NodeID.NidTypeMask) | (NID_INDEX_TEMPLATE << 5),

        NID_LREP_DUPS_TABLE_TEMPLATE = (NidType.NID_TYPE_LREP_DUPS_TABLE & NodeID.NidTypeMask) | (NID_INDEX_TEMPLATE << 5),

        NID_RECEIVE_FOLDERS = (NidType.NID_TYPE_RECEIVE_FOLDER_TABLE & NodeID.NidTypeMask) | (0x31 << 5),

        NID_OUTGOING_QUEUE = (NidType.NID_TYPE_OUTGOING_QUEUE_TABLE & NodeID.NidTypeMask) | (0x32 << 5),

        NID_ATTACHMENT_TABLE = (NidType.NID_TYPE_ATTACHMENT_TABLE & NodeID.NidTypeMask) | (0x33 << 5),

        NID_RECIPIENT_TABLE = (NidType.NID_TYPE_RECIPIENT_TABLE & NodeID.NidTypeMask) | (0x34 << 5),

        NID_CHANGE_HISTORY_TABLE = (NidType.NID_TYPE_CHANGE_HISTORY_TABLE & NodeID.NidTypeMask) | (0x35 << 5),

        NID_TOMBSTONE_TABLE = (NidType.NID_TYPE_TOMBSTONE_TABLE & NodeID.NidTypeMask) | (0x36 << 5),

        NID_TOMBSTONE_DATE_TABLE = (NidType.NID_TYPE_TOMBSTONE_DATE_TABLE & NodeID.NidTypeMask) | (0x37 << 5),

        NID_ALL_MESSAGE_SEARCH_FOLDER = (NidType.NID_TYPE_SEARCH_FOLDER & NodeID.NidTypeMask) | (0x39 << 5),
        //!< \deprecated The GUST
        NID_ALL_MESSAGE_SEARCH_CONTENTS = (NidType.NID_TYPE_SEARCH_CONTENTS_TABLE & NodeID.NidTypeMask) | (0x39 << 5),

        NID_LREP_GMP = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x40 << 5),

        NID_LREP_FOLDERS_SMP = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x41 << 5),

        NID_LREP_FOLDERS_TABLE = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x42 << 5),

        NID_FOLDER_PATH_TOMBSTONE_TABLE = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x43 << 5),

        NID_HST_HMP = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x60 << 5),

        NID_INDEX_PRV_PUB_BASE = 0x100,

        NID_PUB_ROOT_FOLDER = (NidType.NID_TYPE_NORMAL_FOLDER & NodeID.NidTypeMask) | ((0x100 + 0) << 5),

        NID_PRV_ROOT_FOLDER = (NidType.NID_TYPE_NORMAL_FOLDER & NodeID.NidTypeMask) | ((0x100 + 5) << 5),

        NID_cRITERR_NOTIFICATION = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x3FD << 5),

        NID_OBJECT_NOTIFICATION = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x3FE << 5),

        NID_NEWEMAIL_NOTIFICATION = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x3FF << 5),

        NID_EXTENDED_NOTIFICATION = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x400 << 5),

        NID_INDEXING_NOTIFICATION = (NidType.NID_TYPE_INTERNAL & NodeID.NidTypeMask) | (0x401 << 5),

        EC1 = 0xEC1
    }
}
