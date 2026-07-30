namespace DRIT.Mail.Pst.MessagingLayer
{
    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     2.4.3.2 Mapping between EntryID and NID
    ///     Objects in the Message store are accessed externally using EntryIDs ([MS-OXCDATA] section 2.2), 
    ///     where within the PST, objects are accessed using their respective NIDs.    
    /// </remarks>
    internal class EntryID
    {
        /// <summary>
        ///     rgbFlags (4 bytes): 
        ///         Flags; each of these bytes MUST be initialized to zero.
        /// </summary>
        public byte[] rgbFlags;

        /// <summary>
        ///     uid (16 bytes):
        ///     The provider UID of this PST, which is the value of the PidTagRecordKey property in the Message store. 
        ///     If this property does not exist, the PST client MAY generate a new unique ID, or reject the PST as invalid.
        /// </summary>
        public byte[] uid;

        /// <summary>
        ///     This is the corresponding NID of the underlying node that represents the object.
        /// </summary>
        public uint nid;
    }
}
