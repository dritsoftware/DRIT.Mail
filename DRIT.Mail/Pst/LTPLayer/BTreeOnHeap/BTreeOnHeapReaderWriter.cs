using DRIT.Mail.Pst.BTree;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.LTPLayer.BTreeOnHeap
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Linq;

    internal class BTreeOnHeapReaderWriter
    {
        private ValidationResults _validationResults; 

        private readonly AbstractHeapOnNodeReaderWriter _heapOnNode;

        public BTHHeader BTHHeader;

        public IndexBTHRecordCollection Root;

        public Dictionary<byte[], LeafBTHDataItem> DataEntries;

        public BTreeOnHeapReaderWriter(AbstractHeapOnNodeReaderWriter heapOnNode)
        {
            _heapOnNode = heapOnNode;
            BTHHeader = new BTHHeader();
            _validationResults = heapOnNode.ValidationResults;
            DataEntries = new Dictionary<byte[], LeafBTHDataItem>(new ByteArrayComparer());
        }

        public HeapID BthHeaderHeapId;

        internal AbstractHeapOnNodeReaderWriter HeapOnNode
        {
            get
            {
                return _heapOnNode;
            }
        }

        public static BTreeOnHeapReaderWriter Create(AbstractNodeDatabase nodeDatabase, INode node, byte keySize, byte dataSize)
        {
            var bth = new BTreeOnHeapReaderWriter(LTPLayer.HeapOnNode.HeapOnNodeReaderWriter.CreatePropertyContextHeapOnNode(nodeDatabase, node));

            bth.BTHHeader.bType = (byte)HeapClientSignature.BTreeOnHeap;
            // Validate key size
            if (keySize != 2 && keySize != 4 && keySize != 8 && keySize != 16)
            {
                throw new ArgumentOutOfRangeException(nameof(keySize), "Key size must be one of: 2, 4, 8, 16.");
            }
            bth.BTHHeader.cbKey = keySize;

            // Validate data size
            if (dataSize <= 0 || dataSize > 32)
            {
                throw new ArgumentOutOfRangeException(nameof(dataSize), "Data size must be > 0 and <= 32.");
            }
            bth.BTHHeader.cbEnt = dataSize;
            bth.BTHHeader.bIdxLevels = 0;
            bth.BTHHeader.hidRoot.Value = 0;

            return bth;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="data"></param>
        
        public void AddEntry(byte[] key, byte[] data)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (key.Length != BTHHeader.cbKey)
            {
                throw new ArgumentException($"Key length {key.Length} does not match expected {BTHHeader.cbKey}.", nameof(key));
            }
            if (data.Length != BTHHeader.cbEnt)
            {
                throw new ArgumentException($"Data length {data.Length} does not match expected {BTHHeader.cbEnt}.", nameof(data));
            }

            var leafDataItem = new LeafBTHDataItem(key, data);

            DataEntries.Add(key, leafDataItem);
        }

        public void SetEntry(byte[] key, byte[] data)
        {
            var leafDataItem = new LeafBTHDataItem(key, data);
            DataEntries[key] = leafDataItem;
        }

        internal int EntrySize
        {
            get { return BTHHeader.cbKey + BTHHeader.cbEnt; }
        }

        public byte[] GetData(HeapID hid)
        {
            return HeapOnNode.GetData(hid);
        }

        /// <summary>
        ///     Gets the total size in bytes of all the entries.
        /// </summary>
        /// <returns></returns>
        public int GetEntriesSize()
        {
            return DataEntries.Count * EntrySize;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <returns></returns>
        internal int GetNumberOfLeafHeapAllocationsRequired()
        {
            if (DataEntries.Count == 0)
            {
                return 0;
            }
            return GetEntriesSize() / _heapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize + 1;
        }

        public void Read()
        {
            if (HeapOnNode.HeapOnNodeBlocks.Count == 0)
            {
                return;
            }

            Read(HeapOnNode.HeapOnNodeHeader.hidUserRoot);
        }

        /// <summary>
        ///     Reads the BTree-on-Heap havings its header at the specified HeapID.
        /// </summary>
        /// <param name="hid">HeapID of the BTHHeader.</param>
        /// <remarks>
        ///     Read the BTHHeader.
        ///     Set the Root heap.
        ///     Read all BTH Records using a stack without recursion.
        /// </remarks>
        public void Read(HeapID hid)
        {
            BTHHeader.Read(HeapOnNode.GetData(hid));
            ValidateHeader();

            Root = new IndexBTHRecordCollection(BTHHeader.hidRoot, this, BTHHeader.bIdxLevels);

            try
            {
                foreach (var entry in BTreeTraversal.EnumerateAllValues(Root))
                {
                    DataEntries.Add(entry.Key, entry);
                }
            }
            catch (Exception ex)
            {
                if (Root != null && Root.Data != null && Root.Data.Data != null &&
                    Root.Data.Data.All(x => x == 0))
                {
                    _validationResults.AddError("LTP", "BTreeOnHeapReaderWriter",
                        "BTreeOnHeap data is all 0", ex);
                }
                else
                {
                    _validationResults.AddError("LTP", "BTreeOnHeapReaderWriter",
                        "Failed to enumerate BTreeOnHeap entries: " + ex.Message, ex);
                }
            }
        }

        private void ValidateHeader()
        {
            if (BTHHeader.bType != (byte) HeapClientSignature.BTreeOnHeap)
            {
                _validationResults.AddError("LTP", "BTreeOnHeapReaderWriter",
                    string.Format("Invalid bType in BTH Header. Should be 0xB5 to indicate BTree on Heap. Actual value: 0x{0:X2}", BTHHeader.bType));
            }
            if (!BTHHeader.cbKey.In(new byte[] {2, 4, 8, 16}))
            {
                _validationResults.AddError("LTP", "BTreeOnHeapReaderWriter",
                    string.Format("Invalid cbKey in BTH Header. Should be 2, 4, 8, 16. Actual value: {0}", BTHHeader.cbKey));
            }
            if (BTHHeader.cbEnt > 32 || BTHHeader.cbEnt < 1)
            {
                _validationResults.AddError("LTP", "BTreeOnHeapReaderWriter",
                    string.Format("Invalid cbEnt in BTH Header. Should be greater than 0 and less than or equal to 32. Actual value: {0}", BTHHeader.cbEnt));
            }
            if (BTHHeader.hidRoot == 0)
            {
                _validationResults.AddError("LTP", "BTreeOnHeapReaderWriter",
                    "Invalid hidRoot 0x0 in BTH Header.");
            }
        }

        internal HeapID WriteHeader()
        {
            return HeapOnNode.WriteData(BTHHeader.ToBytes());
        }

        internal void WriteHeader(HeapID hid)
        {
            HeapOnNode.WriteData(hid, BTHHeader.ToBytes());
        }

        /// <remarks>
        ///     If it is the first entry:
        ///         then allocate the HeapID for the header.
        ///         then allocate the size of the entries to get a HeapID
        ///         then set the HeapID for to the hidRoot in the header.
        ///     Write the header.        
        ///     Write the data.        
        /// </remarks>
        internal void Write()
        {
            WriteToHeapOnNode();
            _heapOnNode.Write();

        }

        internal void WriteToHeapOnNode()
        {
            int numberOfLeafHeapAllocationsRequired = GetNumberOfLeafHeapAllocationsRequired();

            
            int maximumNumberOfEntriesInLeafPerHeapAllocation = _heapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize /
                                                                EntrySize;

            int maximumNumberOfEntriesInIndexPerHeapAllocation = _heapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize /
                                                                 (BTHHeader.cbKey + 4);

            int rootSize;

            if (numberOfLeafHeapAllocationsRequired == 1)
            {
                rootSize = DataEntries.Count * BTHHeader.EntrySize;
            }
            else
            {
                rootSize = numberOfLeafHeapAllocationsRequired * (BTHHeader.cbKey + 4);
                BTHHeader.bIdxLevels = 1;
            }

            if (numberOfLeafHeapAllocationsRequired > maximumNumberOfEntriesInIndexPerHeapAllocation)
            {
                throw new NotSupportedException("BTree-on-Heap with multi levels is not supported.");
            }

            if (BTHHeader.hidRoot == 0)
            {
                AllocateHeaderAndRoot(rootSize);
            }

            HeapOnNode.WriteData(HeapOnNode.HeapIds[0], BTHHeader.ToBytes());

            if (numberOfLeafHeapAllocationsRequired == 1)
            {
                var leafDataItemCollection = GetLeafDataItemCollections().FirstOrDefault();
                if (leafDataItemCollection != null)
                {
                    HeapOnNode.WriteData(BTHHeader.hidRoot, leafDataItemCollection.Data);
                }

            }
            else if(numberOfLeafHeapAllocationsRequired > 1)
            {
                var indexCollection = new IndexBTHRecordCollection(this);
                foreach (var leafDataItemCollection in GetLeafDataItemCollections())
                {
                    var indexEntry = new IndexBTHRecordEntry();
                    indexEntry.Key = leafDataItemCollection.DataEntries[0].Key;
                    indexEntry.HID = HeapOnNode.WriteData(leafDataItemCollection.Data);
                    indexCollection.Entries.Add(indexEntry);
                }
                HeapOnNode.WriteData(BTHHeader.hidRoot, indexCollection.GetBytes());
            }
        }

        internal IEnumerable<LeafBTHDataItemCollection> GetLeafDataItemCollections()
        {
            int maximumNumberOfEntriesInLeafPerHeapAllocation = _heapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize/
                                                                EntrySize;

            var collection = new LeafBTHDataItemCollection(this);
            foreach (var leafDataItem in DataEntries.Values)
            {
                collection.DataEntries.Add(leafDataItem);
                if (collection.DataEntries.Count == maximumNumberOfEntriesInLeafPerHeapAllocation)
                {
                    collection.WriteToData();
                    yield return collection;
                    collection = new LeafBTHDataItemCollection(this);
                }
            }
            collection.WriteToData();
            yield return collection;
        }


        //internal void AllocateHeaderAndRoot()
        //{
        //    this.AllocateHeaderAndRoot(this.DataEntries.Count * this.BTHHeader.EntrySize);
        //}

        /// <summary>
        ///     Allocates the space for the BTH Header and the allocation specified in hidRoot.
        /// </summary>
        /// <param name="rootSize"></param>
        internal void AllocateHeaderAndRoot(int rootSize)
        {
            BthHeaderHeapId = _heapOnNode.Allocate(BTHHeader.Size);

            if (rootSize > 0)
            {
                BTHHeader.hidRoot = _heapOnNode.Allocate(rootSize);
            }
        }
    }
}
