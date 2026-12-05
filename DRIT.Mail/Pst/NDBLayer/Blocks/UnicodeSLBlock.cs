namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    internal class UnicodeSLBlock : ISLBlock
    {
        private readonly int _blockSizeIncrement;

        private readonly int _maximumBlockSize;

        public UnicodeSLBlock()
            : this(new UnicodeBlockTrailer(), NdbConfiguration.AnsiUnicodeBlockSizeIncrement, NdbConfiguration.AnsiUnicodeMaximumBlockSize)
        {
        }

        protected UnicodeSLBlock(IBlockTrailer trailer, int blockSizeIncrement, int maximumBlockSize)
        {
            this.blockTrailer = trailer;
            this._blockSizeIncrement = blockSizeIncrement;
            this._maximumBlockSize = maximumBlockSize;
            this.rgentries = new List<ISLEntry>();

            this.btype = 0x02;
            this.cLevel = 0;
            this.dwPadding = 0;
        }

        /// <summary>
        ///     Block type; MUST be set to 0x02.
        /// </summary>
        public byte btype;

        /// <summary>
        ///     MUST be set to 0x00.
        /// </summary>
        public byte cLevel;

        /// <summary>
        ///     The number of SLENTRYs in the SLBLOCK.
        /// </summary>
        public ushort cEnt;

        /// <summary>
        ///     Padding; MUST be set to zero.
        /// </summary>
        public uint dwPadding;

        /// <summary>
        ///     rgentries (variable size): 
        ///     Array of SLENTRY structures. The size is equal to the number of 
        ///     entries indicated by cEnt multiplied by the size of an SLENTRY (24 bytes for Unicode PST 
        ///     files, 12 bytes for ANSI PST Files).
        /// </summary>
        public List<ISLEntry> rgentries;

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

        public List<ISLEntry> Entries
        {
            get
            {
                return this.rgentries;
            }
        }
        public int PaddingSize
        {
            get
            {
                return (this._blockSizeIncrement - (this.TotalSize % this._blockSizeIncrement)) % this._blockSizeIncrement;
            }
        }

        internal static int CalculatePaddingSize(int size)
        {
            if (size <= 64)
            {
                return 64 - size;
            }

            

            int numberOfBlockIncrementsRequired = (size / 64) + 1;

            if (size % 64 == 0)
            {
                return 0;
            }

            int rgbPaddingSize =
                (64 * numberOfBlockIncrementsRequired) - size;

            return rgbPaddingSize;
        }

        public int TotalSize
        {
            get
            {
                return this.TotalSizeWithoutEntries + +(this.cEnt * UnicodeSLEntry.UnicodeSLEntrySize);
            }
        }

        public int DataSize
        {
            get
            {
                return this.DataSizeWithoutEntries + +(this.cEnt * UnicodeSLEntry.UnicodeSLEntrySize);
            }
        }

        public int TotalSizeWithoutEntries
        {
            get
            {
                return 1 + 1 + 2 + 4 + this.blockTrailer.Size;
            }
        }

        public int DataSizeWithoutEntries
        {
            get
            {
                return 1 + 1 + 2 + 4;
            }
        }

        public int MaximumNumberOfEntries
        {
            get
            {
                return (this._maximumBlockSize - this.TotalSizeWithoutEntries) / UnicodeSLEntry.UnicodeSLEntrySize;
            }
        }

        public IBlockTrailer BlockTrailer
        {
            get
            {
                return this.blockTrailer;
            }
        }

        public IBlockTrailer blockTrailer;

        public void Read(BinaryReader reader)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
            this.cEnt = reader.ReadUInt16();
            this.dwPadding = reader.ReadUInt32();
            for (int i = 0; i < this.cEnt; i++)
            {
                var entry = new UnicodeSLEntry();
                entry.Read(reader);
                this.rgentries.Add(entry);
            }
            
            reader.BaseStream.Seek(this.PaddingSize, SeekOrigin.Current);
            
            this.blockTrailer.Read(reader);
        }

        public void Write(BinaryWriter writer)
        {
            //if (writer.BaseStream is BoundStream)
            //{
            //    var boundStream = (Bo)writer.BaseStream 
            //}
            this.WriteData(writer);
            writer.Seek(this.PaddingSize, SeekOrigin.Current);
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
        }

        internal void WriteTrailer(BinaryWriter writer)
        {
            this.blockTrailer.Write(writer);
        }
    }
}
