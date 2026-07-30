namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that a Folder object has been added or moved.
    /// </summary>
    internal struct SUD_FLD_ADD_MOV
    {
        /// <summary>
        ///    NID of the parent Folder object into which the Message object is added or moved. 
        /// </summary>
        public uint nidParent;

        /// <summary>
        ///    NID of the Folder object that was added or moved. 
        /// </summary>
        public uint nidMsg;

        /// <summary>
        ///     Reserved; MUST be set to zero.
        /// </summary>
        public uint dwReserved1;

        /// <summary>
        ///     Reserved; MUST be set to zero.
        /// </summary>
        public uint dwReserved2;
    }
}
