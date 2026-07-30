namespace DRIT.Mail.Pst.Search
{
    /// <summary>
    ///     This structure is used to indicate that a Message object has been moved. This structure has the 
    ///     following format.
    /// </summary>
    internal struct SUD_MSG_MOV
    {
        /// <summary>
        ///    NID of the parent Folder object into which the Message object is moved.
        /// </summary>
        public uint nidParentNew;

        /// <summary>
        ///    NID of the Message object that was moved. 
        /// </summary>
        public uint nidMsg;

        /// <summary>
        ///     NID of the parent Folder object from which the Message object is moved.
        /// </summary>
        public uint nidParentOld;
    }
}
