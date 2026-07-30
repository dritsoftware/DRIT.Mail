using DRIT.Mail.Pst.NDBLayer.Pages;
using DRIT.Mail.Pst.Shared;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class InformationPageAllocation
    {
        public InformationPageAllocation(long start, int pageSize, PageType pageType)
        {
            AbsolutePositionRange = new Range<long>(start,start + pageSize);
            PageType = pageType;
        }

        public Range<long> AbsolutePositionRange { get; private set; }

        public PageType PageType { get; set; }
    }
}
