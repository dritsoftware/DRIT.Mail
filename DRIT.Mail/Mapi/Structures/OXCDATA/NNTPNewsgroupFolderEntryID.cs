namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    /// <summary>
    ///     The NNTP Newsgroup Folder EntryID structure identifies a newsgroup folder in a public message store.
    ///     2.2.2 NNTP Newsgroup Folder EntryID Structure
    /// </summary>
    internal struct NNTPNewsgroupFolderEntryID
    {
        /// <summary>
        ///     This value MUST be set to 0x00000000. Bits in this field indicate under what circumstances a short-term EntryID is valid. 
        ///     However, in any EntryID stored in a property value, these 4 bytes MUST be zero indicating a long-term EntryID.
        /// </summary>
        public uint Flags;

        /// <summary>
        ///     The identifier for the provider that created the EntryID. 
        ///     The value is used to route EntryIDs to the correct provider and MUST be set to %x38.A1.BB.10.05.E5.10.1A.A1.BB.08.00.2B.2A.56.C2.
        /// </summary>
        public byte[] ProviderUID;

        /// <summary>
        ///     Folder is a public newsgroup folder. This value MUST be set to 0x000C.
        /// </summary>
        public ushort FolderType;

        /// <summary>
        ///     The name of the newsgroup formatted as a null-terminated string of 8-bit characters.
        /// </summary>
        public string NewsgroupName;
    }
}
