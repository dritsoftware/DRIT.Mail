namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using System.IO;

    /// <summary>
    ///     This is the header record used in subsequent data blocks of the HN that do not require a new Fill 
    ///     Level Map (see next section). This is only used when multiple data blocks are present.
    /// </summary>
    /// <remarks>
    ///     Reference 2.3.1.3 HNPAGEHDR
    /// </remarks>
    internal class HeapOnNodePageHeader
    {
        public const int Size = 2;

        /// <summary>
        ///     ibHnpm (2 bytes): 
        ///     The bytes offset to the HNPAGEMAP record (section 2.3.1.5), with respect 
        ///     to the beginning of the HNPAGEHDR structure.
        /// </summary>
        public ushort ibHnpm;

        public void Read(BinaryReader reader)
        {
            ibHnpm = reader.ReadUInt16();
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(ibHnpm);
        }
    }
}
