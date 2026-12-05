using System;
using DRIT.Mail.Pst.Validation;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.Shared;

    /// <summary>
    /// The allocation validator.
    /// </summary>
    internal class AllocationValidator : IValidator
    {
        private AbstractPstFile _file;

        private AMap _amap;

        private PMap _pmap;

        private IAllocator _allocator;

        private ValidationResults _validationResults;

        private Dictionary<int, List<int>> _allocationByAMapPage;  

        /// <summary>
        /// Initializes a new instance of the <see cref="AllocationValidator"/> class.
        /// </summary>
        /// <param name="file">The file or path to process.</param>
        public AllocationValidator(AbstractPstFile file):this(file,new ValidationResults())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllocationValidator"/> class.
        /// </summary>
        /// <param name="file">The file or path to process.</param>
        /// <param name="validationResults">The validation results used by the operation.</param>
        public AllocationValidator(AbstractPstFile file, ValidationResults validationResults)
        {
            _file = file;
            _allocator = file.Allocator;
            _amap = file.Allocator.AMap;
            _pmap = file.Allocator.PMap;
            _validationResults = validationResults;
            ValidBlockAllocations = new List<Range<long>>();
            ValidPageAllocations = new List<Range<long>>();
            BlocksShouldBeAllocated = new List<Range<long>>();
            PagesShouldBeAllocated = new List<Range<long>>();
            _allocationByAMapPage = new Dictionary<int, List<int>>();
        }

        /// <summary>
        /// Gets or sets the valid block allocations value.
        /// </summary>
        public List<Range<long>> ValidBlockAllocations { get; private set; }

        /// <summary>
        /// Gets or sets the valid page allocations value.
        /// </summary>
        public List<Range<long>> ValidPageAllocations { get; private set; }

        /// <summary>
        /// Gets or sets the blocks should be allocated value.
        /// </summary>
        public List<Range<long>> BlocksShouldBeAllocated { get; private set; }

        /// <summary>
        /// Gets or sets the pages should be allocated value.
        /// </summary>
        public List<Range<long>> PagesShouldBeAllocated { get; private set; }


        /// <summary>
        /// Processes the is valid data.
        /// </summary>
        public bool IsValid()
        {
            return _validationResults.Items.Count == 0;
        }

        /// <summary>
        /// Processes the validate data.
        /// </summary>
        public void Validate()
        {
            if (_amap.Pages.Count == 1)
            {
                _amap.ReadAllPagesAfterFirst(_file.Stream);
            }

            // Unicode 4K files have no page map.
            if (_pmap != null && _pmap.Pages.Count == 1)
            {
                _pmap.ReadAllPagesAfterFirst(_file.Stream);
            }

            int pageSize = Convert.ToInt32(_file.AllocatorConfiguration.PstSettings.PageSize);
            if (!_amap.FirstAMapPage.IsRelativeByteOffsetFullyAllocated(0, pageSize))
            {
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    "The first AMap page is not marked as allocated in the AMap.");
            }

            if (_pmap != null && !_amap.FirstAMapPage.IsRelativeByteOffsetFullyAllocated(512, 1024))
            {
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    "The first PMap page is not marked as allocated in the AMap.");
            }

            long start = _file.Header.RootNbtLocation.BlockIdValue;


            AssertPageAllocated(Convert.ToInt64(_file.Header.RootNbtLocation.Position));

            AssertBTPageSubPageAllocation(_file.NodeDatabase.BtPagesManager.NbtRootPage);




            AssertPageAllocated(Convert.ToInt64(_file.Header.RootBbtLocation.Position));

            AssertBTPageSubPageAllocation(_file.NodeDatabase.BtPagesManager.BbtRootPage);
            

            foreach (var entry in _file.NodeDatabase.Blocks.Values)
            {
                start = entry.BlockReference.Position;
                long end = start + entry.AlignedBlockSize-1;
                AssertBlockAllocated(start, end);
            }

            
            //var amapAllocatedOffsetPairs = this._amap.GetAllocatedOffsetPairs();

            for (int pageIndex = 0; pageIndex < _amap.Pages.Count; pageIndex++)
            {
                var amapPage = _amap.Pages[pageIndex];
                var allocatedBlockIndexes = amapPage.GetAllocatedBlockIndexes();

                // An AMap page that no page or block refers to (for example one that only holds free space) has
                // no entry in the map: that is not an error, it simply has nothing expected to be allocated.
                List<int> expectedAllocatedBlockIndexes;
                if (!_allocationByAMapPage.TryGetValue(pageIndex, out expectedAllocatedBlockIndexes))
                {
                    expectedAllocatedBlockIndexes = new List<int>();
                }

                var leakedBlockIndexes = allocatedBlockIndexes.Except(expectedAllocatedBlockIndexes).OrderBy(x=>x).ToArray();

                foreach (var leakedBlockIndex in leakedBlockIndexes)
                {
                    var absoluteAddress = _amap.GetAbsoluteOffsetOfBlockIndex(pageIndex, leakedBlockIndex);

                    if (!_allocator.IsAllocationPage(absoluteAddress))
                    {
                        _validationResults.AddWarning("PhysicalLayout", "AllocationValidator",
                        string.Format("AMap/PMap @{0} bid 0 address leaked", absoluteAddress));
                    }                  
                }
            }      
        }

        /// <summary>
        /// Gets or sets the results value.
        /// </summary>
        public ValidationResults Results
        {
            get { return _validationResults; }
        }

        private void AssertBTPageSubPageAllocation(IIntermediateBTPage page)
        {
            // A tree that is a single leaf page has no intermediate root page: there are no sub pages to check.
            if (page == null)
            {
                return;
            }

            foreach (var entry in page.BtEntries.Values)
            {
                var subPage = page.SubPages.FirstOrDefault(x => x.PageTrailer.BlockIdValue == entry.BlockReference.BlockIdValue);
                AssertPageAllocated(entry.BlockReference.Position);

                if (subPage == null)
                {
                    _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                        string.Format("The B-tree page referenced at position {0} (BID 0x{1:X}) is not loaded.",
                            entry.BlockReference.Position, entry.BlockReference.BlockIdValue));
                    continue;
                }

                if (subPage is IIntermediateBTPage)
                {
                    AssertBTPageSubPageAllocation((IIntermediateBTPage)subPage);
                }
                
            }
        }

        private void AssertPageAllocated(long start)
        {
            long pageSize = _file.AllocatorConfiguration.PstSettings.PageSize;
            long end = start + pageSize - 1;
            if (!_amap.IsAbsoluteByteOffsetFullyAllocated(start, end))
            {
                PagesShouldBeAllocated.Add(new Range<long>(start,end));
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    string.Format("The page at position {0} is not marked as allocated in the AMap.", start), start);
            }
            else
            {
                ValidPageAllocations.Add(new Range<long>(start,end));
            }

            var allocationIndexes = _amap.GetAllocationIndexes(start, end);
            if (!_allocationByAMapPage.ContainsKey(allocationIndexes.StartPageIndex))
            {
                _allocationByAMapPage.Add(allocationIndexes.StartPageIndex, new List<int>());
            }
            _allocationByAMapPage[allocationIndexes.StartPageIndex].AddRange(allocationIndexes.BlockIndexRange.GetItems());

            if (start % pageSize != 0)
            {
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    string.Format("Page allocation start position ({0}) should be divisible by {1}", start, pageSize));
            }
        }

        private void AssertBlockAllocated(long start, long end)
        {
            var allocationIndexes = _amap.GetAllocationIndexes(start, end);

            if (allocationIndexes.StartPageIndex != allocationIndexes.EndPageIndex)
            {
                // An AMap page sits at the start of the range it covers, so a valid block cannot straddle two pages.
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    string.Format("The block at position {0} spans more than one AMap page.", start), start);
            }
            else
            {
                if (!_allocationByAMapPage.ContainsKey(allocationIndexes.StartPageIndex))
                {
                    _allocationByAMapPage.Add(allocationIndexes.StartPageIndex, new List<int>());
                }
                _allocationByAMapPage[allocationIndexes.StartPageIndex].AddRange(allocationIndexes.BlockIndexRange.GetItems());
            }



            if (!_amap.IsAbsoluteByteOffsetFullyAllocated(start, end))
            {
                BlocksShouldBeAllocated.Add(new Range<long>(start, end));
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    string.Format("The block at position {0} is not marked as allocated in the AMap.", start), start);
            }
            else
            {
                ValidBlockAllocations.Add(new Range<long>(start, end));
            }

            int unitSize = _file.AllocatorConfiguration.AMapPageConfiguration.AMapAllocationSize;
            if (start % unitSize != 0)
            {
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    string.Format("Block allocation start position ({0}) should be divisible by {1}", start, unitSize));
            }
        }
    }
}
