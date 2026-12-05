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
        ///     Gets the number of entries that fit into one leaf heap allocation.
        /// </summary>
        private int LeafEntriesPerAllocation
        {
            get { return Math.Max(1, _heapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize / EntrySize); }
        }

        /// <summary>
        ///     Gets the number of index records (key and HeapID) that fit into one index heap allocation.
        /// </summary>
        private int IndexEntriesPerAllocation
        {
            get { return Math.Max(2, _heapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize / (BTHHeader.cbKey + 4)); }
        }

        /// <summary>
        ///     Gets the number of leaf heap allocations needed for the entries: the entries divided into allocations of
        ///     <see cref="LeafEntriesPerAllocation"/>, with the last one possibly smaller. 0 when there is no entry.
        /// </summary>
        internal int GetNumberOfLeafHeapAllocationsRequired()
        {
            if (DataEntries.Count == 0)
            {
                return 0;
            }

            return (DataEntries.Count + LeafEntriesPerAllocation - 1) / LeafEntriesPerAllocation;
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
            int leafCount = GetNumberOfLeafHeapAllocationsRequired();
            int indexEntriesPerAllocation = IndexEntriesPerAllocation;

            // The number of allocations on each index level above the leaves, from the level just above the leaves
            // up to the root, which is the level with a single allocation.
            var allocationsOnIndexLevel = new List<int>();
            for (int count = leafCount; count > 1;)
            {
                count = (count + indexEntriesPerAllocation - 1) / indexEntriesPerAllocation;
                allocationsOnIndexLevel.Add(count);
            }

            BTHHeader.bIdxLevels = (byte)allocationsOnIndexLevel.Count;

            int rootSize;
            if (leafCount <= 1)
            {
                rootSize = DataEntries.Count * BTHHeader.EntrySize;
            }
            else
            {
                int recordsInRoot = allocationsOnIndexLevel.Count == 1 ? leafCount : allocationsOnIndexLevel[allocationsOnIndexLevel.Count - 2];
                rootSize = recordsInRoot * (BTHHeader.cbKey + 4);
            }

            if (BTHHeader.hidRoot == 0)
            {
                AllocateHeaderAndRoot(rootSize);
            }

            HeapOnNode.WriteData(HeapOnNode.HeapIds[0], BTHHeader.ToBytes());

            if (leafCount == 1)
            {
                var leafDataItemCollection = GetLeafDataItemCollections().First();
                HeapOnNode.WriteData(BTHHeader.hidRoot, leafDataItemCollection.Data);
            }
            else if (leafCount > 1)
            {
                // Level 0: the leaves. Every level above holds the first key and the HeapID of each allocation below.
                var records = new List<IndexBTHRecordEntry>();
                foreach (var leafDataItemCollection in GetLeafDataItemCollections())
                {
                    records.Add(new IndexBTHRecordEntry
                    {
                        Key = leafDataItemCollection.DataEntries[0].Key,
                        HID = HeapOnNode.WriteData(leafDataItemCollection.Data)
                    });
                }

                for (int level = 1; level <= allocationsOnIndexLevel.Count; level++)
                {
                    bool isRoot = level == allocationsOnIndexLevel.Count;
                    var upperRecords = new List<IndexBTHRecordEntry>();
                    foreach (var group in records.GroupEveryShrinkLastAsArrays(indexEntriesPerAllocation))
                    {
                        var indexCollection = new IndexBTHRecordCollection(this);
                        indexCollection.Entries.AddRange(group);
                        var bytes = indexCollection.GetBytes();

                        if (isRoot)
                        {
                            HeapOnNode.WriteData(BTHHeader.hidRoot, bytes);
                        }
                        else
                        {
                            upperRecords.Add(new IndexBTHRecordEntry { Key = group[0].Key, HID = HeapOnNode.WriteData(bytes) });
                        }
                    }

                    records = upperRecords;
                }
            }
        }

        /// <summary>
        ///     Divides the entries, ordered by key, into the leaf allocations. A tree without entries has no leaf.
        /// </summary>
        /// <remarks>
        ///     A BTH is searched by binary search, so the entries are written in ascending key order. The keys are
        ///     little-endian unsigned numbers, compared from the most significant (last) byte.
        /// </remarks>
        internal IEnumerable<LeafBTHDataItemCollection> GetLeafDataItemCollections()
        {
            int entriesPerLeaf = LeafEntriesPerAllocation;

            var ordered = DataEntries.Values.OrderBy(x => x.Key, new LittleEndianKeyComparer());

            foreach (var leafDataItems in ordered.GroupEveryShrinkLastAsArrays(entriesPerLeaf))
            {
                var collection = new LeafBTHDataItemCollection(this);
                collection.DataEntries.AddRange(leafDataItems);
                collection.WriteToData();
                yield return collection;
            }
        }

        private sealed class LittleEndianKeyComparer : IComparer<byte[]>
        {
            public int Compare(byte[] x, byte[] y)
            {
                if (x.Length != y.Length)
                {
                    return x.Length.CompareTo(y.Length);
                }

                for (int i = x.Length - 1; i >= 0; i--)
                {
                    if (x[i] != y[i])
                    {
                        return x[i].CompareTo(y[i]);
                    }
                }

                return 0;
            }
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
