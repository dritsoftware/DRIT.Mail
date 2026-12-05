namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    ///     2.2.2.8.3.3.1.1 SLENTRY (Leaf Block Entry)
    ///     SLENTRY are records that refer to internal subnodes of a node.
    /// </summary>
    internal class UnicodeSLEntry : AbstractNodeEntry, ISLEntry 
    {
        public const int UnicodeSLEntrySize = 24;

        

        

        public int Size
        {
            get
            {
                return UnicodeSLEntrySize;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <remarks>
        ///     nid is stored on 8 bytes
        /// </remarks>
        public void Read(BinaryReader reader)
        {
            this._nid = reader.ReadUInt32();
            reader.ReadUInt32();
            this.data = BlockIdNormalizer.ClearReservedBit(Convert.ToInt64(reader.ReadUInt64()));
            this.sub = BlockIdNormalizer.ClearReservedBit(Convert.ToInt64(reader.ReadUInt64()));
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(Convert.ToUInt32(this._nid));
            writer.Write(Convert.ToUInt32(0));
            writer.Write(Convert.ToUInt64(this.data));
            writer.Write(Convert.ToUInt64(this.sub));
        }

        public int GetEntrySize()
        {
            return this.Size;
        }
    }
}
