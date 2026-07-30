namespace DRIT.Mail.Pst.NDBLayer
{
    /// <summary>
    /// <para>Different node types found in a PST file</para>
    /// <para>[MS-PST] 2.2.2.1</para>
    /// </summary>
    internal enum NidType : uint
    {
        /// <summary>
        ///     Heap node
        /// </summary>
        NID_TYPE_HID = 0x00,

        /// <summary>
        ///     Internal node (section 2.4.1)
        /// </summary>
        NID_TYPE_INTERNAL = 0x01,

        /// <summary>
        ///     Normal Folder object (PC)
        /// </summary>
        NID_TYPE_NORMAL_FOLDER = 0x02,

        /// <summary>
        ///     Search Folder object (PC)
        /// </summary>
        NID_TYPE_SEARCH_FOLDER = 0x03,

        /// <summary>
        ///     Normal Message object (PC)
        /// </summary>
        NID_TYPE_NORMAL_MESSAGE = 0x04,

        /// <summary>
        ///     Attachment object (PC)
        /// </summary>
        NID_TYPE_ATTACHMENT = 0x05,

        /// <summary>
        ///     Queue of changed objects for search Folder objects
        /// </summary>
        NID_TYPE_SEARCH_UPDATE_QUEUE = 0x06,

        /// <summary>
        ///     Defines the search criteria for a search Folder object
        /// </summary>
        NID_TYPE_SEARCH_CRITERIA_OBJECT = 0x07,

        /// <summary>
        ///     Folder associated information (FAI)
        /// </summary>
        NID_TYPE_ASSOC_MESSAGE = 0x08,

        NID_TYPE_STORAGE = 0x09,

        /// <summary>
        ///     Internal, persisted view-related
        /// </summary>
        NID_TYPE_CONTENTS_TABLE_INDEX = 0x0A,

        /// <summary>
        ///     Receive Folder object (Inbox)
        /// </summary>
        NID_TYPE_RECEIVE_FOLDER_TABLE = 0x0B,

        /// <summary>
        ///     Outbound queue (Outbox)
        /// </summary>
        NID_TYPE_OUTGOING_QUEUE_TABLE = 0x0C,

        /// <summary>
        ///     Hierarchy table (TC)
        /// </summary>
        NID_TYPE_HIERARCHY_TABLE = 0x0D,

        /// <summary>
        ///     Contents table (TC)
        /// </summary>
        NID_TYPE_CONTENTS_TABLE = 0x0E,

        /// <summary>
        ///     FAI contents table (TC)
        /// </summary>
        NID_TYPE_ASSOC_CONTENTS_TABLE = 0x0F,

        /// <summary>
        ///     Contents table (TC) of a search Folder object
        /// </summary>
        NID_TYPE_SEARCH_CONTENTS_TABLE = 0x10,

        /// <summary>
        ///     Attachment table (TC)
        /// </summary>
        NID_TYPE_ATTACHMENT_TABLE = 0x11,

        /// <summary>
        ///     NID_TYPE_RECIPIENT_TABLE
        /// </summary>
        NID_TYPE_RECIPIENT_TABLE = 0x12,

        /// <summary>
        ///     Internal, persisted view-related
        /// </summary>
        NID_TYPE_SEARCH_TABLE_INDEX = 0x13,

        NID_TYPE_CONTENTS_SMP = 0x14,

        NID_TYPE_ASSOCIATED_CONTENTS_SMP = 0x15,

        NID_TYPE_CHANGE_HISTORY_TABLE = 0x16,

        NID_TYPE_TOMBSTONE_TABLE = 0x17,

        NID_TYPE_TOMBSTONE_DATE_TABLE = 0x18,

        NID_TYPE_LREP_DUPS_TABLE = 0x19,

        NID_TYPE_FOLDER_PATH_TOMBSTONE_TABLE = 0x1A,

        NID_TYPE_LTP = 0x1F,

        NID_TYPE_MAX = 0x20,

    }
}
