namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System.Collections.Generic;
    using System.IO;

    internal interface ISLBlock
    {
        byte BlockType { get; set; }

        byte Level { get; set; }

        int EntryCount { get; set; }

        List<ISLEntry> Entries { get; }

        int DataSize { get; }

        int TotalSize { get; }

        int TotalSizeWithoutEntries { get; }

        int MaximumNumberOfEntries { get; }

        IBlockTrailer BlockTrailer { get; }

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);

        void WriteData(BinaryWriter writer);
    }
}
