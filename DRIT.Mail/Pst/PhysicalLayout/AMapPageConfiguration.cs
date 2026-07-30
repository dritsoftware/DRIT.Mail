namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class AMapPageConfiguration
    {
        public AMapPageConfiguration():this(496)
        {
            
        }

        public AMapPageConfiguration(int pageDataSize)
        {
            AMapAllocationSize = 64;
            PageDataSize = pageDataSize;
        }

        public int AMapAllocationSize { get; set; }

        public int ByteCoverage
        {
            get
            {
                return AMapAllocationSize * PageDataSize * 8;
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
