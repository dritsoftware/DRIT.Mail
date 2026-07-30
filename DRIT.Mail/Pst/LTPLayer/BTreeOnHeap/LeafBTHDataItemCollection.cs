namespace DRIT.Mail.Pst.LTPLayer.BTreeOnHeap
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     Represents a collection of data BTH items on a single Heap allocation. 
    /// </summary>
    internal class LeafBTHDataItemCollection
    {
        public List<LeafBTHDataItem> DataEntries;
        
        public BTreeOnHeapReaderWriter BTree;

        public byte[] Data;

        public LeafBTHDataItemCollection(BTreeOnHeapReaderWriter bTree)
        {
            BTree = bTree;
            DataEntries = new List<LeafBTHDataItem>();
        }

        /// <summary>
        ///     Initializes a new instance of 
        /// </summary>
        /// <param name="hid">HeapID of the allocation of BTH items</param>
        /// <param name="bTree"></param>
        public LeafBTHDataItemCollection(HeapID hid, BTreeOnHeapReaderWriter bTree) :this(bTree)
        {
            
            var bytes = bTree.GetData(hid);
            Data = bytes;
            if (Data != null)
            {
                using (var stream = new MemoryStream(bytes))
                {
                    for (int i = 0; i < Data.Length; i += EntrySize)
                    {
                        var item = new LeafBTHDataItem();
                        item.Read(new BinaryReader(stream), BTree.BTHHeader.cbKey, BTree.BTHHeader.cbEnt);
                        DataEntries.Add(item);
                    }
                }
            }
            else
            {
                //TODO Validator logging
            }
        }

        /// <summary>
        ///     Gets the size of the entry which is the sum of cbKey and cbEnt.
        /// </summary>
        private int EntrySize
        {
            get
            {
                return (int)(BTree.BTHHeader.cbKey + BTree.BTHHeader.cbEnt);
            }
        }

        public void WriteToData()
        {
            using (var entriesStream = new MemoryStream())
            {
                var writer = new BinaryWriter(entriesStream);

                foreach (var value in DataEntries)
                {
                    writer.Write(value.ToBytes());
                }

                Data = entriesStream.ToArray();
            }
        }
    }
}
