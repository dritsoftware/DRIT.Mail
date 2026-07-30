namespace DRIT.Mail.Pst.BTree
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Provides generic B-tree search algorithms shared between the NDB and LTP layers.
    /// </summary>
    internal static class BTreeSearch
    {
        /// <summary>
        ///     Performs a binary search over a sorted list of keys.
        /// </summary>
        /// <typeparam name="TKey">The key type. Must be IComparable.</typeparam>
        /// <param name="keys">The sorted list of keys.</param>
        /// <param name="key">The key to find.</param>
        /// <returns>
        ///     If the key is found, the index of the key.
        ///     If the key is not found, the bitwise complement of the index of the first element larger than the key.
        /// </returns>
        public static int BinarySearch<TKey>(IList<TKey> keys, TKey key) where TKey : IComparable<TKey>
        {
            if (keys == null)
            {
                throw new ArgumentNullException(nameof(keys));
            }

            int low = 0;
            int high = keys.Count - 1;

            while (low <= high)
            {
                int mid = low + ((high - low) >> 1);
                int comparison = keys[mid].CompareTo(key);

                if (comparison == 0)
                {
                    return mid;
                }
                if (comparison < 0)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return ~low;
        }

        /// <summary>
        ///     Finds the child index for a key in a non-leaf node.
        ///     In a B-tree non-leaf node with N keys, there are N+1 children.
        ///     Child 0 covers keys less than keys[0], child i covers keys between keys[i-1] and keys[i],
        ///     and child N covers keys greater than or equal to keys[N-1].
        /// </summary>
        /// <typeparam name="TKey">The key type. Must be IComparable.</typeparam>
        /// <param name="keys">The sorted list of separator keys.</param>
        /// <param name="key">The key to route.</param>
        /// <returns>The child index (0 to keys.Count inclusive).</returns>
        public static int FindChildIndex<TKey>(IList<TKey> keys, TKey key) where TKey : IComparable<TKey>
        {
            if (keys == null || keys.Count == 0)
            {
                return 0;
            }

            int result = BinarySearch(keys, key);

            if (result >= 0)
            {
                return result + 1;
            }

            return ~result;
        }
    }
}