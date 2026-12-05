using System;
using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.Shared;

    internal abstract class AbstractPMapPage
    {
        public const int AllocationSize = 512;

        public const long ByteCoverage = 496L * 8 * AllocationSize;

        public static readonly int PageDataSize = 496;

        public static readonly int NumberOfPageAllocationOnPage = PageDataSize * 8;

        public BitArray rgbPMapBits;

        protected AbstractPMapPage()
        {
            rgbPMapBits = new BitArray(new byte[PageDataSize]);
            LastAllocatedPageIndex = 0;
        }

        public int LastAllocatedPageIndex { get; set; }

        public int PMapPageIndex { get; set; }

        public void Allocate(PageAllocation allocation)
        {
            //TODO Optimize allocation, store last allocated index
            //TODO Optmize store free indexes before last allocated index.

            int startPageIndex = 0;
            int endPageIndex = 0;
            int freePageCount = 0;
            int unallocatedPageCount = allocation.GetUnallocatedPageCount();
            for (int pageIndex = 0; pageIndex < NumberOfPageAllocationOnPage; pageIndex++)
            {
                if (!GetPageAllocation(pageIndex))
                {

                    if (freePageCount == 0)
                    {
                        startPageIndex = pageIndex;
                        if (unallocatedPageCount == 1)
                        {
                            endPageIndex = startPageIndex;
                        }
                    }
                    else
                    {
                        endPageIndex = pageIndex;
                    }
                    freePageCount++;
                }
                else
                {
                    startPageIndex = 0;
                    endPageIndex = 0;
                    freePageCount = 0;
                }

                if (freePageCount == unallocatedPageCount)
                {
                    AllocatePageIndexes(startPageIndex, endPageIndex);
                    allocation.Allocated = true;
                    allocation.PMapPagePageIndexMap.Add(
                        PMapPageIndex,
                        new Range<int>(startPageIndex, endPageIndex));
                    LastAllocatedPageIndex = endPageIndex;
                    return;
                }
            }

            //Partial allocation
            if (freePageCount > 1)
            {
                AllocatePageIndexes(startPageIndex, endPageIndex);
                allocation.PMapPagePageIndexMap.Add(PMapPageIndex, new Range<int>(startPageIndex, endPageIndex));
                LastAllocatedPageIndex = endPageIndex;
            }
        }

        public void AllocateByteOffset(long start, long end)
        {
            if (start % AllocationSize != 0)
            {
                throw new ArgumentException(string.Format("start should be divideable by {0}", AllocationSize));
            }

            if (end % AllocationSize != 0)
            {
                throw new ArgumentException(string.Format("end should be divideable by {0}", AllocationSize));
            }

            int startPageIndex = Convert.ToInt32(start / AllocationSize);
            int endPageIndex = Convert.ToInt32(end / AllocationSize);

            AllocatePageIndexes(startPageIndex, endPageIndex);
        }

        public void AllocatePageIndexes(int startPageIndex, int endPageIndex)
        {
            for (int pageIndex = startPageIndex; pageIndex <= endPageIndex; pageIndex++)
            {
                SetPageAllocation(pageIndex, true);
            }

            LastAllocatedPageIndex = endPageIndex;
        }

        public bool GetPageAllocation(int pageIndex)
        {
            return rgbPMapBits[pageIndex];
        }

        public void AllocateAll()
        {
            for (int i = 0; i < NumberOfPageAllocationOnPage; i++)
            {
                SetPageAllocation(i,true);
            }
        }

        public void SetPageAllocation(int pageIndex, bool isAllocated)
        {
            rgbPMapBits[pageIndex] = isAllocated;
        }

        public int[] GetAllocatedPageIndexes()
        {
            var result = new List<int>();
            for (int pageIndex = 0; pageIndex < PageDataSize * 8; pageIndex++)
            {
                if (GetPageAllocation(pageIndex))
                {
                    result.Add(pageIndex);
                }
            }
            return result.ToArray();
        }

        public int[] GetFreePageIndexes()
        {
            var result = new List<int>();
            for (int pageIndex = 0; pageIndex < PageDataSize * 8; pageIndex++)
            {
                if (!GetPageAllocation(pageIndex))
                {
                    result.Add(pageIndex);
                }
            }
            return result.ToArray();
        }

        public long GetFreeSpaceBytes()
        {
            return GetFreePageIndexes().Length * AllocationSize;
        }

        public bool IsRelativeByteOffsetFullyAllocated(long start, long end)
        {
            if (start % AllocationSize != 0 || end % AllocationSize != 0)
            {
                throw new ArgumentException(string.Format("start and end should be divideable by {0}", AllocationSize));
            }

            int startPageIndex = Convert.ToInt32(start / AllocationSize);
            int endPageIndex = Convert.ToInt32(end / AllocationSize);

            for (int pageIndex = startPageIndex; pageIndex < endPageIndex; pageIndex++)
            {
                if (!GetPageAllocation(pageIndex))
                {
                    return false;
                }
            }

            return true;
        }

        public abstract IPageTrailer PageTrailer { get; } 

        public abstract void Read(BinaryReader reader);

        public abstract void Write(BinaryWriter writer);
    }
}
