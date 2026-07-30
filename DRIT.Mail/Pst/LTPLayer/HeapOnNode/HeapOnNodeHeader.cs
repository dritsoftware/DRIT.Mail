namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using DRIT.Mail.Pst.Shared.Bytes;
    using System;
    using System.IO;

    /// <summary>
    ///     
    /// </summary>
    /// <remarks>
    ///     Page 52
    ///     2.3.1 HN (Heap-on-Node)
    ///     The Heap-on-Node defines a standard heap over a node's data stream. Taking advantage of the flexible structure of the node,
    ///     the organization of the heap data can take on several forms, depending on how much data is stored in the heap.
    /// </remarks>
    internal class HeapOnNodeHeader
    {
        public const int HeapOnNodeBlockSignature = 0xEC;

        public const int Size = 2 + 1 + 1 + 4 + 4;

        /// <summary>
        ///     The byte offset to the HN page Map record (section 2.3.1.5), with respect to the beginning of the HNHDR structure.
        /// </summary>
        public ushort ibHnpm;

        /// <summary>
        ///     Block signature; MUST be set to 0xEC to indicate an HN.
        /// </summary>
        public byte bSig;

        /// <summary>
        ///     Client signature. This value describes the higher-level structure that is implemented on top of the HN. 
        ///     This value is intended as a hint for a higher-level structure and has no meaning for structures defined at the HN level. 
        ///     The following values are pre-defined for bClientSig. All other values not described in the following table are reserved and MUST NOT be assigned or used.
        /// </summary>
        /// <remarks>
        ///     0x6C    bTypeReserved1      Reserved
        ///     0x7C    bTypeTC             Table Context (TC/HN)
        ///     0x8C    bTypeReserved2      Reserved
        ///     0x9C    bTypeReserved3      Reserved
        ///     ...     
        ///     0xB5    bTypeBTH            BTree-on-Heap (BTH)
        ///     0xBC    bTypePC             Property Context (PC/BTH)
        /// </remarks>
        public HeapClientSignature bClientSig;

        /// <summary>
        ///     HID that points to the User Root record. The User Root record contains data that is specific to the higher level.
        /// </summary>
        public HeapID hidUserRoot;

        
        /// <summary>
        ///     Per-block Fill Level Map. This array consists of eight 4-bit values that indicate the fill level for each of the first 8 data blocks (including this header block).
        ///     If the HN has fewer than 8 data blocks, then the values corresponding to the non-existent data blocks MUST be set to zero. 
        ///     The following table explains the values indicated by each 4-bit value.
        /// </summary>
        public uint rgbFillLevel;

        public HeapFillLevel GetHeapFillLevel(int blockIndex)
        {
            return (HeapFillLevel)BitManipulation.GetBits(rgbFillLevel, blockIndex * 4, 4);
        }

        public void SetHeapFillLevel(HeapFillLevel value, int blockIndex)
        {
            rgbFillLevel =BitManipulation.SetBits(rgbFillLevel, Convert.ToUInt32(value), blockIndex * 4, 4);
        }

        public void Read(BinaryReader reader)
        {
            ibHnpm = reader.ReadUInt16();
            bSig = reader.ReadByte();
            bClientSig = (HeapClientSignature)reader.ReadByte();
            hidUserRoot = reader.ReadUInt32();
            rgbFillLevel = reader.ReadUInt32();
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(ibHnpm);
            writer.Write(bSig);
            writer.Write(Convert.ToByte(bClientSig));
            if (bClientSig == 0)
            {
                throw new Exception();
            }
            writer.Write(hidUserRoot);
            writer.Write(rgbFillLevel);
        }
    }
}
