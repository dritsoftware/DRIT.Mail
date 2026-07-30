using System;
using DRIT.Mail.Pst.Algorithms;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.NDBLayer.DataStructures;
using DRIT.Mail.Pst.NDBLayer.Pages;
using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
using DRIT.Mail.Pst.PhysicalLayout.Header;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    
    internal class NdbLayerPstCloner : IPstCloner
    {
        private AbstractPstFile _sourceFile;

        private AbstractPstFile _destinationFile;

        private PstCloneOptions _options;

        public NdbLayerPstCloner(AbstractPstFile sourceFile, AbstractPstFile destinationFile, PstCloneOptions options)
        {
            _sourceFile = sourceFile;
            _destinationFile = destinationFile;
            _options = options;
        }

        public void Clone()
        {
            foreach (var nodeIdValue in _sourceFile.NodeDatabase.Nodes.Keys)
            {
                var nodeID = new NodeID() {Value = Convert.ToUInt32(nodeIdValue)};
                var destinationNode = _destinationFile.NodeDatabase.AddNode(nodeID);
                var sourceNode = _sourceFile.NodeDatabase.GetNode(nodeID).Value;
                if (sourceNode.BlockIdValue != 0)
                {
                    destinationNode.NbtEntry.ParentNid = sourceNode.NbtEntry.ParentNid;

                    var bbtEntry = _sourceFile.NodeDatabase.GetBlockEntryByBID(sourceNode.BlockIdValue).Value;
                    var data = _sourceFile.NodeDatabase.GetBlockData(sourceNode);

                    if (_options.CloneBlockIdsAndPositions)
                    {
                        _destinationFile.NodeDatabase.SetNodeData(destinationNode, data,
                            bbtEntry.BlockReference.BlockIdValue, bbtEntry.BlockReference.Position);
                    }
                    else
                    {
                        _destinationFile.NodeDatabase.SetNodeData(destinationNode, data);
                    }
                }

            }

            if (_options.CloneBTPages)
            {
                CloneBTPages();
                //this.ManualBuildBtPages();
            }

            CloneHeader();

        }

        private void CloneHeader()
        {
            // Use IHeader interface so this method works for Unicode, ANSI, and
            // Unicode4k formats without casting to a concrete header type.
            _destinationFile.Header.NextBlockId = _sourceFile.Header.NextBlockId;

            if (_options != null && _options.CloneBTPages)
            {
                long maxPageBid = 0;
                foreach (var page in _destinationFile.NodeDatabase.BtPagesManager.ChangedPages)
                {
                    long bid = page.PageTrailer.BlockIdValue;
                    if (bid > maxPageBid)
                        maxPageBid = bid;
                }
                _destinationFile.Header.NextPageId = maxPageBid + 1;
            }
            // When CloneBTPages == false, the destination manages NextPageId correctly
            // via CreateAndAllocatePage() — do not override it here.
        }

        /// <summary>
        /// 
        /// </summary>
        private void CloneBTPages()
        {

            _destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference =
                _sourceFile.NodeDatabase.BtPagesManager.RootNbtBlockReference;

            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage =
                _destinationFile.NodeDatabase.CreateIntermediateBtPage();

            Clone(_sourceFile.NodeDatabase.BtPagesManager.NbtRootPage,
                _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage);

            _destinationFile.Allocator.AllocatePage(
                _destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference.Position);


            _destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference =
                _sourceFile.NodeDatabase.BtPagesManager.RootBbtBlockReference;


            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage =
                _destinationFile.NodeDatabase.CreateIntermediateBtPage();


            Clone(_sourceFile.NodeDatabase.BtPagesManager.BbtRootPage,
                _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage);



            _destinationFile.Allocator.AllocatePage(
                _destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference.Position);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        /// <remarks>
        ///     In case of Outlook generated PSTs, the entries could have a dwPadding of non zero.
        ///     These values have to be cloned as well, in order to get a proper CRC value.
        /// </remarks>
        private void CloneBtPage(IBTPage source, IBTPage destination)
        {
            destination.NumberOfEntries = source.NumberOfEntries;
            destination.MaximumNumberOfEntries = source.MaximumNumberOfEntries;
            destination.EntrySize = source.EntrySize;
            destination.Level = source.Level;

            destination.PageTrailer.PageType = source.PageTrailer.PageType;
            destination.PageTrailer.BlockIdValue = source.PageTrailer.BlockIdValue;
            
            destination.PageTrailer.Signature = source.PageTrailer.Signature;


            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(destination);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="destination"></param>
        private void Clone(IIntermediateBTPage source, IIntermediateBTPage destination)
        {
            CloneBtPage(source, destination);

            foreach (var entry in source.BtEntries.Values)
            {
                destination.BtEntries.Add(entry.BlockReference.BlockIdValue,entry);
                _destinationFile.Allocator.AllocatePage(entry.BlockReference.Position);
            }
            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(destination);
            

            foreach (var sourceSubPage in source.SubPages)
            {
                if (sourceSubPage is IIntermediateBTPage)
                {
                    var destinationSubPage = _destinationFile.NodeDatabase.CreateIntermediateBtPage();
                    Clone(sourceSubPage as IIntermediateBTPage, destinationSubPage);
                    destination.SubPages.Add(destinationSubPage);
                }
                if (sourceSubPage is INBTPage)
                {
                    var destinationSubPage = _destinationFile.NodeDatabase.CreateNbtPage();
                    Clone(sourceSubPage as INBTPage, destinationSubPage);
                    destination.SubPages.Add(destinationSubPage);
                }
                if (sourceSubPage is IBbtPage)
                {
                    var destinationSubPage = _destinationFile.NodeDatabase.CreateBbtPage();
                    Clone(sourceSubPage as IBbtPage, destinationSubPage);
                    destination.SubPages.Add(destinationSubPage);
                }

            }
        }

        private void Clone(IBbtPage source, IBbtPage destination)
        {
            CloneBtPage(source, destination);

            foreach (var entry in source.BbtEntries.Values)
            {
                destination.BbtEntries.Add(entry.BlockReference.BlockIdValue,entry);
            }

            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(destination);
        }

        private void Clone(INBTPage source, INBTPage destination)
        {
            CloneBtPage(source, destination);

            foreach (var entry in source.NbtEntries.Values)
            {
                destination.NbtEntries.Add(entry.Nid,entry);
            }

            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(destination);
        }

        private void ManualBuildBtPages()
        {
            //Original
            //this._destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference = new UnicodeBlockReference(0x146, 32256);
            //this._destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference = new UnicodeBlockReference(0x14C, 28672);

            //Changed Page BID
            //this._destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference = new UnicodeBlockReference(0x123, 32256);
            //this._destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference = new UnicodeBlockReference(0x11E, 28672);

            //Changed Position
            //this._destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference = new UnicodeBlockReference(0x146, 40128);
            //this._destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference = new UnicodeBlockReference(0x14C, 37568);

            _destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference = new UnicodeBlockReference(0x123, 39936);
            _destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference = new UnicodeBlockReference(0x11E, 28672);

            _destinationFile.Allocator.AllocatePage(_destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference.Position);
            _destinationFile.Allocator.AllocatePage(_destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference.Position);

            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage = _destinationFile.NodeDatabase.CreateIntermediateBtPage();

            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.NumberOfEntries = 4;
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.MaximumNumberOfEntries = 20;
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.EntrySize = 24;
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.Level = 1;

            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.PageTrailer.PageType = PageType.ptypeNBT;
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.PageTrailer.BlockIdValue = _destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference.BlockIdValue;
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.PageTrailer.Signature = BlockSignature.ComputeSignature(_destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.PageTrailer.BlockIdValue, _destinationFile.NodeDatabase.BtPagesManager.RootNbtBlockReference.Position);


            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage = _destinationFile.NodeDatabase.CreateIntermediateBtPage();
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.NumberOfEntries = 2;
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.MaximumNumberOfEntries = 20;
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.EntrySize = 24;
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.Level = 1;

            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.PageTrailer.PageType = PageType.ptypeBBT;
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.PageTrailer.BlockIdValue = _destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference.BlockIdValue;
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.PageTrailer.Signature = BlockSignature.ComputeSignature(_destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.PageTrailer.BlockIdValue, _destinationFile.NodeDatabase.BtPagesManager.RootBbtBlockReference.Position); ;

            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(_destinationFile.NodeDatabase.BtPagesManager.NbtRootPage);
            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(_destinationFile.NodeDatabase.BtPagesManager.BbtRootPage);


            ManualBuildNbtPages();
            ManualBuildBbtPages();

            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(_destinationFile.NodeDatabase.BtPagesManager.NbtRootPage);
            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(_destinationFile.NodeDatabase.BtPagesManager.BbtRootPage);
        }

        private void ManualBuildNbtPages()
        {
            var page1 = _destinationFile.NodeDatabase.CreateNbtPage();
            page1.NumberOfEntries = 15;
            page1.MaximumNumberOfEntries = 15;
            page1.EntrySize = 32;
            page1.Level = 0;

            page1.PageTrailer.PageType = PageType.ptypeNBT;
            //page1.PageTrailer.BlockIdValue = 0x145;
            page1.PageTrailer.BlockIdValue = 0x11F;
            var page1Entry = _destinationFile.NodeDatabase.CreateBtEntry();
            page1Entry.Key = 0x21;
            page1Entry.BlockReference.BlockIdValue = page1.PageTrailer.BlockIdValue;
            page1Entry.BlockReference.Position = 29696;
            //page1Entry.BlockReference.Position = 38080;
            page1.PageTrailer.Signature = BlockSignature.ComputeSignature(page1.PageTrailer.BlockIdValue, page1Entry.BlockReference.Position);

            page1.NbtEntries.Add(0x21, _destinationFile.NodeDatabase.Nodes[0x21]);
            page1.NbtEntries.Add(0x61, _destinationFile.NodeDatabase.Nodes[0x61]);
            page1.NbtEntries.Add(0x122, _destinationFile.NodeDatabase.Nodes[0x122]);
            page1.NbtEntries.Add(0x12D, _destinationFile.NodeDatabase.Nodes[0x12D]);
            page1.NbtEntries.Add(0x12E, _destinationFile.NodeDatabase.Nodes[0x12E]);
            page1.NbtEntries.Add(0x12F, _destinationFile.NodeDatabase.Nodes[0x12F]);
            page1.NbtEntries.Add(0x1E1, _destinationFile.NodeDatabase.Nodes[0x1E1]);
            page1.NbtEntries.Add(0x201, _destinationFile.NodeDatabase.Nodes[0x201]);
            page1.NbtEntries.Add(0x261, _destinationFile.NodeDatabase.Nodes[0x261]);
            page1.NbtEntries.Add(0x281, _destinationFile.NodeDatabase.Nodes[0x281]);
            page1.NbtEntries.Add(0x2A1, _destinationFile.NodeDatabase.Nodes[0x2A1]);
            page1.NbtEntries.Add(0x321, _destinationFile.NodeDatabase.Nodes[0x321]);
            page1.NbtEntries.Add(0x60D, _destinationFile.NodeDatabase.Nodes[0x60D]);
            page1.NbtEntries.Add(0x60E, _destinationFile.NodeDatabase.Nodes[0x60E]);
            page1.NbtEntries.Add(0x60F, _destinationFile.NodeDatabase.Nodes[0x60F]);

            var page2 = _destinationFile.NodeDatabase.CreateNbtPage();
            page2.NumberOfEntries = 15;
            page2.MaximumNumberOfEntries = 15;
            page2.EntrySize = 32;
            page2.Level = 0;

            page2.PageTrailer.PageType = PageType.ptypeNBT;
            //page2.PageTrailer.BlockIdValue = 0x8D;
            page2.PageTrailer.BlockIdValue = 0x120;

            var page2Entry = _destinationFile.NodeDatabase.CreateBtEntry();
            //page2Entry.Key = 0x60F;
            page2Entry.Key = 0x610;
            page2Entry.BlockReference.BlockIdValue = page2.PageTrailer.BlockIdValue;
            
            page2Entry.BlockReference.Position = 33280;
            //page2Entry.BlockReference.Position = 38592;
            page2.PageTrailer.Signature = BlockSignature.ComputeSignature(page2.PageTrailer.BlockIdValue, page2Entry.BlockReference.Position);

            page2.NbtEntries.Add(0x610, _destinationFile.NodeDatabase.Nodes[0x610]);
            page2.NbtEntries.Add(0x62B, _destinationFile.NodeDatabase.Nodes[0x62B]);
            page2.NbtEntries.Add(0x64C, _destinationFile.NodeDatabase.Nodes[0x64C]);
            page2.NbtEntries.Add(0x671, _destinationFile.NodeDatabase.Nodes[0x671]);
            page2.NbtEntries.Add(0x692, _destinationFile.NodeDatabase.Nodes[0x692]);
            page2.NbtEntries.Add(0x6B6, _destinationFile.NodeDatabase.Nodes[0x6B6]);
            page2.NbtEntries.Add(0x6D7, _destinationFile.NodeDatabase.Nodes[0x6D7]);
            page2.NbtEntries.Add(0x6F8, _destinationFile.NodeDatabase.Nodes[0x6F8]);
            page2.NbtEntries.Add(0xC01, _destinationFile.NodeDatabase.Nodes[0xC01]);
            page2.NbtEntries.Add(0xE01, _destinationFile.NodeDatabase.Nodes[0xE01]);
            page2.NbtEntries.Add(0xE41, _destinationFile.NodeDatabase.Nodes[0xE41]);
            page2.NbtEntries.Add(0x2223, _destinationFile.NodeDatabase.Nodes[0x2223]);
            page2.NbtEntries.Add(0x2226, _destinationFile.NodeDatabase.Nodes[0x2226]);
            page2.NbtEntries.Add(0x2227, _destinationFile.NodeDatabase.Nodes[0x2227]);
            page2.NbtEntries.Add(0x2230, _destinationFile.NodeDatabase.Nodes[0x2230]);

            var page3 = _destinationFile.NodeDatabase.CreateNbtPage();
            page3.NumberOfEntries = 15;
            page3.MaximumNumberOfEntries = 15;
            page3.EntrySize = 32;
            page3.Level = 0;

            page3.PageTrailer.PageType = PageType.ptypeNBT;
            //page3.PageTrailer.BlockIdValue = 0xAA;
            page3.PageTrailer.BlockIdValue = 0x121;

            var page3Entry = _destinationFile.NodeDatabase.CreateBtEntry();
            //page3Entry.Key = 0x2226;
            page3Entry.Key = (uint)SpecialInternalNid.NID_IPM_SUBTREE;
            page3Entry.BlockReference.BlockIdValue = page3.PageTrailer.BlockIdValue;
            
            page3Entry.BlockReference.Position = 36864;
            //page3Entry.BlockReference.Position = 39104;
            page3.PageTrailer.Signature = BlockSignature.ComputeSignature(page3.PageTrailer.BlockIdValue, page3Entry.BlockReference.Position);

            page3.NbtEntries.Add((uint)SpecialInternalNid.NID_IPM_SUBTREE, _destinationFile.NodeDatabase.Nodes[(uint)SpecialInternalNid.NID_IPM_SUBTREE]);
            page3.NbtEntries.Add(0x802D, _destinationFile.NodeDatabase.Nodes[0x802D]);
            page3.NbtEntries.Add(0x802E, _destinationFile.NodeDatabase.Nodes[0x802E]);
            page3.NbtEntries.Add(0x802F, _destinationFile.NodeDatabase.Nodes[0x802F]);
            page3.NbtEntries.Add((uint)SpecialInternalNid.NID_FINDER, _destinationFile.NodeDatabase.Nodes[(uint)SpecialInternalNid.NID_FINDER]);
            page3.NbtEntries.Add(0x804D, _destinationFile.NodeDatabase.Nodes[0x804D]);
            page3.NbtEntries.Add(0x804E, _destinationFile.NodeDatabase.Nodes[0x804E]);
            page3.NbtEntries.Add(0x804F, _destinationFile.NodeDatabase.Nodes[0x804F]);
            page3.NbtEntries.Add((uint)SpecialInternalNid.NID_IPM_WASTEBASKET, _destinationFile.NodeDatabase.Nodes[(uint)SpecialInternalNid.NID_IPM_WASTEBASKET]);
            page3.NbtEntries.Add(0x806D, _destinationFile.NodeDatabase.Nodes[0x806D]);
            page3.NbtEntries.Add(0x806E, _destinationFile.NodeDatabase.Nodes[0x806E]);
            page3.NbtEntries.Add(0x806F, _destinationFile.NodeDatabase.Nodes[0x806F]);
            page3.NbtEntries.Add(0x8082, _destinationFile.NodeDatabase.Nodes[0x8082]);
            page3.NbtEntries.Add(0x808D, _destinationFile.NodeDatabase.Nodes[0x808D]);
            page3.NbtEntries.Add(0x808E, _destinationFile.NodeDatabase.Nodes[0x808E]);

            var page4 = _destinationFile.NodeDatabase.CreateNbtPage();
            page4.NumberOfEntries = 1;
            page4.MaximumNumberOfEntries = 15;
            page4.EntrySize = 32;
            page4.Level = 0;

            page4.PageTrailer.PageType = PageType.ptypeNBT;
            //page4.PageTrailer.BlockIdValue = 0xBC;
            page4.PageTrailer.BlockIdValue = 0x122;

            var page4Entry = _destinationFile.NodeDatabase.CreateBtEntry();
            //page4Entry.Key = 0x806F;
            page4Entry.Key = 0x808F;
            page4Entry.BlockReference.BlockIdValue = page4.PageTrailer.BlockIdValue;
           
            page4Entry.BlockReference.Position = 34304;
            //page4Entry.BlockReference.Position = 39616;
            page4.PageTrailer.Signature = BlockSignature.ComputeSignature(page4.PageTrailer.BlockIdValue, page4Entry.BlockReference.Position);

            page4.NbtEntries.Add(0x808F, _destinationFile.NodeDatabase.Nodes[0x808F]);

            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(page1);
            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(page2);
            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(page3);
            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(page4);

            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.SubPages.Add(page1);
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.SubPages.Add(page2);
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.SubPages.Add(page3);
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.SubPages.Add(page4);

            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.BtEntries.Add(page1Entry.BlockReference.BlockIdValue, page1Entry);
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.BtEntries.Add(page2Entry.BlockReference.BlockIdValue, page2Entry);
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.BtEntries.Add(page3Entry.BlockReference.BlockIdValue, page3Entry);
            _destinationFile.NodeDatabase.BtPagesManager.NbtRootPage.BtEntries.Add(page4Entry.BlockReference.BlockIdValue, page4Entry);

            _destinationFile.Allocator.AllocatePage(page1Entry.BlockReference.Position);
            _destinationFile.Allocator.AllocatePage(page2Entry.BlockReference.Position);
            _destinationFile.Allocator.AllocatePage(page3Entry.BlockReference.Position);
            _destinationFile.Allocator.AllocatePage(page4Entry.BlockReference.Position);

            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(page1);
            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(page2);
            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(page3);
            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(page4);
        }

        private void ManualBuildBbtPages()
        {
            var page1 = _destinationFile.NodeDatabase.CreateBbtPage();
            page1.NumberOfEntries = 15;
            page1.MaximumNumberOfEntries = 20;
            page1.EntrySize = 24;
            page1.Level = 0;

            page1.PageTrailer.PageType = PageType.ptypeBBT;
            //page1.PageTrailer.BlockIdValue = 0xC9;
            page1.PageTrailer.BlockIdValue = 0x11C;

            var page1Entry = _destinationFile.NodeDatabase.CreateBtEntry();
            page1Entry.Key = 0x4;
            page1Entry.BlockReference.BlockIdValue = page1.PageTrailer.BlockIdValue;
            page1Entry.BlockReference.Position = 31232;
            //page1Entry.BlockReference.Position = 36544;
            page1.PageTrailer.Signature = BlockSignature.ComputeSignature(page1.PageTrailer.BlockIdValue, page1Entry.BlockReference.Position);

            _destinationFile.NodeDatabase.Blocks[0x4].ReferenceCount = 5;
            _destinationFile.NodeDatabase.Blocks[0x8].ReferenceCount = 6;
            _destinationFile.NodeDatabase.Blocks[0xC].ReferenceCount = 7;
            _destinationFile.NodeDatabase.Blocks[0x10].ReferenceCount = 3;
            _destinationFile.NodeDatabase.Blocks[0x14].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x18].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x1C].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x24].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x28].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x2C].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x30].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x48].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x50].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x64].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x68].ReferenceCount = 2;

            page1.BbtEntries.Add(0x4, _destinationFile.NodeDatabase.Blocks[0x4]);
            page1.BbtEntries.Add(0x8, _destinationFile.NodeDatabase.Blocks[0x8]);
            page1.BbtEntries.Add(0xC, _destinationFile.NodeDatabase.Blocks[0xC]);
            page1.BbtEntries.Add(0x10, _destinationFile.NodeDatabase.Blocks[0x10]);
            page1.BbtEntries.Add(0x14, _destinationFile.NodeDatabase.Blocks[0x14]);
            page1.BbtEntries.Add(0x18, _destinationFile.NodeDatabase.Blocks[0x18]);
            page1.BbtEntries.Add(0x1C, _destinationFile.NodeDatabase.Blocks[0x1C]);
            page1.BbtEntries.Add(0x24, _destinationFile.NodeDatabase.Blocks[0x24]);
            page1.BbtEntries.Add(0x28, _destinationFile.NodeDatabase.Blocks[0x28]);
            page1.BbtEntries.Add(0x2C, _destinationFile.NodeDatabase.Blocks[0x2C]);
            page1.BbtEntries.Add(0x30, _destinationFile.NodeDatabase.Blocks[0x30]);
            page1.BbtEntries.Add(0x48, _destinationFile.NodeDatabase.Blocks[0x48]);
            page1.BbtEntries.Add(0x50, _destinationFile.NodeDatabase.Blocks[0x50]);
            page1.BbtEntries.Add(0x64, _destinationFile.NodeDatabase.Blocks[0x64]);
            page1.BbtEntries.Add(0x68, _destinationFile.NodeDatabase.Blocks[0x68]);

            var page2 = _destinationFile.NodeDatabase.CreateBbtPage();
            page2.NumberOfEntries = 13;
            page2.MaximumNumberOfEntries = 20;
            page2.EntrySize = 24;
            page2.Level = 0;

            page2.PageTrailer.PageType = PageType.ptypeBBT;
            //page2.PageTrailer.BlockIdValue = 0x14B;
            page2.PageTrailer.BlockIdValue = 0x11D;
            var page2Entry = _destinationFile.NodeDatabase.CreateBtEntry();
            page2Entry.Key = 0x80;
            page2Entry.BlockReference.BlockIdValue = page2.PageTrailer.BlockIdValue;
            page2Entry.BlockReference.Position = 26624;
            //page2Entry.BlockReference.Position = 37056;
            page2.PageTrailer.Signature = BlockSignature.ComputeSignature(page2.PageTrailer.BlockIdValue, page2Entry.BlockReference.Position);

            _destinationFile.NodeDatabase.Blocks[0x80].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x88].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x98].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xA4].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xA8].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xAC].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xB0].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xB8].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xC4].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xC8].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0xCC].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x110].ReferenceCount = 2;
            _destinationFile.NodeDatabase.Blocks[0x114].ReferenceCount = 2;

            page2.BbtEntries.Add(0x80, _destinationFile.NodeDatabase.Blocks[0x80]);
            page2.BbtEntries.Add(0x88, _destinationFile.NodeDatabase.Blocks[0x88]);
            page2.BbtEntries.Add(0x98, _destinationFile.NodeDatabase.Blocks[0x98]);
            page2.BbtEntries.Add(0xA4, _destinationFile.NodeDatabase.Blocks[0xA4]);
            page2.BbtEntries.Add(0xA8, _destinationFile.NodeDatabase.Blocks[0xA8]);
            page2.BbtEntries.Add(0xAC, _destinationFile.NodeDatabase.Blocks[0xAC]);
            page2.BbtEntries.Add(0xB0, _destinationFile.NodeDatabase.Blocks[0xB0]);
            page2.BbtEntries.Add(0xB8, _destinationFile.NodeDatabase.Blocks[0xB8]);
            page2.BbtEntries.Add(0xC4, _destinationFile.NodeDatabase.Blocks[0xC4]);
            page2.BbtEntries.Add(0xC8, _destinationFile.NodeDatabase.Blocks[0xC8]);
            page2.BbtEntries.Add(0xCC, _destinationFile.NodeDatabase.Blocks[0xCC]);
            page2.BbtEntries.Add(0x110, _destinationFile.NodeDatabase.Blocks[0x110]);
            page2.BbtEntries.Add(0x114, _destinationFile.NodeDatabase.Blocks[0x114]);



            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.SubPages.Add(page1);
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.SubPages.Add(page2);

            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.BtEntries.Add(page1Entry.BlockReference.BlockIdValue, page1Entry);
            _destinationFile.NodeDatabase.BtPagesManager.BbtRootPage.BtEntries.Add(page2Entry.BlockReference.BlockIdValue, page2Entry);

            _destinationFile.Allocator.AllocatePage(page1Entry.BlockReference.Position);
            _destinationFile.Allocator.AllocatePage(page2Entry.BlockReference.Position);

            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(page1);
            _destinationFile.NodeDatabase.BtPagesManager.ChangedPages.Add(page2);

            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(page1);
            _destinationFile.NodeDatabase.BtPagesManager.SetPageCrc(page2);
        }
    }
}
