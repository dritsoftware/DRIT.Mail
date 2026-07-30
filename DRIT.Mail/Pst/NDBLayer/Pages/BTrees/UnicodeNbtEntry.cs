namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    /// <para>NBT Leaf Entry</para>
    /// <para>An array of these are used on leaf NBT pages. It describes a node.</para>
    /// <para>[MS-PST] 2.2.2.7.7.4</para>
    /// </summary>
    internal class UnicodeNbtEntry : AbstractNodeEntry, INbtEntry
    {
        public const int UnicodeNbtEntrySize = 32;

        public UnicodeNbtEntry()
        {
            
        }

        /// <summary>
        /// The parent node id
        /// </summary>
        public NodeID ParentNid { get; set; }

        public uint dwPadding;

        public int GetEntrySize()
        {
            return UnicodeNbtEntrySize;
        }

        public override string ToString()
        {
            return this._nid.ToString();
        }

        
    }
}
