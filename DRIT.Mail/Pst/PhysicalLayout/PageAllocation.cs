using System;
using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using DRIT.Mail.Pst.Shared;

    internal class PageAllocation
    {
        private PageAllocation()
        {
            PMapPagePageIndexMap = new Dictionary<int, Range<int>>();
            AbsoluteOffset = new Range<long>();
        }

        public PageAllocation(uint size)
            : this()
        {
            Size = size;
        }

        public PageAllocation(bool allocated)
            : this()
        {
            Allocated = allocated;
        }

        public PageAllocation(bool allocated, int pageIndex, int startPageIndex, int endPageIndex)
            : this(allocated)
        {
            PMapPagePageIndexMap.Add(pageIndex, new Range<int>(startPageIndex, endPageIndex));
        }

        public bool Allocated { get; set; }

        public int GetUnallocatedPageCount()
        {
            int result = TotalPageCount;

            foreach (var pageIndex in PMapPagePageIndexMap.Keys)
            {
                var range = PMapPagePageIndexMap[pageIndex];
                result = result - (range.Maximum - range.Minimum);
            }

            return result;
        }


        public int TotalPageCount
        {
            get
            {
                return Convert.ToInt32(Size) / AbstractPMapPage.AllocationSize;
            }
        }


        public uint Size { get; set; }

        public Dictionary<int, Range<int>> PMapPagePageIndexMap { get; set; }

        public Range<long> AbsoluteOffset { get; set; }

    }
}
