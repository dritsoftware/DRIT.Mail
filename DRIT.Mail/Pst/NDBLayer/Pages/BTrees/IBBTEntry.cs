namespace DRIT.Mail.Pst.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal interface IBBTEntry : IEntry
    {
        IBlockReference BlockReference { get; }

        int AlignedBlockSize { get; }

        int UnalignedBlockSize { get; set; }

        long GetBlockSignature();

        long GetBlockStartPosition();

        ushort Size { get; set; }

        /// <summary>
        ///     Gets the size of the data after inflating it. It differs from <see cref="UnalignedBlockSize"/> only for a block
        ///     of a Unicode 4K file that is stored compressed (zlib).
        /// </summary>
        int InflatedBlockSize { get; }

        /// <summary>
        ///     Gets whether the data of the block is stored compressed (zlib): only in Unicode 4K files.
        /// </summary>
        bool IsCompressed { get; }

        ushort ReferenceCount { get; set; }
    }
}
