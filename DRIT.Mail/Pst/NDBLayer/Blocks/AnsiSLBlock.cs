namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Pst.Algorithms;

    internal class AnsiSLBlock : ISLBlock
    {
        public AnsiSLBlock()
        {
            this.blockTrailer = new AnsiBlockTrailer();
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
                return (64 - (this.TotalSize % 64)) % 64;
            }
        }

        public int DataSize { get; private set; } //TODO!!!
        public int TotalSize
        {
            get
            {
                return this.TotalSizeWithoutEntries + +(this.cEnt * AnsiSLEntry.AnsiSLEntrySize);
            }
        }

        public int TotalSizeWithoutEntries
        {
            get
            {
                // btype, cLevel and cEnt; the 4 bytes of padding of the 64-bit layout are not present in 32-bit files.
                return 1 + 1 + 2 + AnsiBlockTrailer.AnsiBlockTrailerSize;
            }
        }

        public int MaximumNumberOfEntries
        {
            get
            {
                return (NdbConfiguration.AnsiUnicodeMaximumBlockSize - this.TotalSizeWithoutEntries) / AnsiSLEntry.AnsiSLEntrySize;
            }
        }

        public IBlockTrailer BlockTrailer
        {
            get
            {
                return this.blockTrailer;
            }
        }

        public AnsiBlockTrailer blockTrailer;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <remarks>
        ///     The specifiaction contains a 4 byte dwPadding, but it is not present in the sample ANSI PST. 
        /// </remarks>
        public void Read(BinaryReader reader)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
            this.cEnt = reader.ReadUInt16();
            
            for (int i = 0; i < this.cEnt; i++)
            {
                var entry = new AnsiSLEntry();
                entry.Read(reader);
                this.rgentries.Add(entry);
            }

            reader.BaseStream.Seek(this.PaddingSize, SeekOrigin.Current);
            this.blockTrailer.Read(reader);
        }

        public void Write(BinaryWriter writer)
        {
            this.WriteData(writer);
            writer.Seek(this.PaddingSize, SeekOrigin.Current);
            this.WriteTrailer(writer);
        }

        public void WriteData(BinaryWriter writer)
        {
            writer.Write(this.btype);
            writer.Write(this.cLevel);
            writer.Write(this.cEnt);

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
