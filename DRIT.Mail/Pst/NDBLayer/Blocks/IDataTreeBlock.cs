using System.Collections.Generic;

namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System.IO;

    using DRIT.Mail.Pst.Validation;

    internal interface IDataTreeBlock
    {
        byte BlockType { get; set; }

        byte Level { get; set; }

        int EntryCount { get; set; }

        int DataSize { get; }

        int TotalSize { get; }

        long TotalBytes { get; set; }

        void AddReferenceDataBlockRange(IEnumerable<long> referenceDataBlocks);

        IEnumerable<long> ReferenceDataBlocks { get; }

        void Read(BinaryReader reader);

        /// <summary>
        ///     Reads the block and records corruption in <paramref name="validationResults"/> instead of failing.
        /// </summary>
        void Read(BinaryReader reader, ValidationResults validationResults);

        void Write(BinaryWriter writer);

        void WriteData(BinaryWriter writer);

        IBlockTrailer BlockTrailer { get; }
    }
}
