using DRIT.Mail.Pst.Shared;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class AllocationIndexes
    {
        public AllocationIndexes(int startPageIndex, int endPageIndex, int startBlockIndex, int endBlockIndex)
        {
            PageIndexRange = new IntRange(startPageIndex,endPageIndex);
            BlockIndexRange = new IntRange(startBlockIndex, endBlockIndex);
        }

        public IntRange PageIndexRange { get; private set; }

        public IntRange BlockIndexRange { get; private set; }

        public int StartPageIndex
        {
            get
            {
                return PageIndexRange.Minimum;
            }
        }

        public int EndPageIndex
        {
            get
            {
                return PageIndexRange.Maximum;
            }
        }

        public int StartBlockIndex
        {
            get
            {
                return BlockIndexRange.Minimum;
            }
        }

        public int EndBlockIndex
        {
            get
            {
                return BlockIndexRange.Maximum;
            }
        }
    }
}
