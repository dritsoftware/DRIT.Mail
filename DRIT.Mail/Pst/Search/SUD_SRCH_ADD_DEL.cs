namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that a search Folder object has been added or deleted.
    /// </summary>
    internal struct SUD_SRCH_ADD_DEL
    {
        /// <summary>
        ///    NID of the search Folder object that was added or deleted. 
        /// </summary>
        public uint nidSrch;

    }
}
