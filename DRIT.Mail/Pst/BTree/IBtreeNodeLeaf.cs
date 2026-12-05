namespace DRIT.Mail.Pst.BTree
{
    using System;

    /// <summary>
    /// <para>Represents a leaf node in a BTree structure</para> 
    /// <para>
    /// Classes which model a leaf of a BTree structure inherit from this.
    /// </para>
    /// </summary>
/// <typeparam name="TKey">The TKey type parameter.</typeparam>
/// <typeparam name="TValue">The TValue type parameter.</typeparam>
    internal interface IBtreeNodeLeaf<TKey, TValue> : IBtreeNode<TKey, TValue> where TKey : IComparable<TKey>
    {
        TValue GetValue(uint pos);
    }
}
