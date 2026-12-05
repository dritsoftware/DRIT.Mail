using DRIT.Mail.Pst.Folders;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using System.Collections.Generic;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    /// <summary>
    ///     
    /// </summary>
    public class PstMapiMessage : MapiMessage, IPstFolderItem, INdbFolderItem
    {

        private PropertyContextMapiPropertyReaderWriter _propertyContextMapiPropertyReaderWriter;
        
        private CompositeFolder _compositeFolder;

        private PstNodeAttachmentList _pstNodeAttachmentList;

        private PstRecipientList _pstRecipientList;

        private AbstractPstFile _file;
        internal PstMapiMessage(AbstractPstFile file, Node node, CompositeFolder compositeFolder)
            : this(new PropertyContextMapiPropertyReaderWriter(file, node), compositeFolder)
        {
            
        }


        internal PstMapiMessage(PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter, CompositeFolder compositeFolder)
            : base(propertyContextMapiPropertyReaderWriter)
        {
            this._propertyContextMapiPropertyReaderWriter = propertyContextMapiPropertyReaderWriter;
            this._compositeFolder = compositeFolder;
            this._pstNodeAttachmentList = new PstNodeAttachmentList(this._propertyContextMapiPropertyReaderWriter);
            this._pstRecipientList = new PstRecipientList(this._propertyContextMapiPropertyReaderWriter);
            this._file = compositeFolder.File;
        }

        internal PstMapiMessage(PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter, AbstractPstFile file)
            : base(propertyContextMapiPropertyReaderWriter)
        {
            this._propertyContextMapiPropertyReaderWriter = propertyContextMapiPropertyReaderWriter;
            this._compositeFolder = null;
            this._pstNodeAttachmentList = new PstNodeAttachmentList(this._propertyContextMapiPropertyReaderWriter);
            this._pstRecipientList = new PstRecipientList(this._propertyContextMapiPropertyReaderWriter);
            this._file = file;
        }

        

        

        internal PropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter;
            }
        }

        

        Node INdbFolderItem.Node
        {
            get { return this._propertyContextMapiPropertyReaderWriter.Node; }
        }

        /// <summary>
        ///     Deletes this message from its parent folder.
        /// </summary>
        public void Delete()
        {
            this._compositeFolder.DeleteItem(this);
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
        ///     Writes the message's property context, recipient list, and attachment list
        ///     to the PST, and updates the node's subnodes.
        /// </summary>
        public void Write()
        {
            this._pstRecipientList.Write();
            this._pstNodeAttachmentList.Write();
            PstMessageDefaults.ApplyToMessage(this, this._pstNodeAttachmentList.Count);
            if (this._propertyContextMapiPropertyReaderWriter.SubNode == null)
            {
                // The subnodes of an embedded message are written with those of the message that holds it.
                this._file.NodeDatabase.UpdateNodeSubNodes(((INdbFolderItem)this).Node);
            }

            this._propertyContextMapiPropertyReaderWriter.PropertyContext.Write();
        }

        /// <summary>
        ///     Adds an attachment copied from the specified source attachment.
        /// </summary>
        /// <param name="source">The attachment to copy.</param>
        protected override void AddAttachmentFrom(MapiAttachment source)
        {
            this._pstNodeAttachmentList.Add(source);
        }
    }
}
