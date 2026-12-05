namespace DRIT.Mail.Pst.Algorithms
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using System;

    /// <summary>
    ///     The following is the algorithm to calculate the signature of a block. The signature is calculated by 
    ///     first obtaining the DWORD XOR result between the absolute file offset of the block and its BID.The
    ///     WORD signature is then obtained by obtaining the XOR result between the higher and lower 16 bits
    ///     of the DWORD obtained previously.
    /// </summary>
    internal static class BlockSignature
    {
        

        internal static ushort ComputeSignature(IBlockReference reference)
        {
            // Only the low 32 bits of the position and the id take part (a Unicode file can be bigger than 4 GB).
            return ComputeSignature(reference.BlockIdValue, reference.Position);
        }

        internal static ushort ComputeSignature(AnsiBlockReference reference) 
        {
              return ComputeSignature(Convert.ToUInt32(reference.bid), Convert.ToUInt32(reference.ib));   
        }

        /// <summary>
        /// <para>Calculate the signature of an item</para>
        /// <para>[MS-PST] 5.5</para>
        /// </summary>
        /// <param name="reference">A block_reference to the item</param>
        /// <returns>The computed signature</returns>
        internal static ushort ComputeSignature(UnicodeBlockReference reference)
        {
            return ComputeSignature(Convert.ToUInt64(reference.bid.Value), Convert.ToUInt64(reference.ib));
        }

        /// <summary>
        /// Processes the compute signature data.
        /// </summary>
        /// <param name="id">The id identifier.</param>
        /// <param name="address">Specifies the address value.</param>
        public static ushort ComputeSignature(uint id, uint address)
        {
            uint value = address ^ id;

            return (ushort)((ushort)(value >> 16) ^ (ushort)value);
        }

        /// <summary>
        /// Processes the compute signature data.
        /// </summary>
        /// <param name="id">The id identifier.</param>
        /// <param name="address">Specifies the address value.</param>
        public static ushort ComputeSignature(ulong id, ulong address)
        {
            ulong value = address ^ id;

            return (ushort)((ushort)(value >> 16) ^ (ushort)value);
        }

        /// <summary>
        /// Processes the compute signature data.
        /// </summary>
        /// <param name="id">The id identifier.</param>
        /// <param name="address">Specifies the address value.</param>
        public static ushort ComputeSignature(long id, long address)
        {
            long value = address ^ id;

            return (ushort)((ushort)(value >> 16) ^ (ushort)value);
        }
    }
}
