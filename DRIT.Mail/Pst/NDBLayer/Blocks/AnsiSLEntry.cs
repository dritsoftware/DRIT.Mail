namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    /// <summary>
    ///     2.2.2.8.3.3.1.1 SLENTRY (Leaf Block Entry)
    ///     SLENTRY are records that refer to internal subnodes of a node.
    /// </summary>
    internal class AnsiSLEntry : AbstractNodeEntry, ISLEntry
    {
        public const int AnsiSLEntrySize = 12;

        public int Size
        {
            get
            {
                return AnsiSLEntrySize;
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
            this.data = BlockIdNormalizer.ClearReservedBit(reader.ReadUInt32());
            this.sub = BlockIdNormalizer.ClearReservedBit(reader.ReadUInt32());
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(Convert.ToUInt32(this._nid));
            writer.Write(Convert.ToUInt32(this.data));
            writer.Write(Convert.ToUInt32(this.sub));
        }

        public int GetEntrySize()
        {
            return this.Size;
        }
    }
}
