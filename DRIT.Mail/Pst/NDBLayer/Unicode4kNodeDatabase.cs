namespace DRIT.Mail.Pst.NDBLayer
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;

    /// <summary>
    /// </summary>
    /// <remarks>
    ///     
    /// </remarks>
    internal class Unicode4kNodeDatabase : AbstractNodeDatabase
    {
        

        /// <summary>
        ///     Initializes a new instance of the NodeDatabase class based on the specified file.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="header">Specifies the header value.</param>
        /// <param name="allocator">Specifies the allocator value.</param>
        public Unicode4kNodeDatabase(AbstractPstFile file, Stream stream, IHeader header, IAllocator allocator)
            : base(file, stream, header, allocator)
        {
            this._blockTrailerSize = Unicode4kBlockTrailer.Unicode4kBlockTrailerSize;
            this._compressDataBlocks = true;
            this._xBlockMaximumCapacityInBytes = Unicode4kXBlock.Unicode4kXBlockMaximumCapacityBytes;

            this._ndbConfiguration = NdbConfiguration.CreateUnicode4kNdbConfiguration();
        }

        internal override IBlockId CreateBlockId()
        {
            return new UnicodeBlockID();
        }

        internal override IBlockId CreateBlockId(long blockIdValue)
        {
            return new UnicodeBlockID(Convert.ToUInt64(blockIdValue));
        }

        internal override IBlockReference CreateBlockReference()
        {
            return new UnicodeBlockReference();
        }

        internal override IIntermediateBTPage CreateIntermediateBtPage()
        {
            return new Unicode4kBTPage();
        }

        internal override INBTPage CreateNbtPage()
        {
            return new Unicode4kNBTPage();
        }

        internal override IBbtPage CreateBbtPage()
        {
            return new Unicode4kBBTPage();
        }

        internal override IBtEntry CreateBtEntry()
        {
            return new UnicodeBTEntry();
        }

        internal override IBBTEntry CreateBBTEntry(long bid, long ib, int size)
        {
            return new Unicode4kBBTEntry(bid, ib, size);
        }

        internal override INbtEntry CreateNbtEntry()
        {
            return new UnicodeNbtEntry();
        }

        internal override IBlockTrailer CreateBlockTrailer()
        {
            return new Unicode4kBlockTrailer();
        }

        internal override IPageTrailer CreatePageTrailer()
        {
            return new Unicode4kPageTrailer();
        }

        internal override ISIBlock CreateSIBlock()
        {
            return new Unicode4kSIBlock();
        }

        internal override ISIEntry CreateSIEntry()
        {
            return new UnicodeSIEntry();
        }

        internal override ISLBlock CreateSLBlock()
        {
            return new Unicode4kSLBlock();
        }

        internal override ISLEntry CreateSLEntry()
        {
            return new UnicodeSLEntry();
        }

        internal override IXBlock CreateXBlock()
        {
            return new Unicode4kXBlock();
        }

        internal override IXXBlock CreateXXBlock()
        {
            return new Unicode4kXXBlock();
        }

        internal override long GetIncrementedNextBid(long nextBid, bool isInternal)
        {
            var blockId = UnicodeBlockID.CreateWithBidIndex(new UnicodeBlockID(Convert.ToUInt64(nextBid)).BidIndex + 1);
            if (isInternal)
            {
                blockId.IsInternal = true;
            }
            return Convert.ToInt64(blockId.Value);
        }

        internal override long GetBidForBidIndex(long bidIndex)
        {
            return Convert.ToInt64(UnicodeBlockID.CreateWithBidIndex(bidIndex).Value);
        }
    }
}
