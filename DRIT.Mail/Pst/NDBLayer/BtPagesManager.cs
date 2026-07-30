using System;
using System.Collections.Generic;
using System.Linq;
using DRIT.Mail.Pst.Algorithms;
using DRIT.Mail.Pst.Shared.Algorithms;
using DRIT.Mail.Pst.NDBLayer.DataStructures;

namespace DRIT.Mail.Pst.NDBLayer
{
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using DRIT.Mail.Pst.Shared;
    using DRIT.Mail.Pst.Shared.Collections;
    using DRIT.Mail.Pst.Shared.Collections.Tree;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Linq;

    /// <summary>
    ///     Handles the BTPages build, read and write in the NDB layer.
    /// </summary>
    internal class BtPagesManager
    {
        protected Stream _stream;

        

        protected IHeader _header;

        protected AbstractNodeDatabase _nodeDatabase;

        protected IAllocator _allocator;

        private AbstractPstFile _file;

        private Dictionary<long, long> _blockCrcs;
 
        /// <summary>
        ///     Stores NID to NBT Page mapping.
        /// </summary>
        private Dictionary<long, INBTPage> _nodeNbtPageMap;

        /// <summary>
        ///     Stores Block BID to BBT Page mapping.
        /// </summary>
        private Dictionary<long, IBbtPage> _blockBbtPageMap;

        /// <summary>
        ///     Stores mapping between Page BIDs and all BT pages.
        /// </summary>
        private Dictionary<long, IBTPage> _bidBTPageMap;

        private Dictionary<long, IBTPage> _positionBTPageMap; 

        /// <summary>
        ///     Stores mapping between child NBT Page BIDs to Intermediate pages.
        /// </summary>
        private Dictionary<long, IIntermediateBTPage> _nodePageBidsToIntermediatePageMap;

        private Dictionary<long, IIntermediateBTPage> _blockPageBidsToIntermediatePageMap;

        /// <summary>
        ///     Stores mapping between Page BIDS to NBT Pages.
        /// </summary>
        private Dictionary<long, INBTPage> _bidToNbtPage;


        private Dictionary<long, IBbtPage> _bidToBBtPage;

        private Dictionary<long, IIntermediateBTPage> _bidToBtPage; 

        private Dictionary<long, INBTPage> _changedNbtPages; 

        private Dictionary<long, IBbtPage> _changedBbtPages;

        private Queue<IIntermediateBTPage> _changedIntermediateBtPages;

        private List<IBTPage> _changedPages; 

        private Tree<IIntermediateBTPage> _nodeIntermediatePageTree;

        private Tree<IIntermediateBTPage> _blockIntermediatePageTree;

        public BtPagesManager(AbstractPstFile file, AbstractNodeDatabase nodeDatabase)
        {
            this._stream = file.Stream;
            
            this._file = file;
            this._nodeDatabase = nodeDatabase;
            this._allocator = this._file.Allocator;
            this._header = file.Header;

            this._blockCrcs = new Dictionary<long, long>();
            this._nodeNbtPageMap = new Dictionary<long, INBTPage>();
            this._blockBbtPageMap = new Dictionary<long, IBbtPage>();
            this._bidBTPageMap = new Dictionary<long, IBTPage>();
            this._positionBTPageMap = new Dictionary<long, IBTPage>();
            this._nodePageBidsToIntermediatePageMap = new Dictionary<long, IIntermediateBTPage>();
            this._blockPageBidsToIntermediatePageMap = new Dictionary<long, IIntermediateBTPage>();
            this._bidToNbtPage = new Dictionary<long, INBTPage>();
            this._bidToBBtPage = new Dictionary<long, IBbtPage>();
            this._bidToBtPage = new Dictionary<long, IIntermediateBTPage>();
            this._nodeIntermediatePageTree = new Tree<IIntermediateBTPage>();
            this._blockIntermediatePageTree = new Tree<IIntermediateBTPage>();
            this._changedNbtPages = new Dictionary<long, INBTPage>();
            this._changedBbtPages = new Dictionary<long, IBbtPage>();
            this._changedIntermediateBtPages = new Queue<IIntermediateBTPage>();
            this._changedPages = new List<IBTPage>();
        }

        protected IBtEntry _parentBTEntry;

        public IIntermediateBTPage NbtRootPage { get; internal set; }

        public IIntermediateBTPage BbtRootPage { get; internal set; }

        /// <summary>
        ///     Stores the reference for the root Nbt page.
        /// </summary>
        /// <remarks>
        ///     This information is stored in the header.
        /// </remarks>
        public IBlockReference RootNbtBlockReference
        {
            get
            {
                return this._header.RootNbtLocation;
            }

            internal set
            {
                this._header.RootNbtLocation.BlockIdValue = value.BlockIdValue;
                this._header.RootNbtLocation.Position = value.Position;
            }
        }

        /// <summary>
        ///     Stores the reference to the root Bbt page.
        /// </summary>
        /// <remarks>
        ///     This information is stored in the header.
        /// </remarks>
        public IBlockReference RootBbtBlockReference
        {
            get
            {
                return this._header.RootBbtLocation;
            }

            internal set
            {
                this._header.RootBbtLocation.BlockIdValue = value.BlockIdValue;
                this._header.RootBbtLocation.Position = value.Position;
            }
        }

        internal List<IBTPage> ChangedPages
        {
            get { return _changedPages; }
        }

        public Dictionary<long, long> BlockCrcs
        {
            get { return _blockCrcs; }
        }

        /// <summary>
        ///     Stores mapping between Page BIDs and all BT pages.
        /// </summary>
        internal Dictionary<long, IBTPage> BidBtPageMap
        {
            get { return _bidBTPageMap; }
        }

        public Dictionary<long, IBTPage> PositionBtPageMap
        {
            get { return _positionBTPageMap; }
        }

        /// <summary>
        ///     Builds the required number of intermediate BTPages to store NBT or BBT entries.
        /// </summary>
        /// <remarks>
        ///     If it is a new PST file blocks are not yet mapped to BBT pages. In this case build the pages.
        /// </remarks>
        internal void BuildBTPages()
        {
            //TODO This builds one level BTree only

            if (this._blockBbtPageMap.Count == 0)
            {
                this.BuildBlockBtPages();
                this.BuildNodeBtPages();
            }
            else
            {
                this.BuildChangedBTPages();
            }
            
        }

        /// <summary>
        ///     Collect the changes required in upper level intermediate pages based on the changes in NBT
        ///     and BBT leaf page changes.
        /// </summary>
        internal void BuildChangedBTPages()
        {
            this.HandleNewBlocksWithoutPages();

            foreach (var nbtPage in this._changedNbtPages.Values)
            {
                this.BuildChangedUpperLevelBTPages(nbtPage);
            }

            foreach (var bbtPage in this._changedBbtPages.Values)
            {
                this.BuildUpperLevelBTPages(bbtPage);
            }

            foreach (var btPage in this._changedIntermediateBtPages)
            {
                this.BuildUpperLevelBlockBTPages(btPage);
            }
        }

        /// <summary>
        ///     Get the blocks without BBTPages.
        /// </summary>
        /// <remarks>
        ///     Collect the blocks not yet assigned to BBT pages.
        ///     Get the last BBT page.
        /// </remarks>
        internal void HandleNewBlocksWithoutPages()
        {
            var blockIdsNotHavingPage = this._nodeDatabase.Blocks.Keys.Except(this._blockBbtPageMap.Keys).ToArray();

            if (blockIdsNotHavingPage.Length == 0)
            {
                return;
            }

            var lastBBTPage = this._blockBbtPageMap.Values.Last();

            this.AddEntriesToExistingBBTPage(lastBBTPage, blockIdsNotHavingPage);

            //TODO Add New BBTPages
        }

        private long[] AddEntriesToExistingBBTPage(IBbtPage page, long[] blockIds)
        {
            var addedBlockIds = new List<long>();
            foreach (var blockId in blockIds)
            {
                var blockEntry = this._nodeDatabase.Blocks[blockId];

                page.BbtEntries.Add(blockId, blockEntry);
                addedBlockIds.Add(blockId);
                blockEntry.ReferenceCount++;
                if (page.MaximumNumberOfEntries == page.NumberOfEntries)
                {
                    break;
                }

            }

            page.NumberOfEntries = page.BbtEntries.Count;

            this._changedBbtPages.AddIfNotContains(page.PageTrailer.BlockIdValue, page);
            this.ChangedPages.AddIfNotContains(page);

            return blockIds.Except(addedBlockIds).ToArray();
        }

        /// <summary>
        ///     Collects and change the upper level page of a changed NBT page.
        /// </summary>
        /// <remarks>
        ///     Get the intermediate page holding entries for the NBT page.
        ///     Find the old entry for the NBT page. Replace with the new entry.
        ///     Free the allocation of the old NBT page.
        ///     Update the BID to NBT page mapping.
        /// </remarks>
        /// <param name="nbtPage"></param>
        private void BuildChangedUpperLevelBTPages(INBTPage nbtPage)
        {
            
            long btKey = this.GetBtKey(nbtPage);


            //Find the level 1 BT Page holding entries to the BBT Page
            var intermediateLevel1NodeBtPage = this._nodePageBidsToIntermediatePageMap[nbtPage.PageTrailer.BlockIdValue];
            var oldBtPageEntry = intermediateLevel1NodeBtPage.BtEntries[nbtPage.PageTrailer.BlockIdValue];
            var newBtPageEntry = this.GetBtEntryWithAllocateAndAssignBlockReference(nbtPage, btKey);
            intermediateLevel1NodeBtPage.BtEntries.Remove(oldBtPageEntry.BlockReference.BlockIdValue);
            intermediateLevel1NodeBtPage.BtEntries.Add(newBtPageEntry.BlockReference.BlockIdValue, newBtPageEntry);
            //Free BBTPage allocation
            this._allocator.FreePage(oldBtPageEntry.BlockReference.Position);

            //Update BBT Page BID to BBT Page map
            this._bidToNbtPage.Remove(oldBtPageEntry.BlockReference.BlockIdValue);
            this._bidToNbtPage.Add(newBtPageEntry.BlockReference.BlockIdValue, nbtPage);

            this._nodePageBidsToIntermediatePageMap.Remove(oldBtPageEntry.BlockReference.BlockIdValue);
            this._nodePageBidsToIntermediatePageMap.Add(newBtPageEntry.BlockReference.BlockIdValue,
                intermediateLevel1NodeBtPage);

            this.SetPageCrc(intermediateLevel1NodeBtPage);

            this._changedIntermediateBtPages.EnqueueIfNotContains(intermediateLevel1NodeBtPage);

            
            this.ChangedPages.AddIfNotContains(intermediateLevel1NodeBtPage);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bbtPage"></param>
        /// <remarks>
        ///     Calculate the new BTKey.
        ///     Assign new BID to the BBTPage and allocate to a new location.
        ///     Remove the old allocation of the BBTPage.
        /// </remarks>
        private void BuildUpperLevelBTPages(IBbtPage bbtPage)
        {
            //long btKey = bbtPage.BbtEntries.Values.Select(x => x.BlockReference.BlockIdValue).Min();
            long btKey = this.GetBtKey(bbtPage);
            

            //Find the level 1 BT Page holding entries to the BBT Page
            var intermediateLevel1BlockBtPage = this._blockPageBidsToIntermediatePageMap[bbtPage.PageTrailer.BlockIdValue];
            var oldBbtPageEntry = intermediateLevel1BlockBtPage.BtEntries[bbtPage.PageTrailer.BlockIdValue];
            var newBbtPageEntry = this.GetBtEntryWithAllocateAndAssignBlockReference(bbtPage, btKey);
            intermediateLevel1BlockBtPage.BtEntries.Remove(oldBbtPageEntry.BlockReference.BlockIdValue);
            intermediateLevel1BlockBtPage.BtEntries.Add(newBbtPageEntry.BlockReference.BlockIdValue, newBbtPageEntry);
            //Free BBTPage allocation
            this._allocator.FreePage(oldBbtPageEntry.BlockReference.Position);
            
            //Update BBT Page BID to BBT Page map
            this._bidToBBtPage.Remove(oldBbtPageEntry.BlockReference.BlockIdValue);
            this._bidToBBtPage.Add(newBbtPageEntry.BlockReference.BlockIdValue, bbtPage);

            this._blockPageBidsToIntermediatePageMap.Remove(oldBbtPageEntry.BlockReference.BlockIdValue);
            this._blockPageBidsToIntermediatePageMap.Add(newBbtPageEntry.BlockReference.BlockIdValue,
                intermediateLevel1BlockBtPage);

            this._changedIntermediateBtPages.EnqueueIfNotContains(intermediateLevel1BlockBtPage);

            this.ChangedPages.AddIfNotContains(intermediateLevel1BlockBtPage);
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="btPage"></param>
        /// <remarks>
        ///     Checks if the specified intermediate BTPage has a parent page (if its BID exists within the entries of another intermediate page).
        ///     If not, nothing is done.
        ///     Get the the parent page, and the BTEntry referencing the specified page.
        ///     Free the existing allocation of the specified page.
        ///     Allocate and set new BID and IB on the sp 
        /// </remarks>
        private void BuildUpperLevelBlockBTPages(IIntermediateBTPage btPage)
        {
            if (!this._blockPageBidsToIntermediatePageMap.ContainsKey(btPage.PageTrailer.BlockIdValue))
            {
                //This is the Root page
                if (btPage.PageTrailer.PageType == PageType.ptypeNBT)
                {
                    this._allocator.FreePage(this.RootNbtBlockReference.Position);
                    this.RootNbtBlockReference = this.AllocateAndAssignBlockReference(btPage);
                }

                if (btPage.PageTrailer.PageType == PageType.ptypeBBT)
                {
                    this._allocator.FreePage(this.RootBbtBlockReference.Position);
                    this.RootBbtBlockReference = this.AllocateAndAssignBlockReference(btPage);
                }
                
                return;
            }
            var parentIntermediatePage = this._blockPageBidsToIntermediatePageMap[btPage.PageTrailer.BlockIdValue];
            var btEntry = parentIntermediatePage.BtEntries[btPage.PageTrailer.BlockIdValue];

            parentIntermediatePage.BtEntries.Remove(btPage.PageTrailer.BlockIdValue);
            this._allocator.FreePage(btEntry.BlockReference.Position);
            long btKey = this.GetBtKey(btPage);
            var newBbtPageEntry = this.GetBtEntryWithAllocateAndAssignBlockReference(btPage, btKey);


            parentIntermediatePage.BtEntries.Add(newBbtPageEntry.BlockReference.BlockIdValue, newBbtPageEntry);
            
            this._changedIntermediateBtPages.EnqueueIfNotContains(parentIntermediatePage);
        }
        /// <summary>
        /// 
        /// </summary>
        internal void BuildNodeBtPages()
        {
            int requiredLevels = this.CalculateRequiredBTPageLevelsForNodes();
            if (requiredLevels == 0)
            {
                var result = this.BuildIntermediateLevelOneNodeBtPage(this.BuildNbtPages());
                this.RootNbtBlockReference.From(result.Left);
                this.NbtRootPage = result.Right;
                this.ChangedPages.AddIfNotContains(result.Right);
            }
            else
            {
                var intermediatePages = new List<Pair<IBlockReference, IIntermediateBTPage>>();
                foreach (var nbtPageBatch in this.BuildNbtPages().GroupEveryShrinkLast(this._nodeDatabase.NdbConfiguration.MaximumNumberOfNbtEntries))
                {
                    var intermediatePage = this.BuildIntermediateLevelOneNodeBtPage(nbtPageBatch);
                    intermediatePages.Add(intermediatePage);
                    this.ChangedPages.AddIfNotContains(intermediatePage.Right);
                }


                for (int level = 2; level <= requiredLevels; level++)
                {
                    var results = this.BuildIntermediateNodeBtPages(intermediatePages, Convert.ToByte(level)).ToArray();
                    intermediatePages.Clear();
                    intermediatePages.AddRange(results);
                    foreach (var result in intermediatePages)
                    {
                        this.ChangedPages.AddIfNotContains(result.Right);
                    }

                    if (level == requiredLevels)
                    {
                        var firstResult = intermediatePages.First();
                        this.RootNbtBlockReference.From(firstResult.Left);
                        this.NbtRootPage = firstResult.Right;
                    }
                }
                
            }
            
        }

        /// <summary>
        ///     Build the BT pages required for storing blocks.
        /// </summary>
        internal void BuildBlockBtPages()
        {
            int requiredLevels = this.CalculateRequiredBTPageLevelsForBlocks();
            if (requiredLevels == 0)
            {
                var result = this.BuildIntermediateLevelOneBlockBtPage(this.BuildBbtPages());
                this.RootBbtBlockReference.From(result.Left);
                this.BbtRootPage = result.Right;
                this.ChangedPages.AddIfNotContains(result.Right);
            }
            else
            {
                var intermediatePages = new List<Pair<IBlockReference, IIntermediateBTPage>>();
                foreach (var bbtPageBatch in this.BuildBbtPages().GroupEveryShrinkLast(this._nodeDatabase.NdbConfiguration.MaximumNumberOfBbtEntries))
                {
                    var intermediatePage = this.BuildIntermediateLevelOneBlockBtPage(bbtPageBatch);
                    intermediatePages.Add(intermediatePage);
                    this.ChangedPages.AddIfNotContains(intermediatePage.Right);
                }


                for (int level = 2; level <= requiredLevels; level++)
                {
                    var results = this.BuildIntermediateBlockBtPages(intermediatePages, Convert.ToByte(level)).ToArray();
                    intermediatePages.Clear();
                    intermediatePages.AddRange(results);
                    foreach (var result in intermediatePages)
                    {
                        this.ChangedPages.AddIfNotContains(result.Right);
                    }

                    if (level == requiredLevels)
                    {
                        var firstResult = intermediatePages.First();
                        this.RootBbtBlockReference.From(firstResult.Left);
                        this.BbtRootPage = firstResult.Right;
                    }
                }
                
                
                
                
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nbtPages"></param>
        /// <returns></returns>
        /// <remarks>
        ///     Create the list of entries to add. Add the sub pages to the BTPage.
        ///     Sets the root Nbt block reference.
        /// </remarks>
        private Pair<IBlockReference, IIntermediateBTPage> BuildIntermediateLevelOneNodeBtPage(IEnumerable<INBTPage> nbtPages)
        {
            var btPage = this._nodeDatabase.CreateIntermediateBtPage();
            var btEntryList = new List<IBtEntry>();

            foreach (INBTPage nbtPage in nbtPages)
            {          
                var btEntry = this.GetBtEntryWithAllocateAndAssignBlockReference(nbtPage,this.GetBtKey(nbtPage));
                
                btPage.SubPages.Add(nbtPage);
                btEntryList.Add(btEntry);

                this._bidToNbtPage.Add(btEntry.BlockReference.BlockIdValue, nbtPage);
                this.BidBtPageMap.Add(btEntry.BlockReference.BlockIdValue, nbtPage);
                this._nodePageBidsToIntermediatePageMap.Add(btEntry.BlockReference.BlockIdValue, btPage);
                this.ChangedPages.AddIfNotContains(nbtPage);
            }

            IBlockReference blockReference = this._nodeDatabase.CreateAndAllocatePage();

            this.SetPageEntriesTrailer(btPage, btEntryList, blockReference, 1, PageType.ptypeNBT);

            return new Pair<IBlockReference, IIntermediateBTPage>(blockReference, btPage);
        }

        private long GetBtKey(INBTPage nbtPage)
        {
            return Convert.ToInt32(nbtPage.NbtEntries.Values.Select(x => x.Nid).Min());
        }

        private long GetBtKey(IBbtPage bbtPage)
        {
            return bbtPage.BbtEntries.Values.Select(x => x.BlockReference.BlockIdValue).Min();
        }

        private long GetBtKey(IIntermediateBTPage btPage)
        {
            return btPage.BtEntries.Values.Select(x => x.BlockReference.BlockIdValue).Min();
        }

        /// <summary>
        ///     Allocates page sets allocation details on the page, and returns a corresponding BTEntry.
        /// </summary>
        /// <param name="page"></param>
        /// <param name="btKey"></param>
        /// <returns></returns>
        private IBtEntry GetBtEntryWithAllocateAndAssignBlockReference(IBTPage page,long btKey)
        {
            var pageReference = this._nodeDatabase.CreateAndAllocatePage();
            var btEntry = this._nodeDatabase.CreateBtEntry();
            btEntry.Key = btKey;
            btEntry.BlockReference.From(pageReference);
            page.PageTrailer.BlockIdValue = btEntry.BlockReference.BlockIdValue;
            page.PageTrailer.Signature = BlockSignature.ComputeSignature(page.PageTrailer.BlockIdValue, btEntry.BlockReference.Position);

            return btEntry;
        }

        private IBlockReference AllocateAndAssignBlockReference(IBTPage page)
        {
            var pageReference = this._nodeDatabase.CreateAndAllocatePage();
            page.PageTrailer.BlockIdValue = pageReference.BlockIdValue;
            page.PageTrailer.Signature = BlockSignature.ComputeSignature(page.PageTrailer.BlockIdValue, pageReference.Position);
            return pageReference;
        }

        /// <summary>
        ///     Build a BtPage for the specified BBT Pages.
        /// </summary>
        /// <param name="bbtPages"></param>
        /// <returns></returns>
        private Pair<IBlockReference, IIntermediateBTPage> BuildIntermediateLevelOneBlockBtPage(IEnumerable<IBbtPage> bbtPages)
        {
            var btPage = this._nodeDatabase.CreateIntermediateBtPage();

            var btEntryList = new List<IBtEntry>();

            foreach (var bbtPage in bbtPages)
            {
                var btEntry = this.GetBtEntryWithAllocateAndAssignBlockReference(bbtPage, this.GetBtKey(bbtPage));
                
                btPage.SubPages.Add(bbtPage);
                btEntryList.Add(btEntry);

                this._bidToBBtPage.Add(btEntry.BlockReference.BlockIdValue, bbtPage);
                this.BidBtPageMap.Add(btEntry.BlockReference.BlockIdValue, bbtPage);
                this._blockPageBidsToIntermediatePageMap.Add(btEntry.BlockReference.BlockIdValue, btPage);
                this.ChangedPages.AddIfNotContains(bbtPage);
            }

            IBlockReference blockReference = this._nodeDatabase.CreateAndAllocatePage();

            this.SetPageEntriesTrailer(btPage, btEntryList, blockReference, 1, PageType.ptypeBBT);

            return new Pair<IBlockReference, IIntermediateBTPage>(blockReference, btPage);
        }

        /// <summary>
        ///     Builds the NBT pages for nodes based on the nodes available.
        /// </summary>
        /// <returns></returns>
        private IEnumerable<INBTPage> BuildNbtPages()
        {
            byte cEntMax = Convert.ToByte(this._nodeDatabase.NdbConfiguration.MaximumNumberOfNbtEntries);

            foreach (var nbtPageEntries in this._nodeDatabase.Nodes.Values.OrderBy(x => x.Nid).GroupEveryShrinkLastAsArrays(cEntMax))
            {               
                yield return this.BuildNbtPage(nbtPageEntries);
            }
        }

        /// <summary>
        ///     Builds an NBT page from the specified number of entries.
        /// </summary>
        /// <param name="entries"></param>
        /// <returns></returns>
        private INBTPage BuildNbtPage(INbtEntry[] entries)
        {
            byte cEntMax = Convert.ToByte(this._nodeDatabase.NdbConfiguration.MaximumNumberOfNbtEntries);

            var page = this._nodeDatabase.CreateNbtPage();

            foreach (var nbtPageEntry in entries)
            {
                page.NbtEntries.Add(nbtPageEntry.Nid, nbtPageEntry);

                this._nodeNbtPageMap.Add(nbtPageEntry.Nid, page);
            }

            page.NumberOfEntries = Convert.ToByte(page.NbtEntries.Count);
            page.EntrySize = this._nodeDatabase.NdbConfiguration.NbtEntrySize;
            page.MaximumNumberOfEntries = cEntMax;
            page.Level = 0;

            this.SetPageCrc(page);

            page.PageTrailer.PageType = PageType.ptypeNBT;

            this.ChangedPages.AddIfNotContains(page);
            return page;
        }

        /// <summary>
        ///     Builds the required BBT Pages to store the block entries.
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     Set the reference count for BBT entries.
        /// </remarks>
        private IEnumerable<IBbtPage> BuildBbtPages()
        {
            byte cEntMax = Convert.ToByte(this._nodeDatabase.NdbConfiguration.MaximumNumberOfBbtEntries);

            this._nodeDatabase.SetBBtEntryReferenceCounts(this._nodeDatabase.Blocks.Values);

            foreach (var bbtPageEntries in this._nodeDatabase.Blocks.Values.GroupEveryShrinkLastAsArrays(cEntMax))
            {

                var page = this.BuildBbtPage(bbtPageEntries);
                
                yield return page;
            }
        }



        private IBbtPage BuildBbtPage(IBBTEntry[] entries)
        {
            byte cEntMax = Convert.ToByte(this._nodeDatabase.NdbConfiguration.MaximumNumberOfBbtEntries);

            var page = this._nodeDatabase.CreateBbtPage();
            foreach (var bbtPageEntry in entries)
            {
                page.BbtEntries.Add(bbtPageEntry.BlockReference.BlockIdValue, bbtPageEntry);
                this._blockBbtPageMap.Add(bbtPageEntry.BlockReference.BlockIdValue, page);
            }

            page.NumberOfEntries = Convert.ToByte(page.BbtEntries.Count);
            page.EntrySize = this._nodeDatabase.NdbConfiguration.BbtEntrySize;
            page.MaximumNumberOfEntries = cEntMax;
            page.Level = 0;

            this.SetPageCrc(page);

            page.PageTrailer.PageType = PageType.ptypeBBT;

            return page;
        }

        private IEnumerable<Pair<IBlockReference, IIntermediateBTPage>> BuildIntermediateNodeBtPages(IEnumerable<Pair<IBlockReference, IIntermediateBTPage>> intermediateBtPages, byte level)
        {
            return this.BuildIntermediateBtPage(intermediateBtPages, level, PageType.ptypeNBT);
        }

        private IEnumerable<Pair<IBlockReference, IIntermediateBTPage>> BuildIntermediateBlockBtPages(IEnumerable<Pair<IBlockReference, IIntermediateBTPage>> intermediateBtPages, byte level)
        {
            return this.BuildIntermediateBtPage(intermediateBtPages, level, PageType.ptypeBBT);
        }

        /// <summary>
        ///     Builds an intermediate BTPage from the specified sub intermediate pages.
        /// </summary>
        /// <param name="intermediateBtPages"></param>
        /// <param name="level"></param>
        /// <param name="pageType"></param>
        /// <returns></returns>
        private IEnumerable<Pair<IBlockReference, IIntermediateBTPage>> BuildIntermediateBtPage(IEnumerable<Pair<IBlockReference, IIntermediateBTPage>> intermediateBtPages, byte level, PageType pageType)
        {
            byte cEntMax = Convert.ToByte(this._nodeDatabase.NdbConfiguration.MaximumNumberOfBtEntries);

            foreach (var intermediateBtPageBatch in intermediateBtPages.GroupEveryShrinkLastAsArrays(cEntMax))
            {
                var btPage = this._nodeDatabase.CreateIntermediateBtPage();

                var btEntryList = new List<IBtEntry>();

                foreach (var pair in intermediateBtPageBatch)
                {
                    IIntermediateBTPage intermediateBtPage = pair.Right;
                    var subpageReference = pair.Left;
                    //var subpageReference = this._nodeDatabase.CreateAndAllocatePage();
                    var btEntry = this._nodeDatabase.CreateBtEntry();
                    btEntry.Key = Convert.ToInt32(intermediateBtPage.BtEntries.Values.Select(x => x.Key).Min());
                    btEntry.BlockReference.From(subpageReference);
                    intermediateBtPage.PageTrailer.BlockIdValue = btEntry.BlockReference.BlockIdValue;
                    intermediateBtPage.PageTrailer.Signature = BlockSignature.ComputeSignature(intermediateBtPage.PageTrailer.BlockIdValue, btEntry.BlockReference.Position);

                    btPage.SubPages.Add(intermediateBtPage);
                    btEntryList.Add(btEntry);
                }

                IBlockReference blockReference = this._nodeDatabase.CreateAndAllocatePage();

                this.SetPageEntriesTrailer(btPage, btEntryList, blockReference, level, pageType);

                yield return new Pair<IBlockReference, IIntermediateBTPage>(blockReference, btPage);
                //yield return this.BuildNbtPage(nbtPageEntries);
            }

            
        }

        internal int CalculateRequiredBTPageLevelsForNodes()
        {
            return CalculateRequiredBTPageLevelsForNodes(this._nodeDatabase.Nodes.Count, this._nodeDatabase.NdbConfiguration);
        }

        internal int CalculateRequiredBTPageLevelsForBlocks()
        {
            return CalculateRequiredBTPageLevelsForBlocks(this._nodeDatabase.Blocks.Count, this._nodeDatabase.NdbConfiguration);
        }

        internal static int CalculateRequiredBTPageLevelsForNodes(int nodeCount, NdbConfiguration ndbConfiguration)
        {
            int numberOfNBTPages = (nodeCount * ndbConfiguration.NbtEntrySize) / ndbConfiguration.BTPageDataSize;
            return CalculateRequiredBTPageLevels(numberOfNBTPages, ndbConfiguration);
        }

        internal static int CalculateRequiredBTPageLevelsForBlocks(int blockCount, NdbConfiguration ndbConfiguration)
        {
            int numberOfBBTPages = (blockCount * ndbConfiguration.NbtEntrySize) / ndbConfiguration.BTPageDataSize;
            return CalculateRequiredBTPageLevels(numberOfBBTPages, ndbConfiguration);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="numberOfLeafPages"></param>
        /// <param name="ndbConfiguration"></param>
        /// <returns></returns>
        private static int CalculateRequiredBTPageLevels(int numberOfLeafPages, NdbConfiguration ndbConfiguration)
        {
            int numberOfBTPages = (numberOfLeafPages * ndbConfiguration.BTEntrySize) / ndbConfiguration.BTPageDataSize;

            //TODO General solution
            if (numberOfBTPages == 0)
            {
                return 0;
            }

            if (numberOfBTPages < ndbConfiguration.MaximumNumberOfBtEntries)
            {
                return 2;
            }

            if (numberOfBTPages < Math.Pow(ndbConfiguration.MaximumNumberOfBtEntries, 2))
            {
                return 3;
            }

            if (numberOfBTPages < Math.Pow(ndbConfiguration.MaximumNumberOfBtEntries, 3))
            {
                return 4;
            }

            if (numberOfBTPages < Math.Pow(ndbConfiguration.MaximumNumberOfBtEntries, 4))
            {
                return 5;
            }

            return 6;
        }

        /// <summary>
        ///     Reads node and block BT pages from an existing PST.
        /// </summary>
        public void Read()
        {
            this.Read(this.RootNbtBlockReference.Position, this.NbtRootPage);
            
            this.Read(this.RootBbtBlockReference.Position, this.BbtRootPage);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="page"></param>
        /// <param name="parentBTPage"></param>
        /// <param name="isRootPage"></param>
        /// <remarks>
        ///     In ANSI PST the root page is not an IIntermediateBTPage.
        /// </remarks>
        protected void AddSubPages(IBTPage page,IBTPage parentBTPage)
        {
            

            if (parentBTPage != null)
            {
                parentBTPage.SubPages.Add(page);
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="entries"></param>
        /// <remarks>
        ///     The _parentBTEntry is not set in a unit test scenario.
        /// </remarks>
        //protected void AddNodes(INbtEntry[] entries)
        protected void AddNodes(INBTPage nbtPage)
        {
            int entryIndex = 1;
            INbtEntry previousEntry = null;
            foreach (var entry in nbtPage.NbtEntries.Values.ToArray())
            {
                this._nodeDatabase.Nodes.Add(entry.Nid, entry);
                this._nodeDatabase.InvalidateNodesByIndex();
                this._nodeDatabase.SetBlockReferenceCountForNode(entry.BlockIdValue,entry.Nid);
                this._nodeNbtPageMap.Add(entry.Nid, nbtPage);
                if (previousEntry != null && previousEntry.Nid > entry.Nid)
                {
                    this._nodeDatabase.Validator.Results.AddError("NDB", "BtPagesManager",
                        string.Format("B-Tree keys not all increasing (entry {0} is 0x{1:X}, entry {2} is 0x{3:X})",
                            entryIndex, entry.Nid.Value, entryIndex - 1, previousEntry.Nid.Value));
                }

                entryIndex++;
                previousEntry = entry;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entries"></param>
        /// <remarks>
        ///     The _parentBTEntry is not set in a unit test scenario.
        /// </remarks>
        //protected void AddBlocks(IBBTEntry[] entries)
        protected void AddBlocks(IBbtPage bbtPage)
        {
            foreach (var entry in bbtPage.BbtEntries.Values)
            {
                this._nodeDatabase.Blocks.Add(entry.BlockReference.BlockIdValue, entry);
                this._blockBbtPageMap.Add(entry.BlockReference.BlockIdValue, bbtPage);
                //TODO It should not be necessary to fill it up here
                if (entry.BlockReference.IsInternal)
                {
                    var internalBlockType = this._nodeDatabase.GetInternalBlockType(entry);

                    if (internalBlockType.btype == 1)
                    {
                        if (internalBlockType.cLevel == 1)
                        {
                            this._nodeDatabase.LargeBlocks.XBlocks.Add(entry.BlockReference.BlockIdValue, this._nodeDatabase.GetXBlock(entry.BlockReference.BlockIdValue));
                        }
                        if (internalBlockType.cLevel == 2)
                        {
                            this._nodeDatabase.LargeBlocks.XxBlocks.Add(entry.BlockReference.BlockIdValue, this._nodeDatabase.GetXXBlock(entry.BlockReference.BlockIdValue));
                        }
                    }

                    if (internalBlockType.btype == 2)
                    {
                        if (internalBlockType.cLevel == 0)
                        {
                            this._nodeDatabase.SubNodeBlocks.SlBlocks.Add(entry.BlockReference.BlockIdValue, this._nodeDatabase.GetSLBlock(entry.BlockReference.BlockIdValue));
                        }

                        if (internalBlockType.cLevel == 1)
                        {
                            this._nodeDatabase.SubNodeBlocks.SiBlocks.Add(entry.BlockReference.BlockIdValue, this._nodeDatabase.GetSIBlock(entry.BlockReference.BlockIdValue));
                        }
                    }
                }
            }
        }

        /// <summary>
        ///     
        /// </summary>
        /// <param name="entry"></param>
        public void ChangeNode(INbtEntry entry)
        {
            if (!this._nodeNbtPageMap.ContainsKey(entry.Nid))
            {
                return;
            }
            var nbtPage = this._nodeNbtPageMap[entry.Nid];
            if (!this._changedNbtPages.ContainsKey(nbtPage.PageTrailer.BlockIdValue))
            {
                this._changedNbtPages.Add(nbtPage.PageTrailer.BlockIdValue, nbtPage);
            }

            this.ChangedPages.AddIfNotContains(nbtPage);
        }

        public void RemoveBlock(IBBTEntry oldBbtEntry)
        {
            if (!_blockBbtPageMap.ContainsKey(oldBbtEntry.BlockReference.BlockIdValue))
            {
                return;
            }
            var bbtPage = this._blockBbtPageMap[oldBbtEntry.BlockReference.BlockIdValue];

            bbtPage.BbtEntries.Remove(oldBbtEntry.BlockReference.BlockIdValue);
            bbtPage.NumberOfEntries = bbtPage.BbtEntries.Count;
            this._changedBbtPages.AddIfNotContains(bbtPage.PageTrailer.BlockIdValue, bbtPage);
            this.SetPageCrc(bbtPage);
            this.ChangedPages.AddIfNotContains(bbtPage);
        }

        /// <summary>
        ///     Removes node with the specified entry from its NBT page.
        /// </summary>
        /// <param name="entry"></param>
        public void RemoveNode(INbtEntry entry)
        {
            if (!this._nodeNbtPageMap.ContainsKey(entry.Nid))
            {
                return;
            }
            var nbtPage = this._nodeNbtPageMap[entry.Nid];
            nbtPage.NbtEntries.Remove(entry.Nid);
            nbtPage.NumberOfEntries = nbtPage.NbtEntries.Count;
            this._changedNbtPages.Add(nbtPage.PageTrailer.BlockIdValue, nbtPage);
            
            this.ChangedPages.AddIfNotContains(nbtPage);
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     Remove BBTEntry from BBTPage. Set Changed to True.
        ///     Remove the page BID and IB.
        ///     Check intermediate page entries.
        /// </remarks>
        //public void ReplaceBlock(IBBTEntry oldBbtEntry, IBBTEntry newBbtEntry)
        //{
        //    if (!this._blockBbtPageMap.ContainsKey(oldBbtEntry.BlockReference.BlockIdValue))
        //    {
        //        return;
        //    }
        //    //Find the BBT Page
        //    var bbtPage = this._blockBbtPageMap[oldBbtEntry.BlockReference.BlockIdValue];

        //    bbtPage.BbtEntries.Remove(oldBbtEntry.BlockReference.BlockIdValue);
        //    bbtPage.BbtEntries.Add(newBbtEntry.BlockReference.BlockIdValue, newBbtEntry);

        //    this._blockBbtPageMap.Add(newBbtEntry.BlockReference.BlockIdValue, bbtPage);
        //    this._changedBbtPages.AddIfNotContains(bbtPage.PageTrailer.BlockIdValue, bbtPage);
        //    this.ChangedPages.AddIfNotContains(bbtPage);
            
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="position">Absolute file position in the stream.</param>
        /// <remarks>
        ///     The page type to be created is determined by the cLevel and pageTrailer.ptype.
        /// </remarks>
        public void Read(long position, IIntermediateBTPage parentBtPage)
        {
            bool isRootPage = parentBtPage == null;

            //Read the trailer first
            this._stream.Position = position + this._nodeDatabase.NdbConfiguration.BTPagePageTrailerOffset;

            var pageTrailer = this._nodeDatabase.CreatePageTrailer();
            pageTrailer.Read(this._nodeDatabase.StreamReader);

            this._stream.Position = position + this._nodeDatabase.NdbConfiguration.BTPageEntriesEndOffset + this._nodeDatabase.NdbConfiguration.BTPageCLevelOffset;
            //Need to read the cLevel to determine what page type to create.
            byte level = (byte)this._stream.ReadByte();
            this._stream.Position = position;

            
            if (level == 0) //Leaf Page
            {
                if (pageTrailer.PageType == PageType.ptypeNBT)
                {
                    var nbtPage = this._nodeDatabase.CreateNbtPage();
                    nbtPage.Read(this._nodeDatabase.StreamReader);                   
                    this.AddNodes(nbtPage);
                    this.AddSubPages(nbtPage, parentBtPage);
                    this.BidBtPageMap.Add(pageTrailer.BlockIdValue, nbtPage);
                    this.PositionBtPageMap.Add(position, nbtPage);
                    this._bidToNbtPage.Add(pageTrailer.BlockIdValue, nbtPage);
                }
                else if (pageTrailer.PageType == PageType.ptypeBBT)
                {
                    var bbtPage = this._nodeDatabase.CreateBbtPage();
                    bbtPage.Read(this._nodeDatabase.StreamReader);
                    this.AddBlocks(bbtPage);
                    this.AddSubPages(bbtPage, parentBtPage);
                    this.BidBtPageMap.Add(pageTrailer.BlockIdValue, bbtPage);
                    this.PositionBtPageMap.Add(position, bbtPage);
                    this._bidToBBtPage.Add(pageTrailer.BlockIdValue, bbtPage);
                }
            }
            else //Intermediate page
            {
                var btPage = this._nodeDatabase.CreateIntermediateBtPage();
                btPage.Read(this._nodeDatabase.StreamReader);
                this.BidBtPageMap.Add(pageTrailer.BlockIdValue, btPage);
                this.PositionBtPageMap.Add(position, btPage);
                this._bidToBtPage.Add(pageTrailer.BlockIdValue, btPage);
                this.AddSubPages(btPage,parentBtPage);

                if (isRootPage)
                {
                    if (pageTrailer.PageType == PageType.ptypeNBT)
                    {
                        this.NbtRootPage = btPage;
                        this._nodeIntermediatePageTree.Add(new TreeNode<IIntermediateBTPage>(btPage));
                    }
                    if (pageTrailer.PageType == PageType.ptypeBBT)
                    {
                        this.BbtRootPage = btPage;
                        this._blockIntermediatePageTree.Add(new TreeNode<IIntermediateBTPage>(btPage));
                    }

                }
                //this._parentBTPage = btPage;
                foreach (var entry in btPage.BtEntries.Values)
                {
                    //if (level == 1)
                    //{
                        if (pageTrailer.PageType == PageType.ptypeNBT)
                        {
                            this._nodePageBidsToIntermediatePageMap.Add(entry.BlockReference.BlockIdValue, btPage);
                            var parentNode =
                                this._nodeIntermediatePageTree.GetNodesByValue(parentBtPage).FirstOrDefault();
                            if (parentNode != null)
                            {
                                parentNode.Add(new TreeNode<IIntermediateBTPage>(btPage));
                            }
                        }
                        if (pageTrailer.PageType == PageType.ptypeBBT)
                        {
                            this._blockPageBidsToIntermediatePageMap.Add(entry.BlockReference.BlockIdValue, btPage);
                            var parentNode =
                                this._blockIntermediatePageTree.GetNodesByValue(parentBtPage).FirstOrDefault();
                            if (parentNode != null)
                            {
                                parentNode.Add(new TreeNode<IIntermediateBTPage>(btPage));
                            }
                        }
                    //}
                    this._parentBTEntry = entry;
                    this.Read(entry.BlockReference.Position, btPage);
                }
            }

        }

        /// <summary>
        ///     Adds entries to a BT Page and sets the block trailer including CRC.
        /// </summary>
        /// <param name="btPage"></param>
        /// <param name="btEntryList"></param>
        /// <param name="blockReference"></param>
        /// <param name="level"></param>
        /// <param name="pageType"></param>
        internal void SetPageEntriesTrailer(IIntermediateBTPage btPage, List<IBtEntry> btEntryList, IBlockReference blockReference, byte level, PageType pageType)
        {
            btPage.AddEntries(btEntryList.ToArray());
            btPage.NumberOfEntries = Convert.ToByte(btEntryList.Count);
            btPage.EntrySize = this._nodeDatabase.NdbConfiguration.BTEntrySize;
            btPage.MaximumNumberOfEntries = this._nodeDatabase.NdbConfiguration.MaximumNumberOfBtEntries;
            btPage.Level = level;

            btPage.PageTrailer.PageType = pageType;

            this.SetPageBlockReference(btPage,blockReference);
        }

        internal void SetPageBlockReference(IBTPage page, IBlockReference blockReference)
        {
            page.PageTrailer.BlockIdValue = blockReference.BlockIdValue;
            page.PageTrailer.Signature = BlockSignature.ComputeSignature(blockReference.BlockIdValue, blockReference.Position);
        }

        /// <summary>
        ///     Calculates and sets the CRC of the specified page.
        /// </summary>
        /// <param name="page"></param>
        internal void SetPageCrc(IBTPage page)
        {
            using (var stream = new MemoryStream())
            {
                
                page.WritePage(new BinaryWriter(stream));
                page.PageTrailer.Crc = Convert.ToInt64(Crc32.Compute(stream.ToArray()));
            }
        }

        /// <summary>
        ///     Write node and block BT pages to the PST file.
        /// </summary>
        public void Write()
        {
            //TODO It should be enough to iterate changed pages flat list
            this.WriteChangedPageAndSubPages(this.NbtRootPage, this.RootNbtBlockReference);
            this.WriteChangedPageAndSubPages(this.BbtRootPage, this.RootBbtBlockReference);
        }

       
        private void WriteChangedPageAndSubPages(IBTPage page, IBlockReference blockReference)
        {
            if (this.ChangedPages.Contains(page))
            {
                this.WritePage(page,blockReference);
            }
            

            if (page is IIntermediateBTPage)
            {
                this.WriteChangedBTPageSubPages((IIntermediateBTPage)page);
            }
        }

        private void WritePage(IBTPage page, IBlockReference blockReference)
        {
            this.SetPageCrc(page); //TODO Temporary could set elsewhere
            long startBoundary = blockReference.Position;
            long endBoundary = startBoundary + this._nodeDatabase.NdbConfiguration.PageSize;
            var pageStream = new BoundStream(
                this._stream,
                startBoundary,
                endBoundary,
                false);

            var writer = new BinaryWriter(pageStream);

            page.Write(writer);
        }

        private void WriteChangedBTPageSubPages(IIntermediateBTPage page)
        {
            foreach (var entry in page.BtEntries.Values)
            {
                var subPage = page.SubPages.First(x => x.PageTrailer.BlockIdValue == entry.BlockReference.BlockIdValue);
                this.WriteChangedPageAndSubPages(subPage, entry.BlockReference);
            }
        }

        
    }
}
