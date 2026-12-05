namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Validation;

    /// <summary>
    ///     2.2.2.8.3.2.1 XBLOCK
    ///     XBLOCKs are used when the data associated with a node data that exceeds 8,176 bytes in size. The 
    ///     XBLOCK expands the data that is associated with a node by using an array of BIDs that reference 
    ///     data blocks that contain the data stream associated with the node. A BLOCKTRAILER is present at 
    ///     the end of an XBLOCK, and the end of the BLOCKTRAILER MUST be aligned on a 64-byte boundary.
    /// </summary>
    internal class UnicodeXBlock : AbstractXBlock, IXBlock
    {
        public UnicodeXBlock()
            : base(new UnicodeBlockTrailer(), NdbConfiguration.AnsiUnicodeBlockSizeIncrement)
        {
            
        }

        protected UnicodeXBlock(IBlockTrailer blockTrailer, int blockSizeIncrement)
            : base(blockTrailer, blockSizeIncrement)
        {
        }

        public static int UnicodeXBlockMaximumCapacityBytes
        {
            get
            {
                return UnicodeXBlockMaximumEntries * (NdbConfiguration.AnsiUnicodeMaximumBlockSize - UnicodeBlockTrailer.UnicodeBlockTrailerSize);
            }
        }

        public static int UnicodeXBlockMaximumEntries
        {
            get
            {
                return (NdbConfiguration.AnsiUnicodeMaximumBlockSize - (1 + 1 + 2 + 4 + UnicodeBlockTrailer.UnicodeBlockTrailerSize)) / 8;
            }
        }

        public void Read(BinaryReader reader)
        {
            this.Read(reader,new ValidationResults());
        }

        public void Read(BinaryReader reader,ValidationResults validationResult)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
            this.cEnt = reader.ReadUInt16();
            this.lcbTotal = reader.ReadUInt32();

            if (validationResult == null)
            {
                validationResult = new ValidationResults();
            }

            int entryCount = this.GetReadableEntryCount(reader, validationResult, "UnicodeXBlock");
            for (int i = 0; i < entryCount; i++)
            {
                ulong readRgbid = reader.ReadUInt64();
                long referencedBlockId;
                if (BlockIdNormalizer.TryNormalize(readRgbid, out referencedBlockId))
                {
                    this.rgbid.Add(referencedBlockId);
                }
                else
                {
                    // Not a valid block ID: record it and carry on with the remaining entries.
                    validationResult.AddError("NDB", "UnicodeXBlock",
                        string.Format("Block reference 0x{0:X} in the X block is not a valid block ID.", readRgbid));
                }
            }

            if (entryCount < this.cEnt)
            {
                // The block is shorter than it declares; there is no reliable padding or trailer to read.
                return;
            }

            int rgbPaddingSize = this.GetPaddingSize();
            reader.BaseStream.Seek(rgbPaddingSize, SeekOrigin.Current);
            this.BlockTrailer.Read(reader);

            if (this.BlockTrailer.BlockDataSize != this.DataSize)
            {
                validationResult.AddError("NDB", "UnicodeXBlock",
                    string.Format("cb mismatch (read {0}, expected {1})", this.BlockTrailer.BlockDataSize, this.DataSize));
            }
        }

        /// <summary>
        ///     Writes the block data and trailer to the specified writer.
        /// </summary>
        /// <param name="writer"></param>
        public void Write(BinaryWriter writer)
        {
            long start = writer.BaseStream.Position;
            this.WriteData(writer);
            int rgbPaddingSize = this.GetPaddingSize();
            writer.BaseStream.Seek(rgbPaddingSize, SeekOrigin.Current);
            this.WriteTrailer(writer);
            long end = writer.BaseStream.Position;

            if ((end - start)%64 != 0)
            {
                throw new Exception();
            }
        }

        /// <summary>
        ///     Writes the block data to the specified writer.
        /// </summary>
        /// <param name="writer"></param>
        public void WriteData(BinaryWriter writer)
        {
            writer.Write(this.btype);
            writer.Write(this.cLevel);
            writer.Write(this.cEnt);
            writer.Write(this.lcbTotal);
            for (int i = 0; i < this.cEnt; i++)
            {
                writer.Write(Convert.ToUInt64(this.rgbid[i]));
            }


            
            //byte[] rgbPadding = new byte[rgbPaddingSize];

            //for (int i = 0; i < rgbPadding.Length; i++)
            //{
            //    rgbPadding[i] = 0;
            //}
            //writer.Write(rgbPadding);
            
        }

        
    }
}
