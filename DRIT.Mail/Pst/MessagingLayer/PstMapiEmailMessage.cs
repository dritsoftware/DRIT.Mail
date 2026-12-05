using DRIT.Mail.Pst.Folders;
using DRIT.Mail.Pst.LTPLayer;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using System.Collections.Generic;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NamePropertyLookup;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
    ///     
    /// </summary>
    public class PstMapiEmailMessage : MapiEmailMessage
    {
        
        private PropertyContextMapiPropertyReaderWriter _propertyContextMapiPropertyReaderWriter;

        private CompositeFolder _compositeFolder;

        private PstNodeAttachmentList _pstNodeAttachmentList;

        private PstRecipientList _pstRecipientList;

        private AbstractPstFile _file;

        internal PstMapiEmailMessage(AbstractPstFile file, Node node, CompositeFolder compositeFolder)
            : this(new PropertyContextMapiPropertyReaderWriter(file, node), compositeFolder)
        {
           
        }



        internal PstMapiEmailMessage(PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter, CompositeFolder compositeFolder)
            : base(propertyContextMapiPropertyReaderWriter)
        {
            this._propertyContextMapiPropertyReaderWriter = propertyContextMapiPropertyReaderWriter;
            this._compositeFolder = compositeFolder;
            this._pstNodeAttachmentList = new PstNodeAttachmentList(this._propertyContextMapiPropertyReaderWriter);
            this._pstRecipientList = new PstRecipientList(this._propertyContextMapiPropertyReaderWriter);
            this._file = compositeFolder.File;
        }

        internal PropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter;
            }
        }

        internal Node Node
        {
            get { return this._propertyContextMapiPropertyReaderWriter.Node; }
        }

        /// <summary>
        ///     Gets the attachment list for this message.
        /// </summary>
        public override IList<MapiAttachment> Attachments
        {
            get
            {
                return this._pstNodeAttachmentList;
            }
        }

        /// <summary>
        ///     Gets the recipient list for this message.
        /// </summary>
        public override IList<IMapiRecipient> Recipients
        {
            get
            {
                return this._pstRecipientList;
            }
        }

        /// <summary>
        ///     Write the Property Context of the message.
        ///     Write the recipient list.
        ///     Write the attachment list.
        ///     Update the subnodes, create the appropriate SL or SI Blocks.
        /// </summary>
        public void Write()
        {
            PstMessageDefaults.ApplyToMessage(this, this._pstNodeAttachmentList.Count);
            this._propertyContextMapiPropertyReaderWriter.PropertyContext.Write();
            this._pstRecipientList.Write();
            this._pstNodeAttachmentList.Write();

            this._file.NodeDatabase.UpdateNodeSubNodes(this.Node);
        }
    }
}
