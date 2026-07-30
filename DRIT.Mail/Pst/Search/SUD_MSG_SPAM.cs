namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that an incoming Message object had been determined to be spam.
    /// </summary>
    internal struct SUD_MSG_SPAM
    {
        /// <summary>
        ///    NID of the parent Folder object that contains the spam Message object. 
        /// </summary>
        public uint nidParent;

        /// <summary>
        ///    NID of the Message object being identified as spam. 
        /// </summary>
        public uint nidMsg;
    }
}
