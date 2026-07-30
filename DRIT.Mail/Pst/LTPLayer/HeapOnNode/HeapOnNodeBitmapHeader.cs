namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using System;
    using System.IO;

    /// <summary>
    ///     Beginning with the eighth data block, a new Fill Level Map is required. An HNBITMAPHDR fulfills this 
    ///     requirement. The Fill Level Map in the HNBITMAPHDR can map 128 blocks. This means that an
    ///     HNBITMAPHDR appears at data block 8 (the first data block is data block 0) and thereafter every 
    ///     128 blocks. (that is, data block 8, data block 136, data block 264, and so on).
    /// </summary>
    /// <remarks>
    ///     Reference 2.3.1.4 HNBITMAPHDR
    /// </remarks>
    internal class HeapOnNodeBitmapHeader
    {
        public const int Size = 66;

        

        /// <summary>
        ///     ibHnpm (2 bytes): 
        ///     The bytes offset to the HNPAGEMAP record (section 2.3.1.5), with respect 
        ///     to the beginning of the HNPAGEHDR structure.
        /// </summary>
        public ushort ibHnpm;

        /// <summary>
        ///     rgbFillLevel (64 bytes): 
        ///     Per-block Fill Level Map. This array consists of one hundred and 
        ///     twenty-eight (128) 4-bit values that indicate the fill level for the next 128 data blocks 
        ///     (including this data block). If the HN has fewer than 128 data blocks after this data block, 
        ///     then the values corresponding to the non-existent data blocks MUST be set to zero. See 
        ///     rgbFillLevel in section 2.3.1.2 for possible values.
        /// </summary>
        public uint[] rgbFillLevel = new uint[16];

        public HeapFillLevel GetHeapFillLevel(int relativeBlockIndex)
        {
            int index = relativeBlockIndex / 8;
            return (HeapFillLevel)BitManipulation.GetBits(rgbFillLevel[index], relativeBlockIndex * 4, 4);
        }

        public void SetHeapFillLevel(HeapFillLevel value, int relativeBlockIndex)
        {
            int index = relativeBlockIndex / 8;
            rgbFillLevel[index] = BitManipulation.SetBits(rgbFillLevel[index], Convert.ToUInt32(value), relativeBlockIndex * 4, 4);
        }

        public void Read(BinaryReader reader)
        {
            ibHnpm = reader.ReadUInt16();
            for (int i = 0; i < 16; i++)
            {
                rgbFillLevel[i] = reader.ReadUInt32();
            }
            
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(ibHnpm);
            for (int i = 0; i < 16; i++)
            {
                writer.Write(rgbFillLevel[i]);
            }
        }
    }
}
