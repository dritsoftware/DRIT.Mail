namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that a Message object has been added, modified or deleted. This 
    ///     structure has the following format.
    /// </summary>
    internal struct SUD_MSG_ADD_MOD_DEL
    {
        /// <summary>
        ///    NID of the parent Folder object into which the Message object is added, 
        ///    modified, or deleted. 
        /// </summary>
        public uint nidParent;

        /// <summary>
        ///    NID of the Message object that was added, modified, or deleted. 
        /// </summary>
        public uint nidMsg;
    }
}
