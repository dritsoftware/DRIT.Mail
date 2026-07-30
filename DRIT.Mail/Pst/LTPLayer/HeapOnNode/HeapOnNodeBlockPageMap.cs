namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using System.IO;

    /// <summary>
    ///     The HNPAGEMAP record is located at the end of each HN block immediately before the block trailer. 
    ///     It contains the information about the allocations in the page. The HNPAGEMAP is located using the 
    ///     ibHnpm field in the HNHDR, HNPAGEHDR and HNBITMAPHDR records.
    /// </summary>
    /// <remarks>
    ///     2.3.1.5 HNPAGEMAP
    /// </remarks>
    internal struct HeapOnNodeBlockPageMap
    {
        /// <summary>
        ///     cAlloc (2 bytes): 
        ///     Allocation count. This represents the number of items (allocations) in the HN.
        /// </summary>
        public ushort cAlloc;

        /// <summary>
        ///     cFree (2 bytes): 
        ///     Free count. This represents the number of freed items in the HN.
        /// </summary>
        public ushort cFree;

        /// <summary>
        ///     rgibAlloc (variable): Allocation table. This contains cAlloc + 1 entries. Each entry is a WORD 
        ///     value that is the byte offset to the beginning of the allocation. An extra entry exists at the 
        ///     cAlloc + 1st position to mark the offset of the next available slot. Therefore, the nth allocation 
        ///     starts at offset rgibAlloc[n] (from the beginning of the HN header), and its size is calculated 
        ///     as rgibAlloc[n + 1] – rgibAlloc[n] bytes.
        /// </summary>
        public ushort[] rgibAlloc;

        public int Size
        {
            get
            {
                if (rgibAlloc != null)
                {
                    return 2 + 2 + rgibAlloc.Length * 2;
                }
                return 2 + 2;
            }
        }
        public void Read(BinaryReader reader)
        {
            cAlloc = reader.ReadUInt16();
            cFree = reader.ReadUInt16();
            rgibAlloc = new ushort[cAlloc + 1];
            for (int i = 0; i <= cAlloc; i++)
            {
                rgibAlloc[i] = reader.ReadUInt16();
            }

        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(cAlloc);
            writer.Write(cFree);
            for (int i = 0; i <= cAlloc; i++)
            {
                writer.Write(rgibAlloc[i]);
            }

        }
    }
}
