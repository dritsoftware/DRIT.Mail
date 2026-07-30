namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    internal class HeapOnNodeConfiguration
    {
        /// <summary>
        ///     Default maximum Heap On Node allocation size as defined in the PST specificfation.
        /// </summary>
        public const int DefaultMaximumAllocationSize = 3580;

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     Regardless of the maximum Heap On Node allocation size as defined in the PST specificfation,
        ///     in Outlook generated PSTs even values less than 3000 bytes in size are put on subnodes.
        /// </remarks>
        public HeapOnNodeConfiguration()
        {
            MaximumAllocationSize = 3000;
        }

        /// <summary>
        ///     Gets or sets the maximum Heap On Node allocation size.
        /// </summary>
        public int MaximumAllocationSize { get; set; }
    }
}
