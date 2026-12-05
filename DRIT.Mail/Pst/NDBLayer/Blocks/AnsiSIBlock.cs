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
    internal class AnsiSIBlock : ISIBlock
    {
        public AnsiSIBlock()
        {
            this.blockTrailer = new AnsiBlockTrailer();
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

        public IBlockTrailer BlockTrailer
        {
            get
            {
                return this.blockTrailer;
            }
        }

        public AnsiBlockTrailer blockTrailer;

        public int Size
        {
            get
            {
                return this.SizeWithoutEntries + +(this.cEnt * AnsiSIEntry.AnsiSIEntrySize);
            }
        }

        public int SizeWithoutEntries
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
                return (NdbConfiguration.AnsiUnicodeMaximumBlockSize - this.SizeWithoutEntries) / AnsiSIEntry.AnsiSIEntrySize;
            }
        }

        public int PaddingSize
        {
            get
            {
                return (64 - (this.Size % 64)) % 64;
            }
        }

        public void Read(BinaryReader reader)
        {
            this.btype = reader.ReadByte();
            this.cLevel = reader.ReadByte();
            this.cEnt = reader.ReadUInt16();
            for (int i = 0; i < this.cEnt; i++)
            {
                var entry = new AnsiSIEntry();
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
            for (int i = 0; i < this.cEnt; i++)
            {
                this.rgentries[i].Write(writer);
            }
            writer.Seek(this.PaddingSize, SeekOrigin.Current);
        }

        internal void WriteTrailer(BinaryWriter writer)
        {
            this.blockTrailer.Write(writer);
        }
}
}
