using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System;
    using System.IO;
    using System.Linq;
    using DRIT.Mail.Pst.Shared.Algorithms;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Shared;

    /// <summary>
    ///     An Allocation Map page is a fixed-size page that is used to track the allocation status of the data section that immediately follows the AMap page in the file. 
    ///     The entire AMap page can be viewed as an array of bits, where each bit corresponds to the allocation state of 64 bytes of data. An AMap page appears roughly every 250 kilobytes in the PST (see the diagram in section 1.3.2). 
    ///     For more details about the AMap, see section 2.2.2.7.2.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-PST 1.3.2.4 Allocation Map (AMap)
    /// </remarks>
    internal class AMap
    {
        protected IAllocator _allocator;

        protected List<AbstractAMapPage> _pages;

        protected Root _root;

        private IPstFactory _pstFactory;

        public AMap(IAllocator allocator, AllocatorConfiguration allocatorConfiguration, Root root, IPstFactory pstFactory)
        {
            _allocator = allocator;
            _pages = new List<AbstractAMapPage>();
            AllocatorConfiguration = allocatorConfiguration;
            _root = root;
            _pstFactory = pstFactory;
            AddPage();
        }

        public AbstractAMapPage FirstAMapPage
        {
            get
            {
                return _pages[0];
            }
        }


        public AllocatorConfiguration AllocatorConfiguration { get; private set; }

        public List<AbstractAMapPage> Pages
        {
            get
            {
                return _pages;
            }
        }

        /// <summary>
        ///     Adds an AMap page to the list of AMap pages.
        /// </summary>
        /// <remarks>
        ///     Allocates the page.
        ///     Sets the ibFileEof in the PST header.
        /// </remarks>
        internal void AddPage()
        {
            var page = _pstFactory.AllocatorFactory.CreateAMapPage();
            Pages.Add(page);
            page.AMapPageIndex = Pages.Count - 1;
    
            if (Pages.Count > 1)
            {
                //Start position of the new AMap page
                long position = AllocatorConfiguration.AMapPageConfiguration.ByteCoverage * (Pages.Count - 1) + AllocatorConfiguration.FirstAMapPageAbsolutePosition;

                _allocator.AllocatePage(position);

            }

            _root.ibFileEof = AllocatorConfiguration.AMapPageConfiguration.ByteCoverage * Pages.Count + AllocatorConfiguration.FirstAMapPageAbsolutePosition;

            _allocator.OnAllocationPagesAddedForBytesRange(GetPageIndexByteCoverage(page.AMapPageIndex));
        }

        internal Range<long> GetPageIndexByteCoverage(int pageIndex)
        {
            long start = AllocatorConfiguration.AMapPageConfiguration.ByteCoverage * pageIndex + AllocatorConfiguration.FirstAMapPageAbsolutePosition;
            long end = start + AllocatorConfiguration.AMapPageConfiguration.ByteCoverage;

            return new Range<long>(start,end);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="blockAllocation">The block allocation used by the operation.</param>
        /// <returns></returns>
        /// <remarks>
        ///     If absolute position is defined allocate the exact blocks.
        /// </remarks>
        public void Allocate(BlockAllocationDefinition blockAllocation)
        {
            if (blockAllocation == null)
            {
                throw new ArgumentNullException(nameof(blockAllocation));
            }
            if (blockAllocation.Size <= 0 || blockAllocation.Size > AllocatorConfiguration.MaximumAllocationSize)
            {
                throw new ArgumentOutOfRangeException("blockAllocation.Size", $"Allocation size must be > 0 and <= {AllocatorConfiguration.MaximumAllocationSize}.");
            }

            //Allocate on existing pages

            if (blockAllocation.AbsoluteOffset.Minimum == 0 && blockAllocation.AbsoluteOffset.Maximum == 0)
            {
                AllocateSize(blockAllocation);
            }
            else
            {
                AllocateSizeOnPosition(blockAllocation);
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="blockAllocation"></param>
        private void AllocateSize(BlockAllocationDefinition blockAllocation)
        {
            foreach (var page in _pages)
            {
                page.Allocate(blockAllocation);

                if (blockAllocation.Allocated)
                {
                    break;
                }
            }

            if (!blockAllocation.Allocated)
            {
                AddPage();
                Allocate(blockAllocation);
            }

            if (blockAllocation.Allocated)
            {
                int firstPageIndex = blockAllocation.AMapPageBlockIndexMap.Keys.Min();
                int lastPageIndex = blockAllocation.AMapPageBlockIndexMap.Keys.Max();

                int amapAllocationSizeBytes = AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize;
                long relativeOffsetMinimum = blockAllocation.AMapPageBlockIndexMap[firstPageIndex].Minimum * amapAllocationSizeBytes;
                long relativeOffsetMaximum = (blockAllocation.AMapPageBlockIndexMap[lastPageIndex].Maximum + 1) * amapAllocationSizeBytes;
                blockAllocation.AbsoluteOffset.Minimum = GetAbsoluteOffset(relativeOffsetMinimum , firstPageIndex);
                blockAllocation.AbsoluteOffset.Maximum = GetAbsoluteOffset(relativeOffsetMaximum, lastPageIndex);

            }
        }

        private void AllocateSizeOnPosition(BlockAllocationDefinition blockAllocation)
        {
            var allocationIndexes = GetAllocationIndexes(blockAllocation.AbsoluteOffset.Minimum, blockAllocation.AbsoluteOffset.Maximum);

            if (allocationIndexes.StartPageIndex != allocationIndexes.EndPageIndex)
            {
                throw new ArgumentException("Multi AMap Page allocation is not supported.");
            }
            // A position can be several pages beyond the end (a block of a file that is cloned to the same place).
            while (Pages.Count <= allocationIndexes.StartPageIndex)
            {
                AddPage();
            }
            Pages[allocationIndexes.StartPageIndex].AllocateBlockIndexes(allocationIndexes.StartBlockIndex, allocationIndexes.EndBlockIndex);
        }

        public void Free(long absoluteOffset, int size)
        {
            var allocationIndexes = GetAllocationIndexes(absoluteOffset, absoluteOffset + size-1);

            if (allocationIndexes.StartPageIndex != allocationIndexes.EndPageIndex)
            {
                throw new ArgumentException("Multi AMap Page free is not supported.");
            }
            Pages[allocationIndexes.StartPageIndex].UnallocateBlockIndexes(allocationIndexes.StartBlockIndex,allocationIndexes.EndBlockIndex);

        }

        internal long GetAbsoluteOffsetOfBlockIndex(int pageIndex, int blockIndex)
        {
            return
                GetAbsoluteOffset(blockIndex * AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize,
                    pageIndex);
        }

        internal long GetAbsoluteOffset(long relativeOffset, int pageIndex)
        {

            return relativeOffset + AllocatorConfiguration.FirstAMapPageAbsolutePosition + pageIndex * AllocatorConfiguration.AMapPageConfiguration.ByteCoverage;
        }

        public List<long[]> GetAllocatedOffsetPairs()
        {
            var result = new List<long[]>();

            int pageIndex = 0;
            foreach (var page in _pages)
            {
                int startBlockIndex = 0;
                int endBlockIndex = 0;
                foreach (var blockIndex in page.GetAllocatedBlockIndexes())
                {
                    if (blockIndex == 0)
                    {
                        continue;
                    }

                    if (blockIndex - 1 != endBlockIndex)
                    {
                        result.Add(new long[] { GetAbsoluteOffset(startBlockIndex * AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize, pageIndex), GetAbsoluteOffset(endBlockIndex * AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize, pageIndex) });
                        startBlockIndex = blockIndex;
                    }

                    endBlockIndex = blockIndex;
                }

                result.Add(new long[] { GetAbsoluteOffset(startBlockIndex * AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize, pageIndex), GetAbsoluteOffset(endBlockIndex * AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize, pageIndex) });

                pageIndex++;
            }

            return result;
        }

        internal long GetRelativeOffset(long absoluteOffset)
        {
            return absoluteOffset - AllocatorConfiguration.FirstAMapPageAbsolutePosition;
        }

        internal AllocationIndexes GetAllocationIndexes(long start, long end)
        {
            long relativeStart = GetRelativeOffset(start);
            long relativEnd = GetRelativeOffset(end);
            int startPageIndex = Convert.ToInt32(relativeStart / AllocatorConfiguration.AMapPageConfiguration.ByteCoverage);
            int endPageIndex = Convert.ToInt32(relativEnd / AllocatorConfiguration.AMapPageConfiguration.ByteCoverage);
            


            int allocationSize = AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize;
            int startBlockIndex = Convert.ToInt32((relativeStart - startPageIndex * AllocatorConfiguration.AMapPageConfiguration.ByteCoverage) / allocationSize);
            int endBlockIndex = Convert.ToInt32((relativEnd - endPageIndex * AllocatorConfiguration.AMapPageConfiguration.ByteCoverage) / allocationSize);

            return new AllocationIndexes(startPageIndex,endPageIndex,startBlockIndex,endBlockIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public bool IsAbsoluteByteOffsetFullyAllocated(long start, long end)
        {
            var allocationIndexes = GetAllocationIndexes(start, end);

            for (int pageIndex = allocationIndexes.StartPageIndex; pageIndex <= allocationIndexes.EndPageIndex; pageIndex++)
            {
                for (int blockIndex = allocationIndexes.StartBlockIndex; blockIndex <= allocationIndexes.EndBlockIndex; blockIndex++)
                {
                    if (!Pages[pageIndex].GetBlockAllocation(blockIndex))
                    {
                        return false;
                    }
                }
            }


            return true;
        }

        public bool IsAllocationAnAMapPage(long start)
        {
            int pageIndex = 0;

            long position = 0;

            int pageSize = AllocatorConfiguration.PstSettings.PageSize;

            foreach (var aMapPage in Pages)
            {           
                if (pageIndex == 0)
                {
                    position = AllocatorConfiguration.FirstAMapPageAbsolutePosition;
                }
                else
                {
                    position += AllocatorConfiguration.AMapPageConfiguration.ByteCoverage;
                }

                if (start >= position && start <= position + pageSize)
                {
                    return true;
                }

                pageIndex++;
            }

            return false;
        }

        public void ReadFirstPage(Stream stream)
        {
            stream.Position = AllocatorConfiguration.FirstAMapPageAbsolutePosition;
            FirstAMapPage.Read(new BinaryReader(stream));
        }

        /// <summary>
        ///     Reads all AMap pages from the stream after the first one.
        /// </summary>
        /// <param name="stream"></param>
        /// <remarks>
        ///     The first amap page is read initially with the PST file.
        /// </remarks>
        public void ReadAllPagesAfterFirst(Stream stream)
        {
            if (_pages.Count > 1)
            {
                // Already loaded.
                return;
            }

            // One when the first page was read with the file, zero when nothing has been read yet.
            int pageIndex = _pages.Count;
            var reader = new BinaryReader(stream);

            while (true)
            {
                // Every page sits at a fixed distance from the first one. The position has to be set for each page:
                // after a page has been read the stream is already positioned inside its own coverage range.
                long position = AllocatorConfiguration.FirstAMapPageAbsolutePosition
                                + (long)pageIndex * AllocatorConfiguration.AMapPageConfiguration.ByteCoverage;
                if (position + AllocatorConfiguration.AMapPageConfiguration.PageDataSize > stream.Length)
                {
                    break;
                }

                stream.Position = position;
                var amapPage = _pstFactory.AllocatorFactory.CreateAMapPage();
                amapPage.Read(reader);
                amapPage.AMapPageIndex = pageIndex;
                Pages.Add(amapPage);
                pageIndex++;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <remarks>
        ///     Sets the ibAMapLast in the Header Root.
        /// </remarks>
        public void WriteChangedPages(Stream stream)
        {
            var writer = new BinaryWriter(stream);

            

            int pageIndex = 0;
            foreach (var aMapPage in Pages)
            {
                // Every page sits at a fixed distance from the first one, whether the pages before it were written
                // or not.
                long position = AllocatorConfiguration.FirstAMapPageAbsolutePosition
                                + (long)pageIndex * AllocatorConfiguration.AMapPageConfiguration.ByteCoverage;

                if (aMapPage.HasChanged)
                {
                    stream.Position = position;
                    SetPageTrailerBidAndCrc(aMapPage, position);
                    aMapPage.Write(writer);
                }
                pageIndex++;
            }

            
        }


        /// <summary>
        ///     Calculates and updates the value of cbAMapFree and ibAMapLast in the header.
        /// </summary>
        internal void UpdateHeader()
        {
            long lastAMapPageAbsoluteFileOffset = 0;
            long totalFreeSpaceInBytes = 0;

            int pageIndex = 0;
            foreach (var aMapPage in Pages)
            {
                totalFreeSpaceInBytes += aMapPage.GetFreeSpaceBytes();
                if (pageIndex == 0)
                {
                    lastAMapPageAbsoluteFileOffset = AllocatorConfiguration.FirstAMapPageAbsolutePosition;
                }
                else
                {
                    lastAMapPageAbsoluteFileOffset += AllocatorConfiguration.AMapPageConfiguration.ByteCoverage;
                }

                

                

                pageIndex++;
            }

            _root.cbAMapFree = totalFreeSpaceInBytes;
            _root.ibAMapLast = lastAMapPageAbsoluteFileOffset;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="page"></param>
        /// <param name="position"></param>
        /// <remarks>
        ///     The BID of a AMap page is equal to its position.
        /// </remarks>
        protected void SetPageTrailerBidAndCrc(AbstractAMapPage page, long position)
        {
            page.PageTrailer.BlockIdValue = position;
            page.PageTrailer.Crc = Convert.ToInt64(Crc32.Compute(page.GetPageDataToWrite()));
        }
    }
}
