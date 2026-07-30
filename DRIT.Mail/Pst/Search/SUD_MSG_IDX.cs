namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that a Message object was successfully indexed.
    /// </summary>
    internal struct SUD_MSG_IDX
    {
        /// <summary>
        ///    NID of the Message object that was indexed. 
        /// </summary>
        public uint nidMsg;
    }
}
