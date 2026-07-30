namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal interface IBlockTrailer
    {
        int BlockDataSize { get; set; }

        int BlockSignature { get; set; }

        long Crc { get; set; }

        IBlockId BlockId { get; }

        int Size { get; }

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);
    }
}
