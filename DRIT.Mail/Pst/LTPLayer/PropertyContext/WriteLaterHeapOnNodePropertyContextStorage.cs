using DRIT.Mail.Pst.LTPLayer.BTreeOnHeap;
using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Mapi.Structures;
using DRIT.Mail.Pst.NDBLayer;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace DRIT.Mail.Pst.LTPLayer.PropertyContext
{
    /// <summary>
    ///     Represents a storage where PC records and values are all buffered,
    ///     and written to the HN only on request.
    ///     New Heap On Node and subnodes are created for each save.
    /// </summary>
    internal class WriteLaterHeapOnNodePropertyContextStorage : StubPropertyContextStorage
    {

        private AbstractNodeDatabase _nodeDatabase;

        private Node _node;

        private Subnode _subNode;

        protected AbstractHeapOnNodeReaderWriter _heapOnNode;

        protected BTreeOnHeapReaderWriter _btreeOnHeap;

        public WriteLaterHeapOnNodePropertyContextStorage(PropertyContextReaderWriter propertyContext)
            : base(propertyContext)
        {
            _nodeDatabase = propertyContext.NodeDatabase;
            _node = propertyContext.Node;
            _subNode = propertyContext.SubNode;
        }

        protected internal WriteLaterHeapOnNodePropertyContextStorage(PropertyContextReaderWriter propertyContext, BTreeOnHeapReaderWriter bTreeOnHeap)
            : this(propertyContext)
        {
            _btreeOnHeap = bTreeOnHeap;
            _heapOnNode = bTreeOnHeap.HeapOnNode;
        }

        public WriteLaterHeapOnNodePropertyContextStorage(PropertyContextReaderWriter propertyContext, AbstractHeapOnNodeReaderWriter heapOnNode)
            : this(propertyContext)
        {
            _heapOnNode = heapOnNode;

            _btreeOnHeap = new BTreeOnHeapReaderWriter(heapOnNode);
        }

        public BTreeOnHeapReaderWriter BtreeOnHeap
        {
            get
            {
                return _btreeOnHeap;
            }
        }

        private int EntriesSize
        {
            get
            {
                return Records.Count *(PropertyContextReaderWriter.BTreeOnHeapKeySize + PropertyContextReaderWriter.BTreeOnHeapValueSize);
            }
        }

        internal Node Node
        {
            get { return _node; }
        }

        /// <summary>
        ///     Gets the value of the specified PC record.
        /// </summary>
        /// <param name="pcRecord"></param>
        /// <returns></returns>
        /// <remarks>
        ///     If the value fits in four bytes based on the type, then the dwValueHnid is the value.
        ///     If the PC has changes, check if the non saved Heap values contain the data.
        ///     If the PC has changes, check if the non saved Subnode values contain the data.
        /// </remarks>
        public override byte[] GetValue(PCBTHRecord pcRecord)
        {
            if (PropertyTypeDefinitions.Get(pcRecord.PropTypeValue).FitsInFourBytes)
            {
                return pcRecord.dwValueHnid;
            }

            if (pcRecord.PropTypeValue == PropertyType.PtypObject)
            {
                var objectStructure = new PtypObjectStructure(HeapOrSubNodeValues[pcRecord.wPropId]);
                var subNode = _subNode.SubNodes[objectStructure.Nid];
                return _nodeDatabase.GetBlockData(subNode);
            }

            
            if (HeapOrSubNodeValues.ContainsKey(pcRecord.wPropId))
            {
                return HeapOrSubNodeValues[pcRecord.wPropId];
            }

            if (pcRecord.dwValueHnid == null)
            {
                return null;
            }

            HeapNodeID heapNodeId = BitConverter.ToUInt32(pcRecord.dwValueHnid, 0);
            if (HeapNodeID.IsHeapId(heapNodeId))
            {
                if (heapNodeId.Value == 0)
                {
                    return null;
                }
                return _heapOnNode.GetData(heapNodeId.Value);
            }

            if (HeapNodeID.IsSubnodeId(heapNodeId))
            {
                Subnode subNode = null;
                if (_subNode != null)
                {

                    if (_propertyContext.Validator.Prevalidate && !_subNode.SubNodes.ContainsKey(heapNodeId.Value))
                    {
                        _propertyContext.Validator.ValidationResults.AddError("LTP", "WriteLaterHeapOnNodePropertyContextStorage",
                            string.Format("Property Context {0} Subnode not found for HNID:{1}", Node.Nid.ToString("X"), heapNodeId.Value.ToString("X")));
                    }
                    else
                    {
                        subNode = _subNode.SubNodes[heapNodeId.Value];
                    }

                }
                else
                {
                    if (_propertyContext.Validator.Prevalidate && !Node.SubNodes.ContainsKey(heapNodeId.Value))
                    {
                        _propertyContext.Validator.ValidationResults.AddError("LTP", "WriteLaterHeapOnNodePropertyContextStorage",
                            string.Format("Property Context {0} Subnode not found for HNID:{1}",
                                Node.Nid.ToString("X"), heapNodeId.Value.ToString("X")));
                    }
                    else
                    {
                        subNode = Node.SubNodes[heapNodeId.Value];
                    }
                }

                if (subNode != null)
                {
                    return _nodeDatabase.GetBlockData(subNode);
                }
                else
                {
                    return null;
                }

            }




            throw new InvalidOperationException(string.Format("Invalid HNID {0}", heapNodeId));
        }

        /// <summary>
        ///     Reads the PC from the PST file.
        /// </summary>
        /// <remarks>
        ///     Read the Heap-On-Node.
        /// </remarks>
        public override void Read()
        {
            _heapOnNode.Read(_propertyContext.File.GetDataBlockStream());
            BtreeOnHeap.Read();
            HeapID rootHeapId = BtreeOnHeap.BTHHeader.hidRoot.Value;

            var stream = _heapOnNode.GetStream(rootHeapId);
            var numberOfRecords = stream.Length / BtreeOnHeap.BTHHeader.EntrySize;
            for (int i = 0; i < numberOfRecords; i++)
            {
                var record = new PCBTHRecord();
                record.Read(new BinaryReader(stream));

                try
                {
                    Records.Add(record.wPropId, record);
                }
                catch (ArgumentException)
                {
                    _propertyContext.Validator.ValidationResults.AddError("LTP", "WriteLaterHeapOnNodePropertyContextStorage",
                        string.Format("Duplicate Property Context PropId:{0}", record.wPropId));
                }

                ReadRecordHeapValues(record);
            }
        }

        /// <summary>
        ///     Reads the PC values which are stored on the HN to the cache.
        /// </summary>
        /// <param name="record">Specifies the record value.</param>
        private void ReadRecordHeapValues(PCBTHRecord record)
        {
            if (PropertyTypeDefinitions.Get(record.PropTypeValue).FitsInFourBytes)
            {
                return;
            }
            HeapNodeID heapNodeId = BitConverter.ToUInt32(record.dwValueHnid, 0);
            if (HeapNodeID.IsHeapId(heapNodeId))
            {
                if (heapNodeId.Value == 0)
                {
                    return;
                }
                HeapOrSubNodeValues.Add(record.wPropId, _heapOnNode.GetData(heapNodeId.Value));
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     The values which are stored on Heap should get a HeapID, which are stored in the entries.
        ///     Keys should be in ascending order when writing.
        /// </remarks>
        public override void Write()
        {
            _btreeOnHeap.DataEntries.Clear();
            _heapOnNode.HeapOnNodeBlocks.Clear();
            _btreeOnHeap.AllocateHeaderAndRoot(EntriesSize);

            foreach (var propertyId in HeapOrSubNodeValues.Keys)
            {
                var value = HeapOrSubNodeValues[propertyId];

                if (value.Length > 0)
                {
                    var heapId = _heapOnNode.WriteData(value);
                    Records[propertyId].dwValueHnid = BitConverter.GetBytes(heapId);
                }
            }

            foreach (var propertyId in PtypObjectValues.Keys)
            {
                var value = PtypObjectValues[propertyId];

                var heapNodeId = _heapOnNode.WriteDataToSubnode(value);

                var objectStructure = new PtypObjectStructure(heapNodeId, Convert.ToUInt32(value.Length));

                var heapId = _heapOnNode.WriteData(objectStructure.GetBytes());
                Records[propertyId].dwValueHnid = BitConverter.GetBytes(heapId);
            }

            foreach (var reference in PtypObjectReferences)
            {
                var objectStructure = new PtypObjectStructure(reference.Value.Key, reference.Value.Value);

                var heapId = _heapOnNode.WriteData(objectStructure.GetBytes());
                Records[reference.Key].dwValueHnid = BitConverter.GetBytes(heapId);
            }



            //Copy the values from the record to the BTreeOnHeap
            foreach (var recordKey in Records.Keys.OrderBy(x => x))
            {
                var record = Records[recordKey];
                if (record.Value.Length != 6)
                {
                    throw new ApplicationException(string.Format("PC Value should be 6 bytes long but was {0} bytes for property 0x{1:X4} (type 0x{2:X4}). dwValueHnid is null: {3}",
                        record.Value.Length, record.wPropId, record.wPropType, record.dwValueHnid == null));
                }
                if (_btreeOnHeap.DataEntries.ContainsKey(record.Key))
                {
                    _btreeOnHeap.SetEntry(record.Key,record.Value);
                }
                else
                {
                    _btreeOnHeap.AddEntry(record.Key, record.Value);
                }
                
            }

            _heapOnNode.HeapOnNodeHeader.bClientSig = HeapClientSignature.PropertyContext;
            _btreeOnHeap.Write();
        }
    
    }
}
