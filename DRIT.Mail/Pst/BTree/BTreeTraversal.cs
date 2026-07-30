namespace DRIT.Mail.Pst.BTree
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     Provides generic B-tree traversal algorithms shared between the NDB and LTP layers.
    /// </summary>
    internal static class BTreeTraversal
    {
        /// <summary>
        ///     Enumerates all values in the B-tree rooted at the specified node,
        ///     using an explicit stack to avoid recursion.
        /// </summary>
        /// <typeparam name="TKey">The key type. Must be IComparable.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="root">The root node of the B-tree.</param>
        /// <returns>All values in the tree, in key order.</returns>
        public static IEnumerable<TValue> EnumerateAllValues<TKey, TValue>(IBtreeNode<TKey, TValue> root)
            where TKey : IComparable<TKey>
        {
            if (root == null)
            {
                yield break;
            }

            var stack = new Stack<IBtreeNode<TKey, TValue>>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                var current = stack.Pop();

                if (current is IBtreeNodeLeaf<TKey, TValue>)
                {
                    foreach (var value in current.Values)
                    {
                        yield return value;
                    }
                }
                else if (current is BTreeNonLeafNode<TKey, TValue>)
                {
                    var nonLeaf = (BTreeNonLeafNode<TKey, TValue>)current;
                    for (int i = nonLeaf.Children.Count - 1; i >= 0; i--)
                    {
                        stack.Push(nonLeaf.Children[i]);
                    }
                }
                else
                {
                    foreach (var value in current.Values)
                    {
                        yield return value;
                    }
                }
            }
        }

        /// <summary>
        ///     Looks up a value by key in the B-tree rooted at the specified node.
        /// </summary>
        /// <typeparam name="TKey">The key type. Must be IComparable.</typeparam>
        /// <typeparam name="TValue">The value type.</typeparam>
        /// <param name="root">The root node of the B-tree.</param>
        /// <param name="key">The key to look up.</param>
        /// <returns>The value associated with the key, or default(TValue) if not found.</returns>
        public static TValue Lookup<TKey, TValue>(IBtreeNode<TKey, TValue> root, TKey key)
            where TKey : IComparable<TKey>
        {
            if (root == null)
            {
                return default(TValue);
            }
            return root.Lookup(key);
        }
    }
}