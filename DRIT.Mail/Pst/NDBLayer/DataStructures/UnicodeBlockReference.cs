namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    using System;
    using DRIT.Mail.Pst.Shared.Encodings;

    /// <summary>
    ///     The BREF is a record that maps a BID to its absolute file offset location. 
    /// </summary>
    /// <remarks>
    ///     2.2.2.4 BREF
    /// </remarks>
    internal class UnicodeBlockReference : IBlockReference
    {
        public UnicodeBlockReference()
        {
            this.bid = new UnicodeBlockID();
        }

        public UnicodeBlockReference(long blockIdValue, long position):this()
        {
            this.BlockIdValue = blockIdValue;
            this.Position = position;
        }

        /// <summary>
        ///     A BID structure, as specified in section
        /// </summary>
        public UnicodeBlockID bid;

        /// <summary>
        ///     An IB structure, as specified in section 2.2.2.3.
        /// </summary>
        public long ib;

        public override string ToString()
        {
             return string.Format("Page BID: {0}, IB: {1}", this.bid.Value.ToHexString0x(), this.ib);   
        }

        public long BlockIdValue
        {
            get
            {
                return Convert.ToInt64(this.bid.Value);
            }

            set
            {
                this.bid.Value = Convert.ToUInt64(value);
            }
        }

        public bool IsInternal
        {
            get { return new UnicodeBlockID(Convert.ToUInt64(this.BlockIdValue)).IsInternal; }
        }

        public long Position
        {
            get
            {
                return Convert.ToInt64(this.ib);
            }

            set
            {
                this.ib = value;
            }
        }

        public void From(IBlockReference blockReference)
        {
            this.BlockIdValue = blockReference.BlockIdValue;
            this.Position = blockReference.Position;
        }
    }
}
