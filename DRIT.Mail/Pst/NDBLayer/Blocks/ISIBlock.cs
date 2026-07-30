using System.Collections.Generic;

namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System.IO;

    internal interface ISIBlock
    {
        byte BlockType { get; set; }

        byte Level { get; set; }

        int EntryCount { get; set; }

        List<ISIEntry> Entries { get; }

        int Size { get; }

        int SizeWithoutEntries { get; }

        int MaximumNumberOfEntries { get; }

        IBlockTrailer BlockTrailer { get; }

        void Read(BinaryReader reader);

        void Write(BinaryWriter writer);

        void WriteData(BinaryWriter writer);
    }
}
