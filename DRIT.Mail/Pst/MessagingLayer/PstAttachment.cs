namespace DRIT.Mail.Pst.MessagingLayer
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
    ///     Represents a PST File specific MapiAttachemnt
    /// </summary>
    public class PstAttachment : MapiAttachment
    {
        private PstAttachment(AbstractMapiPropertyReaderWriter readerWriter)
            : base(readerWriter)
        {
        }
        
        internal static PstAttachment Create(AbstractPstFile file, Node node, Subnode subNode)
        {
            var unicodePropertyContextMapiPropertyReader = new PropertyContextMapiPropertyReaderWriter(file, node, subNode);
            var attachment = new PstAttachment(unicodePropertyContextMapiPropertyReader);
            return attachment;
        }
    }
}
