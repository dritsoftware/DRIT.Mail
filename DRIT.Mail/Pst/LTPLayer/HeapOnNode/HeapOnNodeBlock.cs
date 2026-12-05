namespace DRIT.Mail.Pst.LTPLayer.HeapOnNode
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.Shared;
    using DRIT.Mail.Pst.Shared.IO;

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    ///     The first block on the Heap contains the Heap-On-Node Header.
    ///     Each block contains a Page Map.
    /// </remarks>
    internal class HeapOnNodeBlock
    {
        private NdbConfiguration _ndbConfiguration;

        private HeapOnNodeValidator _validator; 

        private HeapOnNodeDataBlockType _type;

        private Stream _stream;

        private HeapOnNodeBlock()
        {
            PageMap.cAlloc = 0;
            PageMap.cFree = 0;
            
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="type"></param>
        /// <param name="blockIndex"></param>
        /// <param name="validator"></param>
        /// <param name="ndbConfiguration"></param>
        internal HeapOnNodeBlock(Stream stream, HeapOnNodeDataBlockType type, int blockIndex, HeapOnNodeValidator validator, NdbConfiguration ndbConfiguration)
            : this()
        {
            _validator = validator;
            _ndbConfiguration = ndbConfiguration;
            if (type == HeapOnNodeDataBlockType.Header)
            {
                HeapOnNodeHeader = new HeapOnNodeHeader();
                HeapOnNodeHeader.ibHnpm = HeapOnNodeHeader.Size;
                HeapOnNodeHeader.bSig = HeapOnNodeHeader.HeapOnNodeBlockSignature;
                HeapOnNodeHeader.rgbFillLevel = 0;
                HeapOnNodeHeader.hidUserRoot.Index = 1;
                PageMap.rgibAlloc = new ushort[] { HeapOnNodeHeader.Size };
            }

            if (type == HeapOnNodeDataBlockType.PageHeader)
            {
                HeapOnNodePageHeader = new HeapOnNodePageHeader();
                HeapOnNodePageHeader.ibHnpm = HeapOnNodePageHeader.Size;
                PageMap.rgibAlloc = new ushort[] { HeapOnNodePageHeader.Size };
            }

            if (type == HeapOnNodeDataBlockType.BitmapHeader)
            {
                HeapOnNodeBitmapHeader = new HeapOnNodeBitmapHeader();
                HeapOnNodeBitmapHeader.ibHnpm = HeapOnNodeBitmapHeader.Size;
                PageMap.rgibAlloc = new ushort[] { HeapOnNodeBitmapHeader.Size };
                HeapOnNodeBitmapHeader.rgbFillLevel = new uint[16];
            }

            if (stream.CanSeek)
            {
                _stream = stream;
            }
            else
            {

                try
                {

                    _stream = new MemoryStream();

                    stream.CopyTo(_stream);
                    _stream.Position = 0;
                }
                catch (Exception)
                {
                    _stream = stream;
                }
                
            }
            _type = type;
        }


        public static HeapOnNodeBlock CreateBTHHeapOnNodeBlock(int blockIndex, HeapOnNodeValidator validator, NdbConfiguration ndbConfiguration)
        {
            var block = CreaHeapOnNodeBlock(blockIndex, validator, ndbConfiguration);
            block.HeapOnNodeHeader.bClientSig = HeapClientSignature.BTreeOnHeap;
            return block;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="blockIndex">The block index.</param>
        /// <param name="validator">Specifies the validator value.</param>
        /// <param name="ndbConfiguration">The ndb configuration used by the operation.</param>
        /// <returns></returns>
        /// <remarks>
        ///     If there are no allocations the page map is right after the header.
        /// </remarks>
        public static HeapOnNodeBlock CreatePropertyContextHeapOnNodeBlock(int blockIndex,HeapOnNodeValidator validator, NdbConfiguration ndbConfiguration)
        {
            return CreateHeapOnNodeBlock(blockIndex, validator, ndbConfiguration, HeapClientSignature.PropertyContext);
        }

        public static HeapOnNodeBlock CreateTableContextHeapOnNodeBlock(int blockIndex,HeapOnNodeValidator validator, NdbConfiguration ndbConfiguration)
        {
            return CreateHeapOnNodeBlock(blockIndex, validator, ndbConfiguration, HeapClientSignature.TableContext);
        }

        public static HeapOnNodeBlock CreateHeapOnNodeBlock(int blockIndex,HeapOnNodeValidator validator, NdbConfiguration ndbConfiguration, HeapClientSignature bClientSig)
        {
            var block = CreaHeapOnNodeBlock(blockIndex, validator, ndbConfiguration);
            block.HeapOnNodeHeader.bClientSig = bClientSig;
            return block;
        }

        public static HeapOnNodeBlock CreaHeapOnNodeBlock(int blockIndex,HeapOnNodeValidator validator, NdbConfiguration ndbConfiguration)
        {

            var block = new HeapOnNodeBlock(new MemoryStream(), HeapOnNodeDataBlockType.Header, blockIndex, validator, ndbConfiguration);
            return block;
        }

        
        public long BlockIdValue { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="size"></param>
        /// <param name="heapId">The heap id identifier.</param>
        /// <remarks>
        ///     Increase cAlloc.
        ///     Set the page map offset (ibHnpm). ibHnpm cannot be an odd number, so if the end of allocations is an odd number,
        ///     page map offset should be placed to the next even location.
        /// </remarks>
        public HeapID Allocate(HeapID heapId, int size)
        {
            if (size > HeapItemsBytesFree)
            {
                throw new ArgumentException("size is larger than the bytes free");
            }
            PageMap.cAlloc++;

            var allocationList = new List<ushort>(PageMap.rgibAlloc);
            allocationList.Add(Convert.ToUInt16(allocationList[allocationList.Count - 1] + size));
            PageMap.rgibAlloc = allocationList.ToArray();

            var pageMapOffset = Convert.ToUInt16(HeaderSize + HeapItemsSize);
            if (IsOdd(pageMapOffset))
            {
                pageMapOffset++;
            }
            PageMapOffset = pageMapOffset;

            return new HeapID(Convert.ToUInt32(PageMap.cAlloc),heapId.BlockIndex);
        }

        public void FreeAllocation(HeapID hid)
        {
            uint heapIndex = HeapID.GetHeapIndex(hid);

            if (PageMap.rgibAlloc == null || heapIndex == 0 ||
                heapIndex > PageMap.cAlloc)
            {
                throw new ArgumentOutOfRangeException(nameof(hid),
                    string.Format("Invalid heap index {0}. cAlloc is {1}.",
                        heapIndex, PageMap.cAlloc));
            }

            var rangeToRemove = GetRange(heapIndex);
            int rangeToRemoveSize = Convert.ToInt32(rangeToRemove.Maximum - rangeToRemove.Minimum);

            if (rangeToRemoveSize < 0)
            {
                throw new InvalidDataException(string.Format(
                    "Invalid allocation range for heap index {0}: [{1}, {2}).",
                    heapIndex, rangeToRemove.Minimum, rangeToRemove.Maximum));
            }

            PageMap.cAlloc--;
            PageMap.cFree++;

            var allocationList = new List<ushort>(PageMap.rgibAlloc);

            int removeAt = Convert.ToInt32(heapIndex - 1);
            allocationList.RemoveAt(removeAt);

            for (int i = removeAt; i < allocationList.Count; i++)
            {
                if (allocationList[i] < rangeToRemoveSize)
                {
                    throw new InvalidDataException(string.Format(
                        "Allocation offset underflow at index {0}: {1} < {2}.",
                        i, allocationList[i], rangeToRemoveSize));
                }
                allocationList[i] -= Convert.ToUInt16(rangeToRemoveSize);
            }
            PageMap.rgibAlloc = allocationList.ToArray();

            var pageMapOffset = Convert.ToUInt16(HeaderSize + HeapItemsSize);
            if (IsOdd(pageMapOffset))
            {
                pageMapOffset++;
            }
            PageMapOffset = pageMapOffset;
        }

        public static bool IsOdd(int value)
        {
            return value % 2 != 0;
        }
        
        /// <summary>
        ///     Gets the size of the heap-on-node block in bytes. 
        /// </summary>
        /// <remarks>
        ///     If the block does not have allocations the the size of the header and page map is returned.
        ///     The rgibAlloc contains an additional record for the next allocation so that should not be considered.
        ///     The last item in rgibAlloc contains the byte offset of the next available (the end of last) allocation,
        ///     and substracting the header size is the size of the data allocations.
        /// </remarks>
        public int Size
        {
            get
            {
                return HeaderSize + HeapItemsSize + PageMap.Size;
            }
            
        }

        /// <summary>
        ///     Gets the bytes currently allocated for heap items.
        /// </summary>
        public int HeapItemsSize
        {
            get
            {
                if (PageMap.rgibAlloc != null)
                {
                    return PageMap.rgibAlloc[PageMap.rgibAlloc.Length - 1] - HeaderSize;
                }
                return 0;
            }
        }

        /// <summary>
        ///     The largest number of allocations a block can have: the heap index of a heap ID has 11 bits and starts at 1.
        /// </summary>
        public const int MaximumNumberOfAllocations = 2047;

        /// <summary>
        ///     Gets whether the block can hold another allocation. A block of a Unicode 4K file is big enough for more small
        ///     allocations than the heap index of a heap ID can address.
        /// </summary>
        public bool CanAllocateAnother
        {
            get
            {
                return PageMap.cAlloc < MaximumNumberOfAllocations;
            }
        }

        /// <summary>
        ///     Gets the free bytes available for heap items.
        /// </summary>
        /// <remarks>
        ///     The 2 means the space needed for increasing the size of the rgibAlloc by one.
        /// </remarks>
        public int HeapItemsBytesFree
        {
            get
            {
                return HeapItemsMaximumSize - HeapItemsSize - 2;
            }
        }

        /// <summary>
        ///     Gets the maximum allowed size in bytes for the heap items.
        /// </summary>
        public int HeapItemsMaximumSize
        {
            get
            {
                return _ndbConfiguration.MaximumBlockSize - HeaderSize - PageMap.Size - _ndbConfiguration.BlockTrailerSize;
            }
        }

        /// <summary>
        ///     Gets the heap fill level for the Heap On Node Block.
        /// </summary>
        /// <returns></returns>
        internal HeapFillLevel GetHeapFillLevel()
        {
            return GetHeapFillLevel(HeapItemsBytesFree);
        }

        /// <summary>
        ///     Gets the heap fill level based on the allocated bytes and the table in the Reference.
        /// </summary>
        /// <param name="freeBytes">The free bytes used by the operation.</param>
        /// <returns></returns>
        /// <remarks>
        ///     Reference: MS-PST 2.3.1.2 HNHDR rgbFillLevel Table
        /// </remarks>
        internal static HeapFillLevel GetHeapFillLevel(int freeBytes)
        {
            
            if (freeBytes > 3584)
            {
                return HeapFillLevel.HeapFillEmpty;
            }
            else if (freeBytes > 2560 && freeBytes <= 3584)
            {
                return HeapFillLevel.HeapFill1;
            }
            else if (freeBytes > 2048 && freeBytes <= 2560)
            {
                return HeapFillLevel.HeapFill2;
            }
            else if (freeBytes > 1792 && freeBytes <= 2048)
            {
                return HeapFillLevel.HeapFill3;
            }
            else if (freeBytes > 1536 && freeBytes <= 1792)
            {
                return HeapFillLevel.HeapFill4;
            }
            else if (freeBytes > 1280 && freeBytes <= 1536)
            {
                return HeapFillLevel.HeapFill5;
            }
            else if (freeBytes > 1024 && freeBytes <= 1280)
            {
                return HeapFillLevel.HeapFill6;
            }
            else if (freeBytes > 768 && freeBytes <= 1024)
            {
                return HeapFillLevel.HeapFill7;
            }
            else if (freeBytes > 512 && freeBytes <= 768)
            {
                return HeapFillLevel.HeapFill8;
            }
            else if (freeBytes > 256 && freeBytes <= 512)
            {
                return HeapFillLevel.HeapFill9;
            }
            else if (freeBytes > 128 && freeBytes <= 256)
            {
                return HeapFillLevel.HeapFill10;
            }
            else if (freeBytes > 64 && freeBytes <= 128)
            {
                return HeapFillLevel.HeapFill11;
            }
            else if (freeBytes > 32 && freeBytes <= 64)
            {
                return HeapFillLevel.HeapFill12;
            }
            else if (freeBytes > 16 && freeBytes <= 32)
            {
                return HeapFillLevel.HeapFill13;
            }
            else if (freeBytes > 8 && freeBytes <= 16)
            {
                return HeapFillLevel.HeapFill14;
            }
            return HeapFillLevel.HeapFillFull;
        }

        public HeapOnNodeHeader HeapOnNodeHeader;

        public HeapOnNodePageHeader HeapOnNodePageHeader;

        public HeapOnNodeBitmapHeader HeapOnNodeBitmapHeader;

        public HeapOnNodeBlockPageMap PageMap;

        private long _startPosition;



        public long StartPosition
        {
            get
            {
                return _startPosition;
            }
        }

        /// <summary>
        ///     Gets the size of the header depending of its type-
        /// </summary>
        public int HeaderSize
        {
            get
            {
                switch (Type)
                {
                    case HeapOnNodeDataBlockType.PageHeader:
                        return HeapOnNodePageHeader.Size;
                    case HeapOnNodeDataBlockType.BitmapHeader:
                        return HeapOnNodeBitmapHeader.Size;
                    default:
                        return HeapOnNodeHeader.Size;
                }
            }
        }

        public long HeapItemsStartPosition
        {
            get
            {
                var userRootHeapIndex = HeapID.GetHeapIndex(HeapOnNodeHeader.hidUserRoot);
                var range = this.GetRange(
                    userRootHeapIndex);
                return StartPosition + range.Minimum;
            }
        }

        /// <summary>
        ///     Gets the block relative offset in bytes of the page map on the block. 
        /// </summary>
        public ushort PageMapOffset
        {
            get
            {
                ushort ibHnpm = 0;
                switch (Type)
                {
                    case HeapOnNodeDataBlockType.Header:
                        ibHnpm = HeapOnNodeHeader.ibHnpm;
                        break;
                    case HeapOnNodeDataBlockType.PageHeader:
                        ibHnpm = HeapOnNodePageHeader.ibHnpm;
                        break;
                    case HeapOnNodeDataBlockType.BitmapHeader:
                        ibHnpm = HeapOnNodeBitmapHeader.ibHnpm;
                        break;
                }

                return ibHnpm;
            }

            set
            {
                switch (Type)
                {
                    case HeapOnNodeDataBlockType.Header:
                        HeapOnNodeHeader.ibHnpm = value;
                        break;
                    case HeapOnNodeDataBlockType.PageHeader:
                        HeapOnNodePageHeader.ibHnpm = value;
                        break;
                    case HeapOnNodeDataBlockType.BitmapHeader:
                        HeapOnNodeBitmapHeader.ibHnpm = value;
                        break;
                }
            }
        }


        public HeapOnNodeDataBlockType Type
        {
            get
            {
                return _type;
            }
        }

        public int BlockIndex { get; private set; }

        public Range<long> GetRange(
            uint heapIndex)
        {
            if (heapIndex == 0 || PageMap.rgibAlloc == null ||
                heapIndex > (uint)PageMap.rgibAlloc.Length)
            {
                _validator.ValidationResults.AddError("LTP", "HeapOnNodeBlock",
                    string.Format("Invalid heap index {0}. rgibAlloc length is {1}",
                        heapIndex,
                        PageMap.rgibAlloc == null ? 0 : PageMap.rgibAlloc.Length));
                return new Range<long>(0);
            }
            return GetRange(heapIndex, HeapOnNodeHeader, PageMap);
        }

        public byte[] GetData(uint heapIndex)
        {
            var range = GetRange(heapIndex);
            if (range.Minimum == 0 && range.Maximum == 0)
            {
                _validator.ValidationResults.AddError("LTP", "HeapOnNodeBlock",
                    string.Format("GetData returned null for heap index {0} (zero-length range).", heapIndex));
                return null;
            }
            _stream.Position = range.Minimum;
            var reader = new BinaryReader(_stream);

            return reader.ReadBytes(Convert.ToInt32(range.Maximum - range.Minimum));
        }

        public Stream GetBlockStream()
        {
            return _stream;
        }

        public IEnumerable<HeapID> GetHeapIds()
        {
            for (uint hidIndex = 1; hidIndex <= PageMap.cAlloc; hidIndex++)
            {
                yield return new HeapID(hidIndex,Convert.ToUInt32(BlockIndex));
            }
        }

        public Stream GetHeapIndexStream(uint heapIndex)
        {
            var range = GetRange(heapIndex);
    
            return new BoundStream(_stream, range.Minimum,range.Maximum,false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="heapIndex"></param>
        /// <param name="heapOnNodeHeader"></param>
        /// <param name="heapOnNodeBlockPageMap"></param>
        /// <returns></returns>
        public static Range<long> GetRange(uint heapIndex, HeapOnNodeHeader heapOnNodeHeader, HeapOnNodeBlockPageMap heapOnNodeBlockPageMap)
        {
            if (heapIndex == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(heapIndex), "heapIndex must be greater than 0");
            }
            if (heapOnNodeBlockPageMap.rgibAlloc == null ||
                heapIndex > (uint)heapOnNodeBlockPageMap.rgibAlloc.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(heapIndex),
                    string.Format("heapIndex {0} is out of range. rgibAlloc length is {1}.",
                        heapIndex,
                        heapOnNodeBlockPageMap.rgibAlloc == null ? 0 : heapOnNodeBlockPageMap.rgibAlloc.Length));
            }

            var result = new Range<long>();

            result.Minimum = heapOnNodeBlockPageMap.rgibAlloc[heapIndex - 1];
            if (heapIndex == (uint)heapOnNodeBlockPageMap.rgibAlloc.Length)
            {
                result.Maximum = heapOnNodeHeader.ibHnpm;
            }
            else
            {
                result.Maximum = heapOnNodeBlockPageMap.rgibAlloc[heapIndex];
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Read()
        {
            Read(_stream);
        }

        private void Read(Stream stream)
        {
            var reader = new BinaryReader(stream);
            _startPosition = reader.BaseStream.Position;
            switch (Type)
            {
                case HeapOnNodeDataBlockType.Header:
                    HeapOnNodeHeader.Read(reader);
                    ValidateHeapOnNodeHeader(stream);
                    break;
                case HeapOnNodeDataBlockType.PageHeader:
                    HeapOnNodePageHeader.Read(reader);
                    break;
                case HeapOnNodeDataBlockType.BitmapHeader:
                    HeapOnNodeBitmapHeader.Read(reader);
                    break;
            }
            

            reader.BaseStream.Position = StartPosition + PageMapOffset;

            PageMap.Read(reader);
        }

        private void ValidateHeapOnNodeHeader(Stream stream)
        {
            _validator.ValidateHeader(HeapOnNodeHeader, stream.Length);
        }
        public void WriteHeaderAndPageMap()
        {
            WriteHeaderAndPageMap(new BinaryWriter(_stream));
        }

        /// <summary>
        ///     Writes the block to the specified BinaryWriter.
        /// </summary>
        /// <param name="writer"></param>
        /// <remarks>
        ///     Write the header based on the type of the block.
        ///     Copy the block's data stream to the BinaryWriter's stream.
        ///     Write the page map.
        /// </remarks>
        public void WriteHeaderAndPageMap(BinaryWriter writer)
        {
            writer.BaseStream.Position = 0;
            switch (Type)
            {
                case HeapOnNodeDataBlockType.Header:
                    HeapOnNodeHeader.Write(writer);
                    break;
                case HeapOnNodeDataBlockType.PageHeader:
                    HeapOnNodePageHeader.Write(writer);
                    break;
                case HeapOnNodeDataBlockType.BitmapHeader:
                    HeapOnNodeBitmapHeader.Write(writer);
                    break;
            }

            //this._stream.CopyTo(writer.BaseStream);
            writer.BaseStream.Position = PageMapOffset;

            PageMap.Write(writer);
        }

        /// <summary>
        ///     Writes data to the specified heap index.
        /// </summary>
        /// <param name="heapIndex"></param>
        /// <param name="value"></param>
        public void WriteData(uint heapIndex, byte[] value)
        {
            var range = GetRange(heapIndex);

            if (range.Maximum - range.Minimum < value.Length)
            {
                throw new ArgumentException(
                    string.Format("The value ({0} bytes) does not fit in the specified Heap allocation ({1} bytes).",
                        value.Length, range.Maximum - range.Minimum),
                    "value");
            }

            _stream.Position = range.Minimum;
            var writer = new BinaryWriter(_stream);
            writer.Write(value);
        }
    }
}
