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
    internal class UnicodeNodeDatabase : AbstractNodeDatabase
    {
      

        /// <summary>
        ///     Initializes a new instance of the NodeDatabase class based on the specified file.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="header">Specifies the header value.</param>
        /// <param name="allocator">Specifies the allocator value.</param>
        internal UnicodeNodeDatabase(AbstractPstFile file,Stream stream, IHeader header, IAllocator allocator)
            : base(file,stream,header,allocator)
        {
            
            this._blockTrailerSize = UnicodeBlockTrailer.UnicodeBlockTrailerSize;
            this._xBlockMaximumCapacityInBytes = UnicodeXBlock.UnicodeXBlockMaximumCapacityBytes;

            this._ndbConfiguration = NdbConfiguration.CreateUnicodeNdbConfiguration();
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
           return new UnicodeBTPage();
        }

        internal override INBTPage CreateNbtPage()
        {
            return new UnicodeNBTPage();
        }

        internal override IBbtPage CreateBbtPage()
        {
            return new UnicodeBBTPage();
        }

        internal override IBtEntry CreateBtEntry()
        {
            return new UnicodeBTEntry();
        }

        internal override IBBTEntry CreateBBTEntry(long bid, long ib, int size)
        {
            return new UnicodeBBTEntry(bid, ib, size);
        }

        internal override INbtEntry CreateNbtEntry()
        {
            return new UnicodeNbtEntry();
        }

        internal override IBlockTrailer CreateBlockTrailer()
        {
            return new UnicodeBlockTrailer();
        }

        internal override IPageTrailer CreatePageTrailer()
        {
            return new UnicodePageTrailer();
        }

        internal override ISIBlock CreateSIBlock()
        {
            return new UnicodeSIBlock();
        }

        internal override ISIEntry CreateSIEntry()
        {
            return new UnicodeSIEntry();
        }

        internal override ISLBlock CreateSLBlock()
        {
            return new UnicodeSLBlock();
        }

        internal override ISLEntry CreateSLEntry()
        {
            return new UnicodeSLEntry();
        }

        internal override IXBlock CreateXBlock()
        {
            return new UnicodeXBlock();
        }

        internal override IXXBlock CreateXXBlock()
        {
            return new UnicodeXXBlock();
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
