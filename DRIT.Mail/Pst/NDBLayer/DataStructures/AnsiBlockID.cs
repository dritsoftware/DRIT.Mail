namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Encodings;
    using System;

    internal class AnsiBlockID : IBlockId
    {
        public AnsiBlockID()
        {
            
        }

        public AnsiBlockID(uint value)
        {
            this.Value = value;
        }

        public UInt32 Value { get; set; }

        public long BlockIdValue
        {
            get
            {
                return this.Value;
            }

            set
            {
                this.Value = Convert.ToUInt32(value);
            }
        }

        public static AnsiBlockID CreateWithBidIndex(long bidIndex)
        {
            return new AnsiBlockID { BidIndex = bidIndex };
        }

        

        public bool IsInternal
        {
            get
            {
                return Convert.ToBoolean(GetIsInternal(this.Value));
            }

            set
            {
                this.Value = Convert.ToUInt32(SetIsInternal(this.Value, Convert.ToUInt32(value)));
            }
        }

        public long BidIndex
        {
            get
            {
                return GetBidIndex(this.Value);
            }

            set
            {
                this.Value = Convert.ToUInt32(SetBidIndex(this.Value, value));
            }
        }

        public static long GetIsInternal(long blockId)
        {
            return BitManipulation.GetBits(blockId, 1, 1);
        }

        public static long SetIsInternal(long blockId, uint isInternal)
        {
            return BitManipulation.SetBits(blockId, isInternal, 1, 1);
        }

        public static long GetBidIndex(long blockId)
        {
            return BitManipulation.GetBits(blockId, 2, 62);
        }

        public static long SetBidIndex(long blockId, long bidIndex)
        {
            return BitManipulation.SetBits(blockId, bidIndex, 2, 62);
        }

        public override string ToString()
        {
            return this.Value.ToHexString0x();
        }
    }
}
