namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    using DRIT.Mail.Pst.Shared.Encodings;
    using System;

    /// <summary>
    ///     The BREF is a record that maps a BID to its absolute file offset location. 
    /// </summary>
    /// <remarks>
    ///     2.2.2.4 BREF
    /// </remarks>
    internal class AnsiBlockReference : IBlockReference
    {
        /// <summary>
        ///     A BID structure, as specified in section
        /// </summary>
        public long bid;

        /// <summary>
        ///     An IB structure, as specified in section 2.2.2.3.
        /// </summary>
        public long ib;

        public override string ToString()
        {
           return string.Format("Page BID: {0}, IB: {1}", this.bid.ToHexString0x(), this.ib.ToString());  
        }

        public long BlockIdValue
        {
            get
            {
                return this.bid;
            }

            set
            {
                this.bid = value;
            }
        }

        public bool IsInternal
        {
            get { return new AnsiBlockID(Convert.ToUInt32(this.bid)).IsInternal; }
        }

        public long Position
        {
            get
            {
                return this.ib;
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
