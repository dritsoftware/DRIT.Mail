namespace DRIT.Mail.Pst.NDBLayer.Pages
{
    /// <summary>
    /// <para>Valid page types</para>
    /// <para>Used in the PageType and page_type_repeat fields of the page trailer.</para>
    /// <para>[MS-PST] 2.2.2.7.1/ptype</para>
    /// </summary>
    internal enum PageType : byte
    {
        /// <summary>
        /// A BBT (Blocks BTree) page
        /// </summary>
        ptypeBBT = 0x80,

        /// <summary>
        /// A NBT (Nodes BTree) page
        /// </summary>
        ptypeNBT = 0x81,

        /// <summary>
        /// deprecated: A FMap (Free Map) page
        /// </summary>
        ptypeFMap = 0x82,

        /// <summary>
        /// deprecated: A PMap (Page Map) page
        /// </summary>
        ptypePMap = 0x83,

        /// <summary>
        /// An AMap (Allocation Map) page
        /// </summary>
        ptypeAMap = 0x84,

        /// <summary>
        /// deprecated: A FPMap (Free Page Map) page. Unicode stores only.
        /// </summary>
        ptypeFPMap = 0x85,

        /// <summary>
        /// A DList (Density List) page
        /// </summary>
        ptypeDL = 0x86
    }
}
