namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class AMapPageConfiguration
    {
        public AMapPageConfiguration():this(496)
        {
            
        }

        public AMapPageConfiguration(int pageDataSize)
            : this(pageDataSize, 64)
        {
        }

        /// <param name="pageDataSize">The number of bytes of allocation bits on a page.</param>
        /// <param name="allocationSize">The number of bytes one bit stands for (64, or 512 in Unicode 4K files).</param>
        public AMapPageConfiguration(int pageDataSize, int allocationSize)
        {
            AMapAllocationSize = allocationSize;
            PageDataSize = pageDataSize;
        }

        public int AMapAllocationSize { get; set; }

        /// <summary>
        ///     The number of bytes of the file one allocation map page describes. A long: the product with the index of a page
        ///     is a file position, which is beyond 2 GB for a big file.
        /// </summary>
        public long ByteCoverage
        {
            get
            {
                return (long)AMapAllocationSize * PageDataSize * 8;
            }
        }

        public int NumberOfBlockAllocationOnPage
        {
            get
            {
                return PageDataSize * 8;
            }
        }

        public int PageDataSize { get; set; }
    }
}
