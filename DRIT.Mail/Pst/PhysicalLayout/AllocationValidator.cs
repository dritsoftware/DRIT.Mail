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
        public AllocationValidator(AbstractPstFile file):this(file,new ValidationResults())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllocationValidator"/> class.
        /// </summary>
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
        /// Gets or sets the ValidBlockAllocations.
        /// </summary>
        public List<Range<long>> ValidBlockAllocations { get; private set; }

        /// <summary>
        /// Gets or sets the ValidPageAllocations.
        /// </summary>
        public List<Range<long>> ValidPageAllocations { get; private set; }

        /// <summary>
        /// Gets or sets the BlocksShouldBeAllocated.
        /// </summary>
        public List<Range<long>> BlocksShouldBeAllocated { get; private set; }

        /// <summary>
        /// Gets or sets the PagesShouldBeAllocated.
        /// </summary>
        public List<Range<long>> PagesShouldBeAllocated { get; private set; }


        /// <summary>
        /// The IsValid method.
        /// </summary>
        public bool IsValid()
        {
            return _validationResults.Items.Count == 0;
        }

        /// <summary>
        /// The Validate method.
        /// </summary>
        public void Validate()
        {
            if (_amap.Pages.Count == 1)
            {
                _amap.ReadAllPagesAfterFirst(_file.Stream);
            }

            if (_pmap.Pages.Count == 1)
            {
                _pmap.ReadAllPagesAfterFirst(_file.Stream);
            }
            
            if (!_amap.FirstAMapPage.IsRelativeByteOffsetFullyAllocated(0, 512))
            {
                throw new Exception("AMap is not allocated");
            }

            if (!_amap.FirstAMapPage.IsRelativeByteOffsetFullyAllocated(512, 1024))
            {
                throw new Exception("PMap is not allocated");
            }

            long start = _file.Header.RootNbtLocation.BlockIdValue;


            AssertPageAllocated(Convert.ToInt64(_file.Header.RootNbtLocation.Position));

            AssertBTPageSubPageAllocation((UnicodeBTPage)_file.NodeDatabase.BtPagesManager.NbtRootPage);




            AssertPageAllocated(Convert.ToInt64(_file.Header.RootBbtLocation.Position));

            AssertBTPageSubPageAllocation((UnicodeBTPage)_file.NodeDatabase.BtPagesManager.BbtRootPage);
            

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
                var expectedAllocatedBlockIndexes = _allocationByAMapPage[pageIndex];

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
        /// The Results method.
        /// </summary>
        public ValidationResults Results
        {
            get { return _validationResults; }
        }

        private void AssertBTPageSubPageAllocation(IIntermediateBTPage page)
        {
            foreach (var entry in page.BtEntries.Values)
            {
                var subPage = page.SubPages.First(x => x.PageTrailer.BlockIdValue == entry.BlockReference.BlockIdValue);
                AssertPageAllocated(entry.BlockReference.Position);

                if (subPage is IIntermediateBTPage)
                {
                    AssertBTPageSubPageAllocation((IIntermediateBTPage)subPage);
                }
                
            }
        }

        private void AssertPageAllocated(long start)
        {
            long end = start + AllocatorConfiguration.PstFilePageSize - 1;
            if (!_amap.IsAbsoluteByteOffsetFullyAllocated(start, end))
            {
                PagesShouldBeAllocated.Add(new Range<long>(start,end));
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

            if (start%AllocatorConfiguration.PstFilePageSize != 0)
            {
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    string.Format("Page allocation start position ({0}) should be divisible by {1}", start, AllocatorConfiguration.PstFilePageSize));
            }
        }

        private void AssertBlockAllocated(long start, long end)
        {
            var allocationIndexes = _amap.GetAllocationIndexes(start, end);

            //TOD Multi page allocation

            if (!_allocationByAMapPage.ContainsKey(allocationIndexes.StartPageIndex))
            {
                _allocationByAMapPage.Add(allocationIndexes.StartPageIndex,new List<int>());
            }
            _allocationByAMapPage[allocationIndexes.StartPageIndex].AddRange(allocationIndexes.BlockIndexRange.GetItems());



            if (!_amap.IsAbsoluteByteOffsetFullyAllocated(start, end))
            {
                BlocksShouldBeAllocated.Add(new Range<long>(start, end));
            }
            else
            {
                ValidBlockAllocations.Add(new Range<long>(start, end));
            }

            if (start % BlockAllocationDefinition.BlockAllocationBytes != 0)
            {
                _validationResults.AddError("PhysicalLayout", "AllocationValidator",
                    string.Format("Block allocation start position ({0}) should be divisible by {1}", start, BlockAllocationDefinition.BlockAllocationBytes));
            }
        }
    }
}
