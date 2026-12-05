namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    ///     2.2.2.8.1 BLOCKTRAILER
    /// </summary>
    internal class AnsiBlockTrailer : IBlockTrailer
    {
        public const int AnsiBlockTrailerSize = 2 + 2 + 4 + 4;

        public AnsiBlockTrailer()
        {
            this.bid = new AnsiBlockID();
        }
        /// <summary>
        ///     The amount of data, in bytes, contained within the data section of the block. 
        ///     This value does not include the block trailer or any unused bytes that can exist after the end of the data and before the start of the block trailer.
        /// </summary>
        public ushort cb;

        /// <summary>
        ///     Block signature. See section 5.5 for the algorithm to calculate the block signature.
        /// </summary>
        public ushort wSig;

        /// <summary>
        ///     32-bit CRC of the cb bytes of raw data, see section 5.3 for the algorithm to calculate the CRC.
        /// </summary>
        public uint dwCRC;

        /// <summary>
        ///     The BID (section 2.2.2.2) of the data block.
        /// </summary>
        public AnsiBlockID bid;

        public int Size
        {
            get
            {
                return AnsiBlockTrailerSize;
            }
        }

        public void Read(BinaryReader reader)
        {
            this.cb = reader.ReadUInt16();
            this.wSig = reader.ReadUInt16();
            // In 32-bit files the block id comes before the CRC (in 64-bit files after it).
            this.bid.Value = reader.ReadUInt32();
            this.dwCRC = reader.ReadUInt32();
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(this.cb);
            writer.Write(this.wSig);
            writer.Write(this.bid.Value);
            writer.Write(this.dwCRC);
        }

        public int BlockDataSize
        {
            get
            {
                return this.cb;
            }

            set
            {
                this.cb = Convert.ToUInt16(value);
            }
        }

        public int BlockSignature
        {
            get
            {
                return this.wSig;
            }

            set
            {
                this.wSig = Convert.ToUInt16(value);
            }
        }

        public long Crc
        {
            get
            {
                return Convert.ToInt64(this.dwCRC);
            }

            set
            {
                this.dwCRC = Convert.ToUInt32(value);
            }
        }

        public IBlockId BlockId
        {
            get
            {
                return this.bid;
            }
        }
    }
}
