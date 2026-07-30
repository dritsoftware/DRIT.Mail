namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    /// <summary>
    /// <para>Different heap client signature types</para>
    /// <para>[MS-PST] 2.3.1.2 <bold>ClientSig</bold></para>
    /// </summary>
    internal enum HeapClientSignature : byte
    {
        /// <summary>
        /// Internal
        /// </summary>
        Reserved1 = 0x6C,

        /// <summary>
        /// Table context
        /// </summary>
        TableContext = 0x7C,

        /// <summary>
        /// Internal
        /// </summary>
        Reserved2 = 0x8C,

        /// <summary>
        /// Internal
        /// </summary>
        Reserved3 = 0x9C,

        /// <summary>
        /// deprecated Internal
        /// </summary>
        Reserved4 = 0xA5,

        /// <summary>
        /// deprecated Internal
        /// </summary>
        Reserved5 = 0xAC,

        /// <summary>
        /// BTree on Heap
        /// </summary>
        BTreeOnHeap = 0xB5,

        /// <summary>
        /// Property Context
        /// </summary>
        PropertyContext = 0xBC
    }
}
