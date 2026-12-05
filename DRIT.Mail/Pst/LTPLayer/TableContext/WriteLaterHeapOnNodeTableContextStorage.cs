using DRIT.Mail.Pst.LTPLayer.BTreeOnHeap;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Pst.NDBLayer;
using System;
using System.IO;
using System.Linq;

namespace DRIT.Mail.Pst.LTPLayer.TableContext
{
    internal class WriteLaterHeapOnNodeTableContextStorage : StubTableContextStorage
    {
        protected AbstractHeapOnNodeReaderWriter _heapOnNode;

        private AbstractNodeDatabase _nodeDatabase;

        private INode _node;

        public WriteLaterHeapOnNodeTableContextStorage(TableContextReaderWriter tableContext, AbstractHeapOnNodeReaderWriter heapOnNode)
            : base(tableContext)
        {
            _heapOnNode = heapOnNode;
            RowIndexBTreeOnHeap = new BTreeOnHeapReaderWriter(_heapOnNode);
        }

        internal WriteLaterHeapOnNodeTableContextStorage(TableContextReaderWriter tableContext, HeapOnNodeReaderWriter heapOnNode)
            : this(tableContext,(AbstractHeapOnNodeReaderWriter)heapOnNode)
        {
            
            _node = heapOnNode.Node;
            _nodeDatabase = heapOnNode.NodeDatabase;
        }

        internal AbstractHeapOnNodeReaderWriter HeapOnNode
        {
            get
            {
                return _heapOnNode;
            }
        }

        public BTreeOnHeapReaderWriter RowIndexBTreeOnHeap { get; private set; }

        protected byte[] GetRowValueFromSubNode(HeapNodeID heapNodeId)
        {
            var subNode = _node.SubNodes[heapNodeId.Value];

            using (var stream = _nodeDatabase.GetBlockStream(subNode))
            {
                var reader = new BinaryReader(stream);
                return reader.ReadBytes(Convert.ToInt32(stream.Length));
            }
        }

        /// <summary>
        ///     Gets the value stream row matrix based on the hnidRows value in the TCINFO.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     If hnidRows is a heap id the stream is created for that heap id.
        ///     Otherwise hnidRows is a node id, and the stream is created for that sub node.
        /// </remarks>
        private Stream GetRowMatrixStream()
        {

            if (!HeapNodeID.IsHeapId(this.TableContext.TCINFO.hnidRows.Value))
            {
                return GetRowMatrixStreamFromSubNode();
            }

            return _heapOnNode.GetStream(this.TableContext.TCINFO.hnidRows.Value);
        }

        protected Stream GetRowMatrixStreamFromSubNode()
        {
            var subNode = _node.SubNodes[this.TableContext.TCINFO.hnidRows.Value];
            return _nodeDatabase.GetBlockStream(subNode);
        }

        /// <summary>
        ///     Gets the HeapID of the Row Index.
        /// </summary>
        /// <returns></returns>
        public HeapID GetRowIndexHeapID()
        {
            return this.TableContext.TCINFO.hidRowIndex;
        }


        /// <summary>
        ///     Returns whether the row matrix is on the heap.
        /// </summary>
        /// <returns>
        ///     False - If the row index is stored on a sub node.
        /// </returns>
        public bool IsRowMatrixOnHeap()
        {
            return HeapNodeID.IsHeapId(this.TableContext.TCINFO.hnidRows.Value);
        }

        /// <summary>
        ///     Gets the heap index of the row matrix.
        /// </summary>
        /// <returns></returns>
        public uint GetRowMatrixHeapIndex()
        {

            return HeapID.GetHeapIndex(this.TableContext.TCINFO.hnidRows.Value);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="row"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <remarks>
        ///     If the cached HeapOrSubnode values contain the specified property id, then return that.
        /// </remarks>
        public override byte[] GetRowValue(TableRow row, ushort key)
        {

            var columnDescriptor = this.TableContext.TCINFO.rgTCOLDESC[key];

            if (columnDescriptor == null)
            {
                return null;
            }

            if (row.HeapOrSubnodeValues.ContainsKey(key))
            {
                return row.HeapOrSubnodeValues[key];
            }

            if (!row.RowValues.ContainsKey(key))
            {
                return null;
            }

            if (PropertyTypeDefinitions.Get(columnDescriptor.PropertyType).FitsInEightBytes)
            {
                return row.RowValues[key];
            }




            HeapNodeID heapNodeId = BitConverter.ToUInt32(row.RowValues[key], 0);

            if (heapNodeId == 0)
            {
                return null;
            }

            if (HeapNodeID.IsHeapId(heapNodeId))
            {
                return _heapOnNode.GetData(heapNodeId.Value);
            }

            return GetRowValueFromSubNode(heapNodeId);
        }

        public override void SetRowValue(TableRow row, ushort propertyIdentifier, byte[] value)
        {
            var columnDescriptor = this.TableContext.TCINFO.rgTCOLDESC[propertyIdentifier];
            var valueToSet = value;
            if (PropertyTypeDefinitions.Get(columnDescriptor.PropertyType).FitsInEightBytes)
            {
                if (row.RowValues.ContainsKey(propertyIdentifier))
                {
                    row.RowValues[propertyIdentifier] = value;
                }
                else
                {
                    row.RowValues.Add(propertyIdentifier, value);
                }

            }
            else
            {
                //It should be possible to store null or empty property values. In these cases the value is not stored on the heap
                //but the record is created with 0;
                if (value == null || value.Length == 0)
                {
                    if (row.RowValues.ContainsKey(propertyIdentifier))
                    {
                        row.RowValues[propertyIdentifier] = BitConverter.GetBytes(Convert.ToUInt32(0));
                    }
                    else
                    {
                        row.RowValues.Add(propertyIdentifier, BitConverter.GetBytes(Convert.ToUInt32(0)));
                    }
                }
                else
                {
                    SetNonNullOrEmptyHeapOrSubnodeValue(row,propertyIdentifier,value);
                }

            }
            row.SetCellExists(propertyIdentifier, true);
        }

        private void SetNonNullOrEmptyHeapOrSubnodeValue(TableRow row, ushort propertyIdentifier, byte[] value)
        {
            if (row.HeapOrSubnodeValues.ContainsKey(propertyIdentifier))
            {
                row.HeapOrSubnodeValues[propertyIdentifier] = value;
            }
            else
            {
                row.HeapOrSubnodeValues.Add(propertyIdentifier, value);
            }
        }
        /// <summary>
        ///     Gets the HeapID of the TCInfo header.
        /// </summary>
        /// <returns></returns>
        internal HeapID GetTCINFOHeaderHeapID()
        {
            return _heapOnNode.HeapOnNodeHeader.hidUserRoot;
        }
        /// <summary>
        ///     Reads the Table Context from the specified stream.
        /// </summary>
        /// <param name="stream"></param>
        /// <remarks>
        ///     Read the Heap-On-Node.
        ///     Read the TCINFO.
        ///     Initialize the columns from TCINFO.
        ///     Read the row index.
        ///     Read the row matrix.
        /// </remarks>
        public override void Read(Stream stream)
        {

            HeapOnNode.Read(stream);

            var tcInfoHeapID = GetTCINFOHeaderHeapID();
            this.TableContext.TCINFO.Read(new BinaryReader(_heapOnNode.GetStream(tcInfoHeapID)));

            this.TableContext.TableColumns.Initialize();

            //Is Empty table
            if (this.TableContext.TCINFO.hnidRows == 0)
            {
                return;
            }



            this.TableContext.TableRowIndex.ReadRowIndex(this.TableContext.TCINFO.hidRowIndex);
            
            this.TableContext.TableRowMatrix.Read(new BinaryReader(GetRowMatrixStream()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     Write the header to have the proper allocations of following parts.
        ///     Determine the size of the row index and row matrix.
        ///     Write the row index.
        ///     If the row matrix fits on the heap, write it there, otherwise write it to a subnode. 
        ///     Write the header again with proper values.
        /// </remarks>
        public override void Write()
        {
            RowIndexBTreeOnHeap.DataEntries.Clear();
            _heapOnNode.HeapOnNodeBlocks.Clear();
            uint tcInfoHeapId;
            int tableRowIndexSize = this.TableContext.TableRowIndex.GetSize();
            int tableRowMatrixSize = this.TableContext.TableRowMatrix.GetSize();



            //if (tableRowIndexSize <= HeapOnNodeConfiguration.DefaultMaximumAllocationSize)
            //{
            this.TableContext.TableRowIndex.BuildEntries(RowIndexBTreeOnHeap);
            this.TableContext.TableRowIndex.WriteRowIndex();
            this.TableContext.TCINFO.hidRowIndex = this.TableContext.TableRowIndex.BTHHeaderHeapId;
            //}
            //else
            //{
            //    throw new NotSupportedException(
            //        "Table Row Index which does not fit on Heap on node is not supported.");
            //}

            tcInfoHeapId = HeapOnNode.WriteData(this.TableContext.TCINFO.ToBytes());

            WriteRowMatrix(tableRowMatrixSize);
            HeapOnNode.WriteData(tcInfoHeapId, this.TableContext.TCINFO.ToBytes());
            //tcInfoHeapId = this.HeapOnNode.WriteData(this.TCINFO.ToBytes());
            HeapOnNode.HeapOnNodeHeader.hidUserRoot = tcInfoHeapId;
            _heapOnNode.HeapOnNodeHeader.bClientSig = HeapClientSignature.TableContext;
            HeapOnNode.Write();
        }

        private void WriteRowMatrix(int tableRowMatrixSize)
        {
            var rowMatrixBytes = this.TableContext.GetRowMatrixAsBytes();

            if (tableRowMatrixSize > 0)
            {
                if (tableRowMatrixSize <= _heapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize)
                {
                    var hnidRows = HeapOnNode.Allocate(tableRowMatrixSize);
                    HeapOnNode.WriteData(hnidRows, rowMatrixBytes);
                    this.TableContext.TCINFO.hnidRows = (uint)hnidRows;
                }
                else
                {
                    this.TableContext.TCINFO.hnidRows = this.WriteDataToSubNode(rowMatrixBytes);
                }
            }
        }

        public override void ReadRowIndex(HeapID heapId)
        {

            RowIndexBTreeOnHeap.Read(heapId);

            foreach (var bthEntry in RowIndexBTreeOnHeap.DataEntries.Keys)
            {
                var rowId = new TCROWID(bthEntry, RowIndexBTreeOnHeap.DataEntries[bthEntry].Data);
                this.TableContext.TableRowIndex.RowIndexIdMap.Add(Convert.ToInt32(rowId.dwRowIndex), rowId.dwRowID);
            }
        }

        /// <summary>
        ///     Writes the RowIndex BTH to the stream.
        /// </summary>
        /// <remarks>
        ///     The BTH Header is written to a separate HeapID.
        /// </remarks>
        public override void WriteRowIndex()
        {
            RowIndexBTreeOnHeap.BTHHeader.bType = (byte)HeapClientSignature.BTreeOnHeap;
            RowIndexBTreeOnHeap.BTHHeader.cbKey = 4;
            RowIndexBTreeOnHeap.BTHHeader.cbEnt = 4;
            RowIndexBTreeOnHeap.BTHHeader.bIdxLevels = 0;
            RowIndexBTreeOnHeap.BTHHeader.hidRoot.Value = 0;

            RowIndexBTreeOnHeap.WriteToHeapOnNode();
            this.TableContext.TableRowIndex.BTHHeaderHeapId = RowIndexBTreeOnHeap.BthHeaderHeapId;
            //var rowIndexBytes = this.TableContext.TableRowIndex.GetEntriesAsBytes();
            //if (rowIndexBytes.Length > 0)
            //{
            //    this.RowIndexBTreeOnHeap.BTHHeader.hidRoot.Value = 0x40;
            //}

            //this.TableContext.TableRowIndex.BTHHeaderHeapId = this.RowIndexBTreeOnHeap.WriteHeader();


            //if (rowIndexBytes.Length > 0)
            //{
            //    this.TableContext.TableRowIndex.RowIndexHeapId = this._heapOnNode.WriteData(rowIndexBytes);
            //}

        }

        public override HeapID WriteLargerThanEightBytesVariableValue(TableRow row,TCOLDESC columnDescription)
        {
            var value = row.HeapOrSubnodeValues[columnDescription.PropertyIdentifier];
            if (value == null)
            {
                // An empty value is stored as a reference of 0, not as an allocation.
                return new HeapID();
            }

            var heapId = HeapOnNode.WriteData(value);
            if (columnDescription.cbData != 4)
            {
                throw new Exception("Value length should equal to column cbData");
            }
            return heapId;
        }
        protected HeapNodeID WriteDataToSubNode(byte[] value)
        {
            if (_node is Node)
            {
                var result = _nodeDatabase.AddSubnodesToNode((Node)_node, new NodeCreationArguments(new NidTypeDataPair(NidType.NID_TYPE_LTP, value)));
                return Convert.ToUInt32(result[0].SlEntry.NidValue);
            }
            else if (_node is Subnode)
            {
                var result = _nodeDatabase.AddSubnodesToSubnode((Subnode)_node, new NodeCreationArguments(new NidTypeDataPair(NidType.NID_TYPE_LTP, value)));
                return Convert.ToUInt32(result.First().SlEntry.NidValue);
            }

            throw new NotSupportedException("Invalid node type.");
        }
    }
}
