namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Validation;

    /// <summary>     
    ///     XBLOCKs are used when the data associated with a node data that exceeds 8,176 bytes in size. The 
    ///     XBLOCK expands the data that is associated with a node by using an array of BIDs that reference 
    ///     data blocks that contain the data stream associated with the node. A BLOCKTRAILER is present at 
    ///     the end of an XBLOCK, and the end of the BLOCKTRAILER MUST be aligned on a 64-byte boundary.
    /// </summary>
    /// <remarks>
    ///     MS-PST 2.2.2.8.3.2.1 XBLOCK
    /// </remarks>
    internal class AnsiXBlock : AbstractXBlock, IXBlock
    {
        public AnsiXBlock()
            : base(new AnsiBlockTrailer(), NdbConfiguration.AnsiUnicodeBlockSizeIncrement, 4)
        {
        }

        public static int AnsiXBlockMaximumCapacityBytes
        {
            get
            {
                return AnsiXBlockMaximumEntries * (NdbConfiguration.AnsiUnicodeMaximumBlockSize - AnsiBlockTrailer.AnsiBlockTrailerSize);
            }
        }

        public static int AnsiXBlockMaximumEntries
        {
            get
            {
                return (NdbConfiguration.AnsiUnicodeMaximumBlockSize - (1 + 1 + 2 + 4 + AnsiBlockTrailer.AnsiBlockTrailerSize)) / 4;
            }
        }

        public void Read(BinaryReader reader)
        {
            this.Read(reader, new ValidationResults());
        }

        public void Read(BinaryReader reader, ValidationResults validationResults)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
            this.cEnt = reader.ReadUInt16();
            this.lcbTotal = reader.ReadUInt32();

            if (validationResults == null)
            {
                validationResults = new ValidationResults();
            }

            int entryCount = this.GetReadableEntryCount(reader, validationResults, "AnsiXBlock");
            for (int i = 0; i < entryCount; i++)
            {
                this.rgbid.Add(BlockIdNormalizer.ClearReservedBit(reader.ReadUInt32()));
            }

            if (entryCount < this.cEnt)
            {
                return;
            }

            reader.BaseStream.Seek(this.GetPaddingSize(), SeekOrigin.Current);
            this.BlockTrailer.Read(reader);
        }

        public void Write(BinaryWriter writer)
        {
            this.WriteData(writer);
            this.WriteTrailer(writer);
        }

        public void WriteData(BinaryWriter writer)
        {
            writer.Write(this.btype);
            writer.Write(this.cLevel);
            writer.Write(this.cEnt);
            writer.Write(this.lcbTotal);
            for (int i = 0; i < this.cEnt; i++)
            {
                writer.Write(Convert.ToUInt32(this.rgbid[i]));
            }

            int rgbPaddingSize = this.GetPaddingSize();
            writer.BaseStream.Seek(rgbPaddingSize, SeekOrigin.Current);
        }
    }
}
