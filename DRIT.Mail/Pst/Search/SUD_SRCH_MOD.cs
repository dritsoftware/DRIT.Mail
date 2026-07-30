namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that a search Folder object has been modified.
    /// </summary>
    internal struct SUD_SRCH_MOD
    {
        /// <summary>
        ///    NID of the search Folder object that was modified. 
        /// </summary>
        public uint nidSrch;

        /// <summary>
        ///     Reserved; MUST be set to zero.
        /// </summary>
        public uint dwReserved;
    }
}
