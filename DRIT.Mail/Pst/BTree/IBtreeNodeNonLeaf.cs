namespace DRIT.Mail.Pst.BTree
{
    using System;

    /// <summary>
    /// <para>
    /// Represents a non-leaf node in a BTree structure
    /// </para>
    /// Classes which model a non-leaf of a BTree structure inherit from this.
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    internal interface IBtreeNodeNonLeaf<TKey, TValue> : IBtreeNode<TKey, TValue> where TKey : IComparable<TKey>
    {
    }
}
