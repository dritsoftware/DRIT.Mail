namespace DRIT.Mail.Pst.NDBLayer.Pages
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal class AnsiPageTrailer : PageTrailer,IPageTrailer
    {
        public AnsiPageTrailer()
        {
            this.bid = new AnsiBlockID();
        }

        public const int AnsiPageTrailerSize = 12;

        /// <summary>
        /// The id of this page
        /// </summary>
        public AnsiBlockID bid;

        /// <summary>
        /// CRC of this page, as calculated by the compute_crc function
        /// </summary>
        public long crc;

        public long BlockIdValue
        {
            get
            {
                return this.bid.BlockIdValue;
            }

            set
            {
                this.bid.BlockIdValue = value;
            }
        }

        public long Crc
        {
            get
            {
                return this.crc;
            }

            set
            {
                this.crc = value;
            }
        }

        public int Signature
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

        public override void Read(BinaryReader reader)
        {
            this.ptype = (PageType)reader.ReadByte();
            this.ptypeRepeat = (PageType)reader.ReadByte();

            this.wSig = reader.ReadUInt16();
            // In 32-bit files the block id comes before the CRC (in 64-bit files after it).
            this.bid.Value = reader.ReadUInt32();
            this.crc = Convert.ToInt64(reader.ReadUInt32());
        }

        public override void Write(BinaryWriter writer)
        {
            writer.Write(Convert.ToByte(this.ptype));
            writer.Write(Convert.ToByte(this.ptypeRepeat));

            writer.Write(this.wSig);
            writer.Write(this.bid.Value);
            writer.Write(Convert.ToUInt32(this.crc));
        }

        public override int Size()
        {
            return AnsiPageTrailerSize;
        }

    }
}
