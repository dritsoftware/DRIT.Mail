namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
    ///     2.4.3 Message Store
    ///     At the PST level, the Message store is the root of the PST, which is the rough equivalent of the top
    ///     of a Mailbox. The Message store contains the top-level PST settings and metadata that are required
    ///     to access and manage the PST contents.
    ///     At the LTP Level, the Message store implemented as a regular PC. At the NDB Layer, the Message
    ///     store is identified with a special internal NID value of NID_MESSAGE_STORE (0x21) (see section 2.3.1).
    ///     Any valid PST MUST have exactly one Message store node.
    /// </summary>
    public class PstMessageStore : AbstractPstMessageStore
    {
        

        private PstMessageStore()
        {
            
        }
        /// <summary>
        ///     Initializes a new instance of PstMessageStore with the given file.
        /// </summary>
        /// <param name="file"></param>
        public PstMessageStore(AbstractPstFile file)
        {
            var node = file.NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_MESSAGE_STORE);

            this.PropertyContextMapiPropertyReaderWriter = new PropertyContextMapiPropertyReaderWriter(file, node);
        }

        /// <summary>
        ///     Creates a new message store node on the specified PST file with the
        ///     mandatory initial properties set to their default values.
        /// </summary>
        /// <param name="file">The PST file to create the message store on.</param>
        /// <returns>A new <see cref="PstMessageStore"/> instance.</returns>
        public static PstMessageStore Create(AbstractPstFile file)
        {
            var node = file.NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_MESSAGE_STORE);
            var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, file.NodeDatabase.AddOrGetNode(SpecialInternalNid.NID_MESSAGE_STORE));
            var propertyStorage = new PropertyContextMapiPropertyReaderWriter(propertyContext, file.NamePropertyLookupMap);

            var messageStore = new PstMessageStore();
            messageStore.PropertyContextMapiPropertyReaderWriter = propertyStorage;

            // [MS-PST] §2.4.3 — mandatory properties with well-defined initial values.
            messageStore.ValidFolderMask = 0;               // no special folders assigned yet
            messageStore.PstPassword = 0;                   // no password
            messageStore.PstBestBodyProptag = 0;            // no body format preference

            return messageStore;
        }
        
    }
}
