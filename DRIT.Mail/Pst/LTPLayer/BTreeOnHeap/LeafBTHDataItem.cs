namespace DRIT.Mail.Pst.LTPLayer.BTreeOnHeap
{
    using System.IO;

    /// <summary>
    ///     Represents the kev value pair on a BTH leaf.
    /// </summary>
    internal class LeafBTHDataItem
    {
        public LeafBTHDataItem()
        {
            
        }
        public LeafBTHDataItem(byte[] key, byte[] data)
        {
            Key = key;
            Data = data;
        }

        /// <summary>
        ///     The key of the record.
        /// </summary>
        public byte[] Key;

        /// <summary>
        ///     Contains the actual data associated with the key.
        /// </summary>
        public byte[] Data;

        public int Size
        {
            get
            {
                return Key.Length + Data.Length;
            }
        }

        public void Read(BinaryReader reader, byte cbKey,byte cbEnt)
        {
            Key = reader.ReadBytes(cbKey);
            Data = reader.ReadBytes(cbEnt);
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(Key);
            writer.Write(Data);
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
