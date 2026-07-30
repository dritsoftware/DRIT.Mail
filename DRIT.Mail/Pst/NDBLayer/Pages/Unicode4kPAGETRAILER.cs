namespace DRIT.Mail.Pst.NDBLayer.Pages
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    internal class Unicode4kPageTrailer : PageTrailer, IPageTrailer
    {
        public Unicode4kPageTrailer()
        {
            this.bid = new UnicodeBlockID();
        }

        public const int Unicode4kPageTrailerSize = 24;

        /// <summary>
        /// CRC of this page, as calculated by the compute_crc function
        /// </summary>
        public UInt32 crc;

        /// <summary>
        /// The id of this page
        /// </summary>
        public UnicodeBlockID bid;

        public ulong Unknown;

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
                this.crc = Convert.ToUInt32(value);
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
            this.crc = reader.ReadUInt32();
            this.bid.Value = reader.ReadUInt64();
            this.Unknown = reader.ReadUInt64();
        }

        public override void Write(BinaryWriter writer)
        {
            writer.Write(Convert.ToByte(this.ptype));
            writer.Write(Convert.ToByte(this.ptypeRepeat));

            writer.Write(this.wSig);
            writer.Write(this.crc);
            writer.Write(this.bid.Value);
            writer.Write(this.Unknown);
        }

        public override int Size()
        {
            return Unicode4kPageTrailerSize;
        }
    }
}
