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

        private List<IBTPage> _changedPages;

        /// <summary>
        ///     Stores the positions of the B-tree pages allocated by this manager, to be able to free them when the
        ///     trees are built again.
        /// </summary>
        private readonly HashSet<long> _allocatedPagePositions = new HashSet<long>();

        /// <summary>
        ///     Gets or sets whether the reference counts of the block entries are already final, and must not be
        ///     increased by the node references when the BBT pages are built.
        /// </summary>
        private bool _referenceCountsAreFinal;

        /// <summary>
        ///     Gets or sets whether the reference counts of the block entries are taken as they are when the pages are
        ///     built: set for an exact clone, whose entries have the counts of the source.
        /// </summary>
        internal bool KeepStoredReferenceCounts { get; set; }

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
        ///     Builds the B-tree pages for all the nodes and blocks of the node database.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         The node database is the source of truth: the pages are built from its nodes and blocks every time.
        ///         For a file that was read, or written before, the old pages are freed first and the reference counts
        ///         of the blocks are calculated again from the references that exist. Patching the pages that were read
        ///         (adding entries to the last page, replacing the entry of a page in its parent) cannot keep up with
        ///         the changes of a session: a changed key, a page that overflows, a tree that needs another level.
        ///     </para>
        /// </remarks>
        internal bool HasPages
        {
            get { return this._blockBbtPageMap.Count != 0 || this._nodeNbtPageMap.Count != 0; }
        }

        internal void BuildBTPages()
        {
            if (this.HasPages)
            {
                this.RebuildAllPages();
                return;
            }

            this.BuildBlockBtPages();
            this.BuildNodeBtPages();
        }

        /// <summary>
        ///     Frees the existing B-tree pages and builds all of them again.
        /// </summary>
        private void RebuildAllPages()
        {
            foreach (long position in this._positionBTPageMap.Keys.Union(this._allocatedPagePositions).ToArray())
            {
                this._allocator.FreePage(position);
            }

            this._allocatedPagePositions.Clear();
            this._positionBTPageMap.Clear();
            this._bidBTPageMap.Clear();
            this._nodeNbtPageMap.Clear();
            this._blockBbtPageMap.Clear();
            this._nodePageBidsToIntermediatePageMap.Clear();
            this._blockPageBidsToIntermediatePageMap.Clear();
            this._bidToNbtPage.Clear();
            this._bidToBBtPage.Clear();
            this._bidToBtPage.Clear();
            this._nodeIntermediatePageTree = new Tree<IIntermediateBTPage>();
            this._blockIntermediatePageTree = new Tree<IIntermediateBTPage>();
            this._changedPages.Clear();
            this.NbtRootPage = null;
            this.BbtRootPage = null;

            this._nodeDatabase.ReconcileBlockReferenceCounts();

            this._referenceCountsAreFinal = true;
            try
            {
                this.BuildBlockBtPages();
                this.BuildNodeBtPages();
            }
            finally
            {
                this._referenceCountsAreFinal = false;
            }
        }

        /// <summary>
        ///     Allocates a page for the B-tree and remembers its position.
        /// </summary>
        private IBlockReference AllocatePageReference()
        {
            var reference = this._nodeDatabase.CreateAndAllocatePage();
            this._allocatedPagePositions.Add(reference.Position);
            return reference;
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
                foreach (var nbtPageBatch in this.BuildNbtPages().GroupEveryShrinkLast(this._nodeDatabase.NdbConfiguration.MaximumNumberOfBtEntries))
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
                foreach (var bbtPageBatch in this.BuildBbtPages().GroupEveryShrinkLast(this._nodeDatabase.NdbConfiguration.MaximumNumberOfBtEntries))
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

            IBlockReference blockReference = this.AllocatePageReference();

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
            var pageReference = this.AllocatePageReference();
            var btEntry = this._nodeDatabase.CreateBtEntry();
            btEntry.Key = btKey;
            btEntry.BlockReference.From(pageReference);
            page.PageTrailer.BlockIdValue = btEntry.BlockReference.BlockIdValue;
            page.PageTrailer.Signature = BlockSignature.ComputeSignature(page.PageTrailer.BlockIdValue, btEntry.BlockReference.Position);

            return btEntry;
        }

        private IBlockReference AllocateAndAssignBlockReference(IBTPage page)
        {
            var pageReference = this.AllocatePageReference();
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

            IBlockReference blockReference = this.AllocatePageReference();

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

            if (!this._referenceCountsAreFinal && !this.KeepStoredReferenceCounts)
            {
                this._nodeDatabase.SetBBtEntryReferenceCounts(this._nodeDatabase.Blocks.Values);
            }

            // The keys of a B-tree page are in ascending order.
            var blockEntries = this._nodeDatabase.Blocks.Values.OrderBy(x => x.BlockReference.BlockIdValue);
            foreach (var bbtPageEntries in blockEntries.GroupEveryShrinkLastAsArrays(cEntMax))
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

                IBlockReference blockReference = this.AllocatePageReference();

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

        /// <summary>
        ///     Gets the level of the root page for a tree with the specified number of nodes; 0 when a single level 1
        ///     page is the root.
        /// </summary>
        internal static int CalculateRequiredBTPageLevelsForNodes(int nodeCount, NdbConfiguration ndbConfiguration)
        {
            return CalculateRequiredBTPageLevels(
                CeilingDivide(nodeCount, ndbConfiguration.MaximumNumberOfNbtEntries),
                ndbConfiguration);
        }

        /// <summary>
        ///     Gets the level of the root page for a tree with the specified number of blocks; 0 when a single level 1
        ///     page is the root.
        /// </summary>
        internal static int CalculateRequiredBTPageLevelsForBlocks(int blockCount, NdbConfiguration ndbConfiguration)
        {
            return CalculateRequiredBTPageLevels(
                CeilingDivide(blockCount, ndbConfiguration.MaximumNumberOfBbtEntries),
                ndbConfiguration);
        }

        /// <summary>
        ///     Gets the level of the root page above the specified number of leaf pages.
        /// </summary>
        /// <remarks>
        ///     The pages above the leaves are built by grouping the pages of the level below
        ///     <see cref="NdbConfiguration.MaximumNumberOfBtEntries"/> at a time, until a single page remains. Level 1
        ///     is the level directly above the leaves. A tree whose leaves fit into one level 1 page has that page as
        ///     its root, which this method reports as 0.
        /// </remarks>
        private static int CalculateRequiredBTPageLevels(int numberOfLeafPages, NdbConfiguration ndbConfiguration)
        {
            int maximumEntries = ndbConfiguration.MaximumNumberOfBtEntries;
            if (numberOfLeafPages <= maximumEntries)
            {
                return 0;
            }

            int pages = CeilingDivide(numberOfLeafPages, maximumEntries);
            int level = 1;
            while (pages > 1)
            {
                pages = CeilingDivide(pages, maximumEntries);
                level++;
            }

            return level;
        }

        private static int CeilingDivide(int dividend, int divisor)
        {
            return (dividend + divisor - 1) / divisor;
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
        ///     Adds the node entries from a B-tree page to the node database.
        /// </summary>
        /// <param name="nbtPage">The NBT page whose entries are added.</param>
        /// <remarks>
        ///     The parent B-tree entry is not set in unit-test scenarios.
        /// </remarks>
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
        ///     Adds the block entries from a B-tree page to the block index.
        /// </summary>
        /// <param name="bbtPage">The BBT page whose entries are added.</param>
        /// <remarks>
        ///     The parent B-tree entry is not set in unit-test scenarios.
        /// </remarks>
        protected void AddBlocks(IBbtPage bbtPage)
        {
            foreach (var entry in bbtPage.BbtEntries.Values)
            {
                this._nodeDatabase.Blocks.Add(entry.BlockReference.BlockIdValue, entry);
                this._blockBbtPageMap.Add(entry.BlockReference.BlockIdValue, bbtPage);
                // The internal block (X, XX, SL, SI) is parsed when the lists of them are first needed, not here: a damaged
                // one must not fail the whole file.
                if (entry.BlockReference.IsInternal)
                {
                    this._nodeDatabase.RegisterInternalBlockForLoading(entry);
                }
            }
        }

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
        /// <param name="parentBtPage">The parent bt page used by the operation.</param>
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
