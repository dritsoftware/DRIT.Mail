namespace DRIT.Mail.Pst.MessagingLayer
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.Validation;

    /// <summary>
    ///     Represents a list of attachments on a PST NDB node.
    /// </summary>
    internal class PstRecipientList : IList<IMapiRecipient>
    {
        private PropertyContextMapiPropertyReaderWriter _propertyContextMapiPropertyReaderWriter;

        private RecipientTable _recipientTable;

        public PstRecipientList(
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
        internal RecipientTable RecipientTable
        {
            get
            {
                if (this._recipientTable == null)
                {
                    var recipientTableNode =
                        this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner.GetFirstSubnodeByType(
                            NidType.NID_TYPE_RECIPIENT_TABLE);

                    if (recipientTableNode == null)
                    {
                        return null;
                    }
                    var table = new RecipientTable(
                        this.PropertyContextMapiPropertyReaderWriter.File,
                        recipientTableNode);
                    PstCorruption.Guard(
                        () => table.Read(this.PropertyContextMapiPropertyReaderWriter.File.GetDataBlockStream()),
                        "the recipient table could not be read");
                    this._recipientTable = table;
                }

                return this._recipientTable;
            }

        }

        internal PropertyContextMapiPropertyReaderWriter PropertyContextMapiPropertyReaderWriter
        {
            get
            {
                return this._propertyContextMapiPropertyReaderWriter;
            }
        }

        public IEnumerator<IMapiRecipient> GetEnumerator()
        {
            return new PstRecipientListEnumerator(this);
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
        public void Add(IMapiRecipient item)
        {
            this.EnsureRecipientTable();

            uint rowId = this.GetNextRowId();
            var tableRow = this.RecipientTable.AddRow(rowId);

            var recipientTableRow = new RecipientTableContextRow(this.RecipientTable, tableRow);
            recipientTableRow.From(MapiRecipient.GetPropertyReader(item));
        }

        private void EnsureRecipientTable()
        {

            if (this.RecipientTable == null)
            {
                var nodeDatabase = this.PropertyContextMapiPropertyReaderWriter.File.NodeDatabase;
                var subNode = nodeDatabase.CreateSubnodeOnNode(
               this.PropertyContextMapiPropertyReaderWriter.SubNodeOwner,
               NidType.NID_TYPE_RECIPIENT_TABLE);

                this._recipientTable = RecipientTable.Create(this.PropertyContextMapiPropertyReaderWriter.File, subNode);
            }
        }

        public void Clear()
        {
            if (this.RecipientTable == null)
            {
                return;
            }
            this.RecipientTable.ClearRows();
        }

        public bool Contains(IMapiRecipient item)
        {
            return this.IndexOf(item) >= 0;
        }

        public void CopyTo(IMapiRecipient[] array, int arrayIndex)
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
            foreach (var recipient in this)
            {
                if (i >= array.Length)
                {
                    throw new ArgumentException("The number of elements in the source list is greater than the available space from arrayIndex to the end of the destination array.");
                }
                array[i++] = recipient;
            }
        }

        public bool Remove(IMapiRecipient item)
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
                if (this.RecipientTable == null)
                {
                    return 0;
                }
                return this.RecipientTable.Rows.Count;
            }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public int IndexOf(IMapiRecipient item)
        {
            int index = 0;
            foreach (var recipient in this)
            {
                if (EqualityComparer<IMapiRecipient>.Default.Equals(recipient, item))
                {
                    return index;
                }
                index++;
            }
            return -1;
        }

        public void Insert(int index, IMapiRecipient item)
        {
            if (index < 0 || index > this.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            this.EnsureRecipientTable();

            uint rowId = this.GetNextRowId();
            var tableRow = this.RecipientTable.InsertRow(index, rowId);

            var recipientTableRow = new RecipientTableContextRow(this.RecipientTable, tableRow);
            recipientTableRow.From(MapiRecipient.GetPropertyReader(item));
        }

        public void RemoveAt(int index)
        {
            if (this.RecipientTable == null)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            if (index < 0 || index >= this.RecipientTable.Rows.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var row = this.RecipientTable.Rows[index];
            this.RecipientTable.DeleteRowById(row.TCROWID.dwRowID);
        }

        public IMapiRecipient this[int index]
        {
            get
            {
                if (this.RecipientTable == null || index < 0 || index >= this.RecipientTable.Rows.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }
                return new RecipientTableContextRow(this.RecipientTable, this.RecipientTable.Rows[index]);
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

        private uint GetNextRowId()
        {
            uint maxId = 0;
            if (this.RecipientTable != null)
            {
                foreach (var row in this.RecipientTable.Rows)
                {
                    if (row.TCROWID.dwRowID > maxId)
                    {
                        maxId = row.TCROWID.dwRowID;
                    }
                }
            }
            return maxId + 1;
        }

        public void Write()
        {
            if (this._recipientTable != null)
            {
                this._recipientTable.Write();
            }
            
        }
        internal class PstRecipientListEnumerator : IEnumerator<IMapiRecipient>
        {

            private PstRecipientList _list;

            private int _index;

            public PstRecipientListEnumerator(PstRecipientList list)
            {
                this._list = list;
                this._index = -1;
            }

            public bool MoveNext()
            {
                if (this._list.RecipientTable == null)
                {
                    return false;
                }

                if (this._index + 1 < this._list.RecipientTable.Rows.Count)
                {
                    this._index++;
                    this.Current = new RecipientTableContextRow(this._list.RecipientTable, this._list.RecipientTable.Rows[this._index]);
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

            public IMapiRecipient Current { get; private set; }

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
