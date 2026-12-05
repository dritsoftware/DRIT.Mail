namespace DRIT.Mail.Pst.NDBLayer.DataStructures
{
    /// <summary>
    ///     Normalises block IDs (BIDs) that are read from a PST file.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Bit 0 of a BID is not part of the block's identity. The block B-tree (BBT) never stores a key with
    ///         that bit set, but block references stored inside SLENTRY, SIENTRY, XBLOCK and XXBLOCK structures
    ///         can have it set in files that Outlook has modified (observed on real Outlook-written files).
    ///         A lookup with the raw value then misses the block, so subnodes, attachments, recipients and
    ///         large property values silently disappear.
    ///     </para>
    ///     <para>
    ///         References are therefore normalised when they are read, so every dictionary keyed by block ID
    ///         (block entries, SL/SI/X/XX caches, reference maps) sees the same value as the BBT key.
    ///     </para>
    /// </remarks>
    internal static class BlockIdNormalizer
    {
        /// <summary>
        ///     Clears the reserved low bit of a block ID read from a file.
        /// </summary>
        /// <param name="blockId">The block ID as stored in the file.</param>
        /// <returns>The block ID as used for BBT lookups.</returns>
        internal static long ClearReservedBit(long blockId)
        {
            return blockId & ~1L;
        }

        /// <summary>
        ///     Converts a 64 bit block ID read from a file to the normalised signed value used for lookups.
        /// </summary>
        /// <param name="blockId">The block ID as stored in the file.</param>
        /// <param name="normalized">The normalised block ID; zero when the method returns <c>false</c>.</param>
        /// <returns>
        ///     <c>false</c> if the value does not fit a signed 64 bit integer, which no valid block ID does (the
        ///     reader has to record the corruption instead of failing with an <see cref="System.OverflowException"/>).
        /// </returns>
        internal static bool TryNormalize(ulong blockId, out long normalized)
        {
            if (blockId > long.MaxValue)
            {
                normalized = 0;
                return false;
            }

            normalized = ClearReservedBit((long)blockId);
            return true;
        }
    }
}
