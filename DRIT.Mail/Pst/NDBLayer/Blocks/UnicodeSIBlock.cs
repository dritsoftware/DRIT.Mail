namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Pst.Algorithms;

    /// <summary>
    ///     An SIBLOCK is a block that contains an array of SIENTRYs. 
    ///     It is used to extend the number of subnodes that a node can reference by chaining SLBLOCKS.
    ///     2.2.2.8.3.3.2 SIBLOCKs
    /// </summary>
    internal class UnicodeSIBlock : ISIBlock
    {
        private readonly int _blockSizeIncrement;

        private readonly int _maximumBlockSize;

        public UnicodeSIBlock()
            : this(new UnicodeBlockTrailer(), NdbConfiguration.AnsiUnicodeBlockSizeIncrement, NdbConfiguration.AnsiUnicodeMaximumBlockSize)
        {
        }

        protected UnicodeSIBlock(IBlockTrailer trailer, int blockSizeIncrement, int maximumBlockSize)
        {
            this.blockTrailer = trailer;
            this._blockSizeIncrement = blockSizeIncrement;
            this._maximumBlockSize = maximumBlockSize;
            this.rgentries = new List<ISIEntry>();
            this.btype = 0x02;
            this.cLevel = 0x01;
        }
        /// <summary>
        ///     Block type; MUST be set to 0x02.
        /// </summary>
        public byte btype;

        /// <summary>
        ///     MUST be set to 0x01.
        /// </summary>
        public byte cLevel;

        /// <summary>
        ///     The number of SIENTRYs in the SIBLOCK.
        /// </summary>
        public ushort cEnt;

        /// <summary>
        ///     Padding; MUST be set to zero.
        /// </summary>
        public uint dwPadding;

        /// <summary>
        ///     Array of SIENTRY structures. The size is equal to the number of entries indicated by cEnt multiplied by the size of an SIENTRY (16 bytes for Unicode PST files, 8 bytes for ANSI PST Files). 
        /// </summary>
        public List<ISIEntry> rgentries;

        /// <summary>
        ///     This field is present if the total size of all of the other fields is not a multiple of 64. 
        ///     The size of this field is the smallest number of bytes required to make the size of the SLBLOCK a multiple of 64. 
        ///     Implementations MUST ignore this field.
        /// </summary>
        public byte[] rgbPadding;

        public byte BlockType
        {
            get
            {
                return this.btype;
            }

            set
            {
                this.btype = value;
            }
        }

        public byte Level
        {
            get
            {
                return this.cLevel;
            }

            set
            {
                this.cLevel = value;
            }
        }

        public int EntryCount
        {
            get
            {
                return this.cEnt;
            }

            set
            {
                this.cEnt = Convert.ToUInt16(value);
            }

        }

        public List<ISIEntry> Entries
        {
            get
            {
                return this.rgentries;
            }
        }

        public IBlockTrailer blockTrailer;

        public int Size
        {
            get
            {
                return this.SizeWithoutEntries + +(this.cEnt * UnicodeSIEntry.UnicodeSIEntrySize);
            }
        }

        public int SizeWithoutEntries
        {
            get
            {
                return 1 + 1 + 2 + 4 + this.blockTrailer.Size;
            }
        }

        public int MaximumNumberOfEntries
        {
            get
            {
                return (this._maximumBlockSize - this.SizeWithoutEntries) / UnicodeSIEntry.UnicodeSIEntrySize;
            }
        }

        /// <summary>
        ///     Gets the number of padding bytes between the last entry and the block trailer.
        /// </summary>
        /// <remarks>
        ///     <see cref="Size"/> already includes the block trailer, and the whole block (entries, padding and
        ///     trailer) must be a multiple of 64 bytes, so the padding is the distance from <see cref="Size"/>
        ///     up to the next multiple of 64 (zero when it already is one).
        ///     Reference: MS-PST 2.2.2.8.3.3.2 SIBLOCKs (rgbPadding).
        /// </remarks>
        public int PaddingSize
        {
            get
            {
                return (this._blockSizeIncrement - (this.Size % this._blockSizeIncrement)) % this._blockSizeIncrement;
            }
        }

        public IBlockTrailer BlockTrailer
        {
            get
            {
                return this.blockTrailer;
            }
        }

        public void Read(BinaryReader reader)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
            this.cEnt = reader.ReadUInt16();
            this.dwPadding = reader.ReadUInt32();
            
            for (int i = 0; i < this.cEnt; i++)
            {
                var entry = new UnicodeSIEntry();
                entry.Read(reader);
                this.rgentries.Add(entry);
            }
            reader.BaseStream.Seek(this.PaddingSize, SeekOrigin.Current);
            this.blockTrailer.Read(reader);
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
            writer.Write(this.dwPadding);
            for (int i = 0; i < this.cEnt; i++)
            {
                this.rgentries[i].Write(writer);
            }
            writer.BaseStream.Seek(this.PaddingSize, SeekOrigin.Current);
        }

        internal void WriteTrailer(BinaryWriter writer)
        {
            this.blockTrailer.Write(writer);
        }
    }
}
