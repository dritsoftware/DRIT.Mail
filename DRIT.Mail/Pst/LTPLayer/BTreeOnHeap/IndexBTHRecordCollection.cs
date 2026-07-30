using System.IO;

namespace DRIT.Mail.Pst.LTPLayer.BTreeOnHeap
{
    using DRIT.Mail.Pst.BTree;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using System;
    using System.Collections.Generic;

    internal class IndexBTHRecordCollection : IBtreeNode<ByteArrayKey, LeafBTHDataItem>
    {
        private BTreeOnHeapReaderWriter tree;

        public HeapID HID;
        public int Level;

        public List<IndexBTHRecordEntry> Entries;

        public List<IndexBTHRecordCollection> Children;

        public LeafBTHDataItemCollection Data;

        public IndexBTHRecordCollection(BTreeOnHeapReaderWriter tree)
        {
            this.tree = tree;
            Entries = new List<IndexBTHRecordEntry>();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="hid"></param>
        /// <param name="tree"></param>
        /// <param name="level"></param>
        /// <remarks>
        ///
        /// </remarks>
        public IndexBTHRecordCollection(HeapID hid, BTreeOnHeapReaderWriter tree, int level):this(tree)
        {
            Level = level;
            HID = hid;

            if (level == 0)
            {
                Data = new LeafBTHDataItemCollection(hid, tree);

            }
            else
            {
                var bytes = tree.GetData(hid);
                for (int i = 0; i < bytes.Length; i += (int)tree.BTHHeader.cbKey + 4)
                {
                    Entries.Add(new IndexBTHRecordEntry(bytes, i, tree.BTHHeader));
                }
                Children = new List<IndexBTHRecordCollection>();
                foreach (var entry in Entries)
                {
                    Children.Add(new IndexBTHRecordCollection(entry.HID, tree, level - 1));
                }
            }

        }

        public byte[] GetBytes()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);

                foreach (var entry in Entries)
                {
                    writer.Write(entry.Key);
                    writer.Write(entry.HID.Value);
                }

                return stream.ToArray();
            }
        }

        public LeafBTHDataItem Lookup(ByteArrayKey key)
        {
            if (Level == 0)
            {
                return LookupInLeaf(key);
            }

            int childIndex = BTreeSearch.FindChildIndex(GetSeparatorKeys(), key);
            if (childIndex >= Children.Count)
            {
                return null;
            }
            return Children[childIndex].Lookup(key);
        }

        private LeafBTHDataItem LookupInLeaf(ByteArrayKey key)
        {
            if (Data == null || Data.DataEntries == null)
            {
                return null;
            }
            foreach (var entry in Data.DataEntries)
            {
                if (new ByteArrayKey(entry.Key).CompareTo(key) == 0)
                {
                    return entry;
                }
            }
            return null;
        }

        private List<ByteArrayKey> GetSeparatorKeys()
        {
            var keys = new List<ByteArrayKey>(Entries.Count);
            foreach (var entry in Entries)
            {
                keys.Add(new ByteArrayKey(entry.Key));
            }
            return keys;
        }

        public ByteArrayKey GetKey(uint pos)
        {
            if (Level == 0)
            {
                if (Data != null && Data.DataEntries != null && pos < Data.DataEntries.Count)
                {
                    return new ByteArrayKey(Data.DataEntries[(int)pos].Key);
                }
                throw new ArgumentOutOfRangeException(nameof(pos));
            }
            if (pos >= Entries.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(pos));
            }
            return new ByteArrayKey(Entries[(int)pos].Key);
        }

        public uint NumValues
        {
            get
            {
                if (Level == 0)
                {
                    return Data != null && Data.DataEntries != null
                        ? (uint)Data.DataEntries.Count
                        : 0;
                }
                return (uint)Entries.Count;
            }
        }

        public IEnumerable<LeafBTHDataItem> Values
        {
            get
            {
                if (Level == 0)
                {
                    if (Data != null && Data.DataEntries != null)
                    {
                        foreach (var entry in Data.DataEntries)
                        {
                            yield return entry;
                        }
                    }
                    yield break;
                }

                if (Children != null)
                {
                    foreach (var child in Children)
                    {
                        foreach (var value in child.Values)
                        {
                            yield return value;
                        }
                    }
                }
            }
        }

        public int BinarySearch(ByteArrayKey key)
        {
            if (Level == 0)
            {
                return BTreeSearch.BinarySearch(GetLeafKeys(), key);
            }
            return BTreeSearch.BinarySearch(GetSeparatorKeys(), key);
        }

        private List<ByteArrayKey> GetLeafKeys()
        {
            var keys = new List<ByteArrayKey>();
            if (Data != null && Data.DataEntries != null)
            {
                foreach (var entry in Data.DataEntries)
                {
                    keys.Add(new ByteArrayKey(entry.Key));
                }
            }
            return keys;
        }
    }
}