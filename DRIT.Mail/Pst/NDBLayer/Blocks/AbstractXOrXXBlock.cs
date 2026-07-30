namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    internal abstract class AbstractXOrXXBlock
    {
        protected AbstractXOrXXBlock(IBlockTrailer blockTrailer, int blockSizeIncrement, byte cLevel, int bidSize = 8)
        {
            this.rgbid = new List<long>();
            this._blockTrailer = blockTrailer;
            this._blockSizeIncrement = blockSizeIncrement;
            this._bidSize = bidSize;
            this.btype = 1;
            this.cLevel = cLevel;
        }

        /// <summary>
        ///     btype (1 byte): 
        ///     Block type; MUST be set to 0x01 to indicate an XBLOCK or XXBLOCK.
        /// </summary>
        public byte btype;

        /// <summary>
        ///     MUST be set to 0x01 to indicate an XBLOCK.
        ///     MUST be set to 0x02 to indicate and XXBLOCK.
        /// </summary>
        public byte cLevel;

        /// <summary>
        ///     cEnt (2 bytes): 
        ///     The count of BID entries in the XBLOCK or XXBLOCK.
        /// </summary>
        public ushort cEnt;

        /// <summary>
        ///     Total count of bytes of all the external data stored in the data blocks 
        ///     referenced by XBLOCK.
        ///     Total count of bytes of all the external data stored in XBLOCKs under this 
        ///     XXBLOCK.
        /// </summary>
        public uint lcbTotal;

        /// <summary>
        ///     rgbid (variable): 
        ///     Array of BIDs that reference data blocks.
        ///     Array of BIDs that reference XBLOCKs.
        ///     The size is equal to the number of 
        ///     entries indicated by cEnt multiplied by the size of a BID (8 bytes for Unicode PST files, 4 
        ///     bytes for ANSI PST files).
        /// </summary>
        public List<long> rgbid;

        /// <summary>
        ///     This field is present if the total size of all of the other fields is not a multiple of 64. 
        ///     The size of this field is the smallest number of bytes required to make the size of the SLBLOCK a multiple of 64. 
        ///     Implementations MUST ignore this field.
        /// </summary>
        private byte[] rgbPadding;

        protected int _blockSizeIncrement;

        private int _bidSize;

        private IBlockTrailer _blockTrailer;

        public IBlockTrailer BlockTrailer
        {
            get
            {
                return this._blockTrailer;
            }
        }



        public int DataSize
        {
            get
            {
                return 1 + 1 + 2 + 4 + (this.cEnt * this._bidSize);
            }
        }

        public int TotalSize
        {
            get
            {
                return this.DataSize + this.BlockTrailer.Size;
            }
        }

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

        public long TotalBytes
        {
            get
            {
                return this.lcbTotal;
            }

            set
            {
                this.lcbTotal = Convert.ToUInt32(value);
            }
        }

        public IEnumerable<long> ReferenceDataBlocks
        {
            get
            {
                return this.rgbid;
            }
        }

        public void AddReferenceDataBlockRange(IEnumerable<long> referenceDataBlocks)
        {
            this.rgbid.AddRange(referenceDataBlocks);
        }
        internal int GetPaddingSize()
        {
            if (this.TotalSize <= this._blockSizeIncrement)
            {
                return this._blockSizeIncrement - this.TotalSize;
            }

            if (this.TotalSize % 64 == 0)
            {
                return 0;
            }

            int numberOfBlockIncrementsRequired = (this.TotalSize/this._blockSizeIncrement) + 1;
            int rgbPaddingSize =
                (this._blockSizeIncrement * numberOfBlockIncrementsRequired) - this.TotalSize;
            
            return rgbPaddingSize;
        }

        /// <summary>
        ///     Writes the block trailer to the specified writer.
        /// </summary>
        /// <param name="writer"></param>
        internal void WriteTrailer(BinaryWriter writer)
        {
            this.BlockTrailer.Write(writer);
        }
    }
}
