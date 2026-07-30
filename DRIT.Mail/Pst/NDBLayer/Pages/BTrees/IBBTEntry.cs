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

        ushort ReferenceCount { get; set; }
    }
}
