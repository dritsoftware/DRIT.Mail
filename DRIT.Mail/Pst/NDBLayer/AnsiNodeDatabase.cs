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
    internal  class AnsiNodeDatabase : AbstractNodeDatabase
    {
        

        /// <summary>
        ///     Initializes a new instance of the NodeDatabase class based on the specified file.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="stream">The stream used to read or write the data.</param>
        /// <param name="header">Specifies the header value.</param>
        /// <param name="allocator">Specifies the allocator value.</param>
        public AnsiNodeDatabase(AbstractPstFile file, Stream stream, IHeader header, IAllocator allocator)
            : base(file,stream,header,allocator)
        {

            this._ndbConfiguration = NdbConfiguration.CreateAnsiNdbConfiguration();
            this._blockTrailerSize = AnsiBlockTrailer.AnsiBlockTrailerSize;
            this._xBlockMaximumCapacityInBytes = AnsiXBlock.AnsiXBlockMaximumCapacityBytes;
        }

        internal override IBlockId CreateBlockId()
        {
            return new AnsiBlockID();
        }

        internal override IBlockId CreateBlockId(long blockIdValue)
        {
            return new AnsiBlockID(Convert.ToUInt32(blockIdValue));
        }

        internal override IBlockReference CreateBlockReference()
        {
            return new AnsiBlockReference();
        }

        internal override IIntermediateBTPage CreateIntermediateBtPage()
        {
            return new AnsiBTPage();
        }

        internal override INBTPage CreateNbtPage()
        {
            return new AnsiNBTPage();
        }

        internal override IBbtPage CreateBbtPage()
        {
            return new AnsiBBTPage();
        }

        internal override IBtEntry CreateBtEntry()
        {
            return new AnsiBTEntry();
        }

        internal override IBBTEntry CreateBBTEntry(long bid, long ib, int size)
        {
            return new AnsiBBTEntry(bid,ib,size);
        }

        internal override INbtEntry CreateNbtEntry()
        {
            return new AnsiNbtEntry();
        }

        internal override IBlockTrailer CreateBlockTrailer()
        {
            return new AnsiBlockTrailer();
        }

        internal override IPageTrailer CreatePageTrailer()
        {
            return new AnsiPageTrailer();
        }

        internal override ISIBlock CreateSIBlock()
        {
            return new AnsiSIBlock();
        }

        internal override ISIEntry CreateSIEntry()
        {
            return new AnsiSIEntry();
        }

        internal override ISLBlock CreateSLBlock()
        {
            return new AnsiSLBlock();
        }

        internal override ISLEntry CreateSLEntry()
        {
            return new AnsiSLEntry();
        }

        internal override IXBlock CreateXBlock()
        {
            return new AnsiXBlock();
        }

        internal override IXXBlock CreateXXBlock()
        {
            return new AnsiXXBlock();
        }

        internal override long GetIncrementedNextBid(long nextBid, bool isInternal)
        {
            var blockId = AnsiBlockID.CreateWithBidIndex(new AnsiBlockID(Convert.ToUInt32(nextBid)).BidIndex + 1);
            if (isInternal)
            {
                blockId.IsInternal = true;
            }
            return blockId.Value;
        }

        internal override long GetBidForBidIndex(long bidIndex)
        {
            return AnsiBlockID.CreateWithBidIndex(bidIndex).Value;
        }
    }
}
