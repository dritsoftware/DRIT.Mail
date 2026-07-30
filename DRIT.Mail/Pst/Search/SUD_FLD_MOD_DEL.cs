namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that a Folder object has been added or moved.
    /// </summary>
    internal struct SUD_FLD_MOD_DEL
    {
        /// <summary>
        ///    NID of the Folder object that was modified or deleted. 
        /// </summary>
        public uint nidFld;

        /// <summary>
        ///     Reserved; MUST be set to zero.
        /// </summary>
        public uint dwReserved;
    }
}
