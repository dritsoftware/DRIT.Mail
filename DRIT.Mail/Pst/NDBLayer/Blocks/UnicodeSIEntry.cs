namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.Algorithms;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    ///     2.2.2.8.3.3.2.1 SIENTRY (Intermediate Block Entry)
    ///     SIENTRY are intermediate records that point to SLBLOCKs.
    /// </summary>
    internal struct UnicodeSIEntry : ISIEntry
    {
        public const int UnicodeSIEntrySize = 16;

        /// <summary>
        ///     The key NID value to the next-level child block. This NID is only unique within the parent node. 
        ///     The NID is extended to 8 bytes in order for Unicode PST files to follow the general convention of 8-byte indices (see section 2.2.2.7.7.4 for details).
        /// </summary>
        public long nid;

        /// <summary>
        ///     The BID of the SLBLOCK.
        /// </summary>
        public long bid;

        public long Nid
        {
            get
            {
                return this.nid;
            }

            set
            {
                this.nid = value;
            }
        }

        public long DataBid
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

        public void Read(BinaryReader reader)
        {
            this.nid = Convert.ToInt64(reader.ReadUInt64());
            this.bid = BlockIdNormalizer.ClearReservedBit(Convert.ToInt64(reader.ReadUInt64()));
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(Convert.ToUInt64(this.nid));
            writer.Write(Convert.ToUInt64(this.bid));
        }
    }
}
