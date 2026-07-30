namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using System;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    /// <para>NBT Leaf Entry</para>
    /// <para>An array of these are used on leaf NBT pages. It describes a node.</para>
    /// <para>[MS-PST] 2.2.2.7.7.4</para>
    /// </summary>
    internal class AnsiNbtEntry : AbstractNodeEntry, INbtEntry
    {
        public const int AnsiNbtEntrySize = 16;

        public AnsiNbtEntry()
        {
            
        }

        /// <summary>
        /// The parent node id
        /// </summary>
        public NodeID ParentNid { get;  set; }

        public int GetEntrySize()
        {
            return AnsiNbtEntrySize;
        }

        public override string ToString()
        {
            return this._nid.ToString();
        }
    }
}
