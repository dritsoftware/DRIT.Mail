namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Encodings;
    using System;

    internal class UnicodeBlockID : IBlockId
    {
        public UnicodeBlockID()
        {
            
        }

        public UnicodeBlockID(ulong value)
        {
            this.Value = value;
        }

        public static UnicodeBlockID CreateWithBidIndex(long bidIndex)
        {
            return new UnicodeBlockID { BidIndex = bidIndex };
        }

        public long BlockIdValue
        {
            get
            {
                return Convert.ToInt64(this.Value);
            }

            set
            {
                this.Value = Convert.ToUInt64(value);
            }
        }

        public UInt64 Value { get; set; }

        public bool IsA
        {
            get
            {
                return Convert.ToBoolean(GetIsA(this.Value));
            }

            set
            {
                this.Value = SetIsA(this.Value, value);
            }
        }

        public bool IsInternal
        {
            get
            {
                return Convert.ToBoolean(GetIsInternal(this.Value));
            }

            set
            {
                this.Value = SetIsInternal(this.Value, value);
            }
        }

        public long BidIndex
        {
            get
            {
                return Convert.ToInt64(GetBidIndex(this.Value));
            }

            set
            {
                this.Value = SetBidIndex(this.Value, Convert.ToUInt64(value));
            }
        }

        internal static ulong GetIsA(ulong blockId)
        {
            return BitManipulation.GetBits(blockId, 0, 1);
        }

        public static ulong SetIsA(ulong blockId, bool value)
        {
            return BitManipulation.SetBit(blockId, 0, value);
        }

        public static ulong GetIsInternal(ulong blockId)
        {
            return BitManipulation.GetBits(blockId, 1, 1);
        }

        public static ulong SetIsInternal(ulong blockId, bool value)
        {
            return BitManipulation.SetBit(blockId, 1,value);
        }

        public static ulong GetBidIndex(ulong blockId)
        {
            return BitManipulation.GetBits(blockId, 2, 62);
        }

        public static ulong SetBidIndex(ulong blockId, ulong bidIndex)
        {
            return BitManipulation.SetBits(blockId, bidIndex, 2, 62);
        }

        public override string ToString()
        {
            return this.Value.ToHexString0x();
        }
    }
}
