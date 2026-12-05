namespace DRIT.Mail.Pst.NDBLayer.Blocks
{
    /// <summary>
    ///     The SI block of a Unicode 4K file: the trailer has 24 bytes, the block is aligned to 512 bytes and can have up
    ///     to 64 KB.
    /// </summary>
    internal class Unicode4kSIBlock : UnicodeSIBlock
    {
        public Unicode4kSIBlock()
            : base(new Unicode4kBlockTrailer(), NdbConfiguration.Unicode4kBlockSizeIncrement, NdbConfiguration.Unicode4kMaximumBlockSize)
        {
        }
    }
}
