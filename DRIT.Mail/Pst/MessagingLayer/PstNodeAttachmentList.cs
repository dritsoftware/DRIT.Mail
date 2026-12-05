using System.Diagnostics;

namespace DRIT.Mail.Pst.MessagingLayer
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Pst.LTPLayer.TableContext;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    /// <summary>
    ///     Represents a list of attachments on a PST NDB node.
    /// </summary>
    internal class PstNodeAttachmentList : IList<MapiAttachment>
    {
        private PropertyContextMapiPropertyReaderWriter _propertyContextMapiPropertyReaderWriter;

        private AttachmentTable _attachmentsTable;

        public PstNodeAttachmentList(
            PropertyContextMapiPropertyReaderWriter propertyContextMapiPropertyReaderWriter)
        {
            this._propertyContextMapiPropertyReaderWriter = propertyContextMapiPropertyReaderWriter;
        }

        /// <summary>
        ///     Gets the Attachement table if exists.
        /// </summary>
        /// <remarks>
        ///     The existence is based on whether a NID_TYPE_ATTACHMENT_TABLE sub node is present.
        /// </remarks>
        internal AttachmentTable AttachmentTable
        {
            get
            {
                if (this._attachmentsTable == null)
                {
                    var attachmentTableNode =
                        this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner.GetFirstSubnodeByType(
                            NidType.NID_TYPE_ATTACHMENT_TABLE);

                    if (attachmentTableNode == null)
                    {
                        return null;
                    }
                    var table = new AttachmentTable(
                        this.PropertyContextMapiPropertyReaderWriter.File,
                        attachmentTableNode);
                    PstCorruption.Guard(
                        () => table.Read(this.PropertyContextMapiPropertyReaderWriter.File.GetDataBlockStream()),
                        "the attachment table could not be read");
                    this._attachmentsTable = table;
                }

                return this._attachmentsTable;
            }

        }

        internal PropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter;
            }
        }

        public IEnumerator<MapiAttachment> GetEnumerator()
        {
            return new PstNodeAttachmentListEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <remarks>
        ///     If the Attachment Table sub node does not exists then create it.
        ///     Create a sub node for the attachment Property Context.
        ///     Initialize the values of the Property Context from the input attachment.
        /// </remarks>
        public void Add(MapiAttachment item)
        {
            this.AddAttachmentInternal(item, -1);
        }

        internal MapiAttachment AddAndReturn(MapiAttachment item)
        {
            return this.AddAttachmentInternal(item, -1);
        }

        private MapiAttachment AddAttachmentInternal(MapiAttachment item, int insertAtIndex)
        {
            var nodeDatabase = this.PropertyContextMapiPropertyReaderWriter.File.NodeDatabase;

            this.EnsureAttachmentTable();

            var subNode = nodeDatabase.CreateSubnodeOnNode(
               this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner,
               NidType.NID_TYPE_ATTACHMENT);


            var propertyContext = PropertyContextReaderWriter.Create(this.PropertyContextMapiPropertyReaderWriter.File.NodeDatabase,this.PropertyContextMapiPropertyReaderWriter.Node, subNode);
            var propertyStorage = new PropertyContextMapiPropertyReaderWriter(propertyContext, this.PropertyContextMapiPropertyReaderWriter.File.NamePropertyLookupMap);
            propertyStorage.File = this.PropertyContextMapiPropertyReaderWriter.File;

            var propertyContextAttachment = new MapiAttachment(propertyStorage);
            propertyContextAttachment.From(item);
            PstMessageDefaults.ApplyToAttachment(propertyContextAttachment);

            if (item.IsEmbeddedMessage && item.EmbeddedMessage != null)
            {
                // The embedded message is a subnode of the attachment (as in the files of Outlook), and the attachment
                // refers to it with its PidTagAttachDataObject property.
                var embeddedSubNode = nodeDatabase.CreateSubnodeOnNode(
                    subNode,
                    NidType.NID_TYPE_NORMAL_MESSAGE);

                var embeddedPropertyContext = PropertyContextReaderWriter.Create(
                    this.PropertyContextMapiPropertyReaderWriter.File.NodeDatabase,
                    this.PropertyContextMapiPropertyReaderWriter.Node,
                    embeddedSubNode);
                var embeddedPropertyStorage = new PropertyContextMapiPropertyReaderWriter(
                    embeddedPropertyContext,
                    this.PropertyContextMapiPropertyReaderWriter.File.NamePropertyLookupMap);
                embeddedPropertyStorage.File = this.PropertyContextMapiPropertyReaderWriter.File;

                var embeddedMessage = new PstMapiMessage(embeddedPropertyStorage, (AbstractPstFile)this.PropertyContextMapiPropertyReaderWriter.File);
                embeddedMessage.From(item.EmbeddedMessage);
                embeddedMessage.Write();

                propertyContext.SetObjectReference(
                    (ushort)DRIT.Mail.Mapi.Property.PropertyIdentifier.PidTagAttachDataObject,
                    (uint)embeddedSubNode.Nid,
                    Convert.ToUInt32(nodeDatabase.GetBlockData(embeddedSubNode).Length));

                propertyContextAttachment.EmbeddedMessage = embeddedMessage;
            }

            TableRow tableRow;
            if (insertAtIndex < 0)
            {
                tableRow = this.AttachmentTable.AddRow(Convert.ToUInt32(subNode.SlEntry.NidValue));
            }
            else
            {
                tableRow = this.AttachmentTable.InsertRow(insertAtIndex, Convert.ToUInt32(subNode.SlEntry.NidValue));
            }

            var attachmentTableRow = new AttachmentTableContextRow(this.AttachmentTable, tableRow);
            attachmentTableRow.From(propertyContextAttachment.MapiPropertyReader);

            propertyContext.Write();

            return propertyContextAttachment;
        }

        private void EnsureAttachmentTable()
        {
            
            if (this.AttachmentTable == null)
            {
var file = this.PropertyContextMapiPropertyReaderWriter.File;
            if (file == null)
            {
                throw new InvalidOperationException("PstNodeAttachmentList.File is null. Ensure File is set on PropertyContextMapiPropertyReaderWriter before adding attachments.");
            }
            var nodeDatabase = file.NodeDatabase;
                var subNode = nodeDatabase.CreateSubnodeOnNode(
               this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner,
               NidType.NID_TYPE_ATTACHMENT_TABLE);

               this._attachmentsTable = AttachmentTable.Create(this.PropertyContextMapiPropertyReaderWriter.File, subNode);
            }
        }

        public void Clear()
        {
            if (this.AttachmentTable == null)
            {
                return;
            }

            var nodeDatabase = this.PropertyContextMapiPropertyReaderWriter.File.NodeDatabase;
            var parentNode = this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner;

            var nidsToRemove = new List<uint>();
            foreach (var row in this.AttachmentTable.Rows)
            {
                nidsToRemove.Add(row.TCROWID.dwRowID);
            }

            foreach (var nid in nidsToRemove)
            {
                nodeDatabase.RemoveSubnodeFromNode(parentNode, nid);
            }

            this.AttachmentTable.ClearRows();
        }

        public bool Contains(MapiAttachment item)
        {
            return this.IndexOf(item) >= 0;
        }

        public void CopyTo(MapiAttachment[] array, int arrayIndex)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }
            if (arrayIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(arrayIndex));
            }
            int i = arrayIndex;
            foreach (var attachment in this)
            {
                if (i >= array.Length)
                {
                    throw new ArgumentException("The number of elements in the source list is greater than the available space from arrayIndex to the end of the destination array.");
                }
                array[i++] = attachment;
            }
        }

        public bool Remove(MapiAttachment item)
        {
            int index = this.IndexOf(item);
            if (index >= 0)
            {
                this.RemoveAt(index);
                return true;
            }
            return false;
        }

        public int Count
        {
            get
            {
                if (this.AttachmentTable == null)
                {
                    return 0;
                }
                return this.AttachmentTable.Rows.Count;
            }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public int IndexOf(MapiAttachment item)
        {
            int index = 0;
            foreach (var attachment in this)
            {
                if (EqualityComparer<MapiAttachment>.Default.Equals(attachment, item))
                {
                    return index;
                }
                index++;
            }
            return -1;
        }

        public void Insert(int index, MapiAttachment item)
        {
            if (index < 0 || index > this.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            this.AddAttachmentInternal(item, index);
        }

        public void RemoveAt(int index)
        {
            if (this.AttachmentTable == null)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            if (index < 0 || index >= this.AttachmentTable.Rows.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var row = this.AttachmentTable.Rows[index];
            uint dwRowID = row.TCROWID.dwRowID;

            this.AttachmentTable.DeleteRowById(dwRowID);

            var nodeDatabase = this.PropertyContextMapiPropertyReaderWriter.File.NodeDatabase;
            var parentNode = this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner;
            nodeDatabase.RemoveSubnodeFromNode(parentNode, dwRowID);
        }

        public MapiAttachment this[int index]
        {
            get
            {
                if (this.AttachmentTable == null || index < 0 || index >= this.AttachmentTable.Rows.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }
                return this.GetMapiAttachmentForRowId(this.AttachmentTable.Rows[index].TCROWID.dwRowID);
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }
                this.RemoveAt(index);
                this.Insert(index, value);
            }
        }


        internal MapiAttachment GetMapiAttachmentForRowId(uint dwRowID)
        {
            return PstCorruption.Guard(() => this.CreateAttachmentForRowId(dwRowID), "an attachment could not be read");
        }

        private MapiAttachment CreateAttachmentForRowId(uint dwRowID)
        {
            var subNode = this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner.SubNodes[dwRowID];
            var attachmentPropertyContext = PstAttachment.Create(this.PropertyContextMapiPropertyReaderWriter.File, this.PropertyContextMapiPropertyReaderWriter.Node, subNode);

            if (attachmentPropertyContext.IsEmbeddedMessage)
            {
                // The embedded message is a subnode of the attachment's subnode (that is where Outlook puts it).
                var embeddedSubNode = subNode.GetFirstSubnodeByType(NidType.NID_TYPE_NORMAL_MESSAGE);
                if (embeddedSubNode != null)
                {
                    var embeddedPropertyStorage = new PropertyContextMapiPropertyReaderWriter(
                        this.PropertyContextMapiPropertyReaderWriter.File,
                        this.PropertyContextMapiPropertyReaderWriter.Node,
                        embeddedSubNode);
                    var embeddedMessage = new PstMapiMessage(embeddedPropertyStorage, this.PropertyContextMapiPropertyReaderWriter.File);
                    attachmentPropertyContext.EmbeddedMessage = embeddedMessage;
                }
            }

            return attachmentPropertyContext;
        }

        public void Write()
        {
            if (this.AttachmentTable != null)
            {
                this.AttachmentTable.Write();
            }

        }
        internal class PstNodeAttachmentListEnumerator : IEnumerator<MapiAttachment>
        {

            private PstNodeAttachmentList _list;

            private int _index;

            public PstNodeAttachmentListEnumerator(PstNodeAttachmentList list)
            {
                this._list = list;
                this._index = -1;
            }

            public bool MoveNext()
            {
                if (this._list.AttachmentTable == null)
                {
                    return false;
                }

                if (this._index + 1 < this._list.AttachmentTable.Rows.Count)
                {
                    this._index++;
                    var row = this._list.AttachmentTable.Rows[this._index];

                    uint dwRowID = row.TCROWID.dwRowID;

                    this.Current = this._list.GetMapiAttachmentForRowId(dwRowID);

                    //var attachmentRow = new AttachmentTableContextRow(this._list.AttachmentTable, row);
          
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public void Reset()
            {
                this.Current = null;
            }

            public MapiAttachment Current { get; private set; }

            object IEnumerator.Current
            {
                get
                {
                    return Current;
                }
            }

            public void Dispose()
            {

            }
        }
    }
}
