namespace DRIT.Mail.Pst.BTree
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A concrete leaf node in a B-tree, storing sorted key-value pairs.
    /// </summary>
/// <typeparam name="TKey">The TKey type parameter.</typeparam>
/// <typeparam name="TValue">The TValue type parameter.</typeparam>
    internal class BTreeLeafNode<TKey, TValue> : IBtreeNodeLeaf<TKey, TValue>
        where TKey : IComparable<TKey>
    {
        private readonly List<TKey> _keys;
        private readonly List<TValue> _values;

        public BTreeLeafNode()
        {
            _keys = new List<TKey>();
            _values = new List<TValue>();
        }

        public BTreeLeafNode(IEnumerable<KeyValuePair<TKey, TValue>> entries)
            : this()
        {
            foreach (var entry in entries)
            {
                Add(entry.Key, entry.Value);
            }
        }

        /// <summary>
        ///     Adds a key-value pair, maintaining sorted order.
        /// </summary>
        /// <param name="key">The key value used for the lookup.</param>
        /// <param name="value">The value to process.</param>
        public void Add(TKey key, TValue value)
        {
            int pos = BTreeSearch.BinarySearch(_keys, key);
            if (pos >= 0)
            {
                throw new ArgumentException(
                    string.Format("An entry with key already exists: {0}", key));
            }
            int insertIndex = ~pos;
            _keys.Insert(insertIndex, key);
            _values.Insert(insertIndex, value);
        }

        /// <summary>
        ///     Sets or replaces the value for a key.
        /// </summary>
        /// <param name="key">The key value used for the lookup.</param>
        /// <param name="value">The value to process.</param>
        public void Set(TKey key, TValue value)
        {
            int pos = BTreeSearch.BinarySearch(_keys, key);
            if (pos >= 0)
            {
                _values[pos] = value;
            }
            else
            {
                int insertIndex = ~pos;
                _keys.Insert(insertIndex, key);
                _values.Insert(insertIndex, value);
            }
        }

        /// <summary>
        ///     Removes the entry with the specified key.
        /// </summary>
        /// <param name="key">The key value used for the lookup.</param>
        public bool Remove(TKey key)
        {
            int pos = BTreeSearch.BinarySearch(_keys, key);
            if (pos < 0)
            {
                return false;
            }
            _keys.RemoveAt(pos);
            _values.RemoveAt(pos);
            return true;
        }

        public TValue Lookup(TKey key)
        {
            int pos = BTreeSearch.BinarySearch(_keys, key);
            if (pos < 0)
            {
                return default(TValue);
            }
            return _values[pos];
        }

        public bool TryLookup(TKey key, out TValue value)
        {
            int pos = BTreeSearch.BinarySearch(_keys, key);
            if (pos < 0)
            {
                value = default(TValue);
                return false;
            }
            value = _values[pos];
            return true;
        }

        public TKey GetKey(uint pos)
        {
            if (pos >= _keys.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(pos));
            }
            return _keys[(int)pos];
        }

        public TValue GetValue(uint pos)
        {
            if (pos >= _values.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(pos));
            }
            return _values[(int)pos];
        }

        public uint NumValues
        {
            get { return (uint)_keys.Count; }
        }

        public IEnumerable<TValue> Values
        {
            get { return _values; }
        }

        public int BinarySearch(TKey key)
        {
            return BTreeSearch.BinarySearch(_keys, key);
        }

        public IReadOnlyList<TKey> Keys
        {
            get { return _keys; }
        }
    }
}
