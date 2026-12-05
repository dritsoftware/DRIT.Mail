namespace DRIT.Mail.Pst.BTree
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A concrete non-leaf (intermediate) node in a B-tree, storing separator keys
    ///     and child node references.
    /// </summary>
/// <typeparam name="TKey">The TKey type parameter.</typeparam>
/// <typeparam name="TValue">The TValue type parameter.</typeparam>
    internal class BTreeNonLeafNode<TKey, TValue> : IBtreeNodeNonLeaf<TKey, TValue>
        where TKey : IComparable<TKey>
    {
        private readonly List<TKey> _keys;
        private readonly List<IBtreeNode<TKey, TValue>> _children;

        public BTreeNonLeafNode()
        {
            _keys = new List<TKey>();
            _children = new List<IBtreeNode<TKey, TValue>>();
        }

        /// <summary>
        ///     Adds a separator key and its right child.
        ///     The first child must be set via <see cref="SetFirstChild"/>.
        /// </summary>
        /// <param name="separatorKey">The separator key used by the operation.</param>
        /// <param name="child">Specifies the child value.</param>
        public void AddChild(TKey separatorKey, IBtreeNode<TKey, TValue> child)
        {
            if (child == null)
            {
                throw new ArgumentNullException(nameof(child));
            }
            _keys.Add(separatorKey);
            _children.Add(child);
        }

        /// <summary>
        ///     Sets the first (leftmost) child of this node.
        /// </summary>
        /// <param name="child">Specifies the child value.</param>
        public void SetFirstChild(IBtreeNode<TKey, TValue> child)
        {
            if (child == null)
            {
                throw new ArgumentNullException(nameof(child));
            }
            if (_children.Count > 0)
            {
                _children[0] = child;
            }
            else
            {
                _children.Add(child);
            }
        }

        public TValue Lookup(TKey key)
        {
            int childIndex = BTreeSearch.FindChildIndex(_keys, key);
            if (childIndex >= _children.Count)
            {
                return default(TValue);
            }
            return _children[childIndex].Lookup(key);
        }

        public TKey GetKey(uint pos)
        {
            if (pos >= _keys.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(pos));
            }
            return _keys[(int)pos];
        }

        public uint NumValues
        {
            get { return (uint)_keys.Count; }
        }

        public IEnumerable<TValue> Values
        {
            get
            {
                foreach (var child in _children)
                {
                    foreach (var value in child.Values)
                    {
                        yield return value;
                    }
                }
            }
        }

        public int BinarySearch(TKey key)
        {
            return BTreeSearch.BinarySearch(_keys, key);
        }

        public IReadOnlyList<TKey> Keys
        {
            get { return _keys; }
        }

        public IReadOnlyList<IBtreeNode<TKey, TValue>> Children
        {
            get { return _children; }
        }
    }
}
