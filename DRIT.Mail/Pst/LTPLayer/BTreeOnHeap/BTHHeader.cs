namespace DRIT.Mail.Pst.LTPLayer.BTreeOnHeap
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using System.IO;

    /// <summary>
    ///     The BTHHEADER contains the BTH metadata, which instructs the reader how to access the other objects of the BTH structure.
    /// </summary>
    /// <remarks>
    ///     2.3.2.1 BTHHEADER - Page 57
    /// </remarks>
    internal struct BTHHeader
    {
        /// <summary>
        ///     MUST be bTypeBTH.
        /// </summary>
        public byte bType;

        /// <summary>
        ///     Size of the BTree Key value, in bytes. This value MUST be set to 2, 4, 8, or 16.
        /// </summary>
        public byte cbKey;

        /// <summary>
        ///     Size of the data value, in bytes. This MUST be greater than zero and less than or equal to 32.
        /// </summary>
        public byte cbEnt;

        /// <summary>
        ///     Index depth. This number indicates how many levels of intermediate indices exist in the BTH. 
        ///     Note that this number is zero-based, meaning that a value of zero actually means that the BTH has one level of indices. 
        ///     If this value is greater than zero, then its value indicates how many intermediate index levels are present.
        /// </summary>
        public byte bIdxLevels;

        /// <summary>
        ///     This is the HID that points to the BTH entries for this BTHHEADER. 
        ///     The data consists of an array of BTH records. 
        ///     This value is set to zero if the BTH is empty.
        /// </summary>
        public HeapID hidRoot;

        public int EntrySize
        {
            get
            {
                return cbKey + cbEnt;
            }
        }

        public static int Size
        {
            get
            {
                return 8;
            }
        }

        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                Read(stream);
            }
        }

        public void Read(Stream stream)
        {
            Read(new BinaryReader(stream));
        }

        public void Read(BinaryReader reader)
        {
            bType = reader.ReadByte();
            cbKey = reader.ReadByte();
            cbEnt = reader.ReadByte();
            bIdxLevels = reader.ReadByte();
            hidRoot = reader.ReadUInt32();
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(bType);
            writer.Write(cbKey);
            writer.Write(cbEnt);
            writer.Write(bIdxLevels);
            writer.Write(hidRoot);
        }

        public byte[] ToBytes()
        {
            using (var stream = new MemoryStream())
            {
                Write(new BinaryWriter(stream));
                return stream.ToArray();
            }
        }
    }
}
