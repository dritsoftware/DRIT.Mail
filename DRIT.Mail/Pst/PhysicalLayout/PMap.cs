using System;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using DRIT.Mail.Pst.Shared.Algorithms;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Shared.Bytes;

    internal class PMap
    {
        private IAllocator _allocator;

        private readonly List<AbstractPMapPage> _pages;

        protected Root _root;

        protected IAllocatorFactory _allocatorFactory;

        public PMap(IAllocator allocator,AllocatorConfiguration allocatorConfiguration, Root root, IAllocatorFactory allocatorFactory)
        {
            _allocator = allocator;
            _pages = new List<AbstractPMapPage>();
            AllocatorConfiguration = allocatorConfiguration;
            _root = root;
            _allocatorFactory = allocatorFactory;
            Pages.Add(_allocatorFactory.CreatePMapPage());
        }

        public AllocatorConfiguration AllocatorConfiguration { get; private set; }

        public AbstractPMapPage FirstPMapPage
        {
            get
            {
                return _pages[0];
            }
        }

        public List<AbstractPMapPage> Pages
        {
            get
            {
                return _pages;
            }
        }

        internal AbstractPMapPage AddPage()
        {
            var page = _allocatorFactory.CreatePMapPage();
            Pages.Add(page);
            page.PMapPageIndex = Pages.Count - 1;
            if (Pages.Count > 1)
            {
                long position = AbstractPMapPage.ByteCoverage * (Pages.Count - 1) + AllocatorConfiguration.FirstPMapPageAbsolutePosition;

                _allocator.AllocatePage(position);

            }
            return page;
        }

        /// <summary>
        ///     Adds a PMap page filled with FF, when the position of the specified allocation (PST size)
        ///     requires the addition of a new PMap page.
        /// </summary>
        /// <param name="definition">Specifies the definition value.</param>
        internal void AddFFPageIfNecessary(BlockAllocationDefinition definition)
        {
            long position = definition.AbsoluteOffset.Maximum;

            int requiredPMapPageCount = Convert.ToInt32(position/
                                        AbstractPMapPage.ByteCoverage) + 1; //TODO Remainder is 0?
            if (requiredPMapPageCount > Pages.Count)
            {
                var page = AddPage();
                page.AllocateAll();
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="pageAllocation">The page allocation used by the operation.</param>
        /// <returns></returns>
        public void Allocate(PageAllocation pageAllocation)
        {
            //Allocate on existing pages
            foreach (AbstractPMapPage page in _pages)
            {
                page.Allocate(pageAllocation);

                if (pageAllocation.Allocated)
                {
                    break;
                }
            }

            if (!pageAllocation.Allocated)
            {
                AddPage();
                Allocate(pageAllocation);
            }

            if (pageAllocation.Allocated)
            {
                int firstPageIndex = pageAllocation.PMapPagePageIndexMap.Keys.Min();
                int lastPageIndex = pageAllocation.PMapPagePageIndexMap.Keys.Max();

                pageAllocation.AbsoluteOffset.Minimum =
                    GetAbsoluteOffset(
                        pageAllocation.PMapPagePageIndexMap[firstPageIndex].Minimum * AbstractPMapPage.AllocationSize,
                        firstPageIndex);
                pageAllocation.AbsoluteOffset.Maximum =
                    GetAbsoluteOffset(
                        (pageAllocation.PMapPagePageIndexMap[lastPageIndex].Maximum + 1)
                        * AbstractPMapPage.AllocationSize,
                        lastPageIndex);
            }
        }

        internal long GetAbsoluteOffset(long relativeOffset, int pageIndex)
        {
            return relativeOffset + AllocatorConfiguration.FirstAMapPageAbsolutePosition + pageIndex * AbstractPMapPage.ByteCoverage;
        }

        public List<long[]> GetAllocatedOffsetPairs()
        {
            var result = new List<long[]>();

            int pmapPageIndex = 0;
            foreach (AbstractPMapPage page in _pages)
            {
                int startPageIndex = 0;
                int endPageIndex = 0;
                foreach (int pageIndex in page.GetAllocatedPageIndexes())
                {
                    if (pageIndex == 0)
                    {
                        continue;
                    }

                    if (pageIndex - 1 != endPageIndex)
                    {
                        result.Add(
                            new[]
                                {
                                    GetAbsoluteOffset(
                                        startPageIndex * AbstractPMapPage.AllocationSize,
                                        pmapPageIndex),
                                    GetAbsoluteOffset(
                                        endPageIndex * AbstractPMapPage.AllocationSize,
                                        pmapPageIndex)
                                });
                        startPageIndex = pageIndex;
                    }

                    endPageIndex = pageIndex;
                }

                result.Add(
                    new[]
                        {
                            GetAbsoluteOffset(startPageIndex * AbstractPMapPage.AllocationSize, pmapPageIndex),
                            GetAbsoluteOffset(endPageIndex * AbstractPMapPage.AllocationSize, pmapPageIndex)
                        });

                pmapPageIndex++;
            }

            return result;
        }

        public bool IsAllocationAPMapPage(long start)
        {
            int pageIndex = 0;

            long position = 0;

            int pageSize = AllocatorConfiguration.PstSettings.PageSize;

            foreach (var aMapPage in Pages)
            {
                if (pageIndex == 0)
                {
                    position = AllocatorConfiguration.FirstPMapPageAbsolutePosition;
                }
                else
                {
                    position += AbstractPMapPage.ByteCoverage;
                }

                if (start >= position && start <= position + pageSize)
                {
                    return true;
                }

                pageIndex++;
            }

            return false;
        }

        /// <summary>
        /// </summary>
        /// <param name="stream"></param>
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
                // Every page sits at a fixed distance from the first one; set the position for each page because
                // reading a page leaves the stream inside its own coverage range.
                long position = AllocatorConfiguration.FirstPMapPageAbsolutePosition
                                + (long)pageIndex * AbstractPMapPage.ByteCoverage;
                if (position >= stream.Length)
                {
                    break;
                }

                stream.Position = position;
                var pMapPage = _allocatorFactory.CreatePMapPage();
                pMapPage.Read(reader);
                Pages.Add(pMapPage);
                pageIndex++;
            }
        }

        public void ReadFirstPage(Stream stream)
        {
            stream.Position = AllocatorConfiguration.FirstPMapPageAbsolutePosition;
            FirstPMapPage.Read(new BinaryReader(stream));
        }

        public void WriteAllPages(Stream stream)
        {
            var writer = new BinaryWriter(stream);
            long totalFreeSpaceInBytes = 0;
            int pageIndex = 0;
            foreach (var page in Pages)
            {
                totalFreeSpaceInBytes += page.GetFreeSpaceBytes();
                if (pageIndex == 0)
                {
                    stream.Position = AllocatorConfiguration.FirstPMapPageAbsolutePosition;
                }
                else
                {
                    stream.Position += AbstractPMapPage.ByteCoverage - AllocatorConfiguration.PstSettings.PageSize;
                }

                SetPageTrailerBidAndCrc(page, stream.Position);
                page.Write(writer);

                pageIndex++;
            }

            _root.cbPMapFree = totalFreeSpaceInBytes;
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="page"></param>
        /// <param name="position"></param>
        /// <remarks>
        ///     The BID of a PMap page is equal to its position.
        /// </remarks>
        protected void SetPageTrailerBidAndCrc(AbstractPMapPage page, long position)
        {
            page.PageTrailer.BlockIdValue = position;
            page.PageTrailer.Crc = Crc32.Compute(page.rgbPMapBits.GetByteArray());
        }
    }
}
