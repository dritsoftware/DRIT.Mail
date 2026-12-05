using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using DRIT.Mail.Pst.NDBLayer.DataStructures;
using DRIT.Mail.Pst.NDBLayer.Pages;
using DRIT.Mail.Pst.PhysicalLayout.Header;
using DRIT.Mail.Pst.Shared;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal abstract class AbstractAllocator : IAllocator
    {
        /// <summary>
        ///     Absolute byte offset of the first FMap page. Reference: MS-PST 2.2.2.7.4 / 2.3.1.12.
        /// </summary>
        internal const long FirstFMapPageLocation = 32524288;

        internal Stream _stream;

        internal AllocatorConfiguration _configuration;

        internal AMap _aMap;

        private IDensityList _densityList;

        internal FMap _fMap;

        internal PMap _pMap;

        internal IHeader _header;

        internal IPstFactory _pstFactory;

        internal List<InformationPageAllocation> _informationPageAllocations = new List<InformationPageAllocation>();

        internal AbstractAllocator(Stream stream, IHeader header, AllocatorConfiguration configuration, IPstFactory pstFactory)
        {
            _stream = stream;
            _header = header;

            _configuration = configuration;
            _pstFactory = pstFactory;

            _header.Root.ibFileEof = _configuration.AMapPageConfiguration.ByteCoverage + _configuration.FirstAMapPageAbsolutePosition;
            _header.Root.ibAMapLast = _configuration.FirstAMapPageAbsolutePosition;
            _header.Root.cbAMapFree = _configuration.AMapPageConfiguration.ByteCoverage;
            _header.Root.cbPMapFree = 0;
            _header.Root.fAMapValid = 0x2;

            _aMap = CreateAMap(_configuration, _header.Root);
            CreateEmptyDensityList();
            CreateAndInitializePMap();

            AllocateAllocatorSpecificPages();
            InitInformationPageAllocations();
        }

        /// <summary>
        ///     Gets the AMap of the PST file.
        /// </summary>
        /// <remarks>
        ///     Read the AMap if accessed for the first time.
        /// </remarks>
        public AMap AMap
        {
            get
            {
                return _aMap;
            }
        }

        /// <summary>
        ///     Gets the Density List of the PST file.
        /// </summary>
        /// <remarks>
        ///     Read the Density List if accessed for the first time.
        /// </remarks>
        public IDensityList DensityList
        {
            get
            {
                if (_densityList == null)
                {
                    _densityList = _pstFactory.AllocatorFactory.CreateDensityList();

                }
                return _densityList;
            }
        }

        public List<InformationPageAllocation> InformationPageAllocations
        {
            get { return _informationPageAllocations; }
        }

        internal FMap FMap
        {
            get
            {
                return _fMap;
            }
        }

        /// <summary>
        ///     Gets the distance between two FMap pages: an FMap page has a byte for each of 496 allocation map pages. In
        ///     the files of Outlook the second FMap page is at 158,484,480, 125,960,192 bytes behind the first.
        /// </summary>
        private long FMapPageDistance
        {
            get { return AbstractFMapPage.PageDataSize * _configuration.AMapPageConfiguration.ByteCoverage; }
        }

        public void OnAllocationPagesAddedForBytesRange(Range<long> bytesRange)
        {
            // The file reaches the position of another FMap page: it is a page of the file from now on, not data.
            if (_configuration.CreatePageMap)
            {
                for (long position = FirstFMapPageLocation; position < bytesRange.Maximum; position += FMapPageDistance)
                {
                    if (position > bytesRange.Minimum
                        && !InformationPageAllocations.Any(x => x.AbsolutePositionRange.Minimum == position))
                    {
                        InformationPageAllocations.Add(
                            new InformationPageAllocation(position, _configuration.PstSettings.PageSize, PageType.ptypeFMap));
                    }
                }
            }

            foreach (var informationPageAllocation in InformationPageAllocations.ToArray())
            {
                if (informationPageAllocation.AbsolutePositionRange.Minimum > bytesRange.Minimum &&
                    informationPageAllocation.AbsolutePositionRange.Minimum < bytesRange.Maximum)
                {
                    //TODO Set size
                    Allocate(512, informationPageAllocation.AbsolutePositionRange.Minimum);
                }
            }
        }

        /// <summary>
        ///     Gets the PMap of the PST file.
        /// </summary>
        /// <remarks>
        ///     Read the PMap if accessed for the first time.
        /// </remarks>
        public PMap PMap
        {
            get
            {
                if (_pMap == null)
                {
                    CreateAndInitializePMap();
                }
                return _pMap;
            }

            private set
            {
                _pMap = value;
            }
        }

        /// <summary>
        ///     Allocates a page.
        /// </summary>
        /// <returns>A Block Reference containing the new Page BID and its absolute position.</returns>
        /// <remarks>
        ///     The bidNextP in the header is incremented.
        /// </remarks>
        public long AllocatePage()
        {
            int size = Convert.ToInt32(_configuration.PstSettings.PageSize);
            var blockAllocation = new BlockAllocationDefinition(size, _configuration.AMapPageConfiguration.AMapAllocationSize);
            blockAllocation.StartPositionDivideable = size;
            AMap.Allocate(blockAllocation);

            if (PMap != null)
            {
                PMap.AddFFPageIfNecessary(blockAllocation);
            }

            return blockAllocation.AbsoluteOffset.Minimum;
        }

        /// <summary>
        ///     Allocates a size of a Page at the given position.
        /// </summary>
        /// <param name="position"></param>
        public void AllocatePage(long position)
        {
            int size = Convert.ToInt32(_configuration.PstSettings.PageSize);
            Allocate(size, position);
        }

        public int AllocationUnitSize
        {
            get { return _configuration.AMapPageConfiguration.AMapAllocationSize; }
        }

        /// <summary>
        ///     Gets the highest file position the format can address: ANSI files have 32-bit offsets.
        /// </summary>
        protected virtual long MaximumFileSize
        {
            get { return long.MaxValue; }
        }

        private void EnsureWithinMaximumFileSize(BlockAllocationDefinition blockAllocation)
        {
            if (blockAllocation.AbsoluteOffset.Maximum >= MaximumFileSize)
            {
                throw new InvalidOperationException(
                    string.Format(
                        "The file is full: its format addresses at most {0:N0} bytes and a block would end at {1:N0}. Use the Unicode format for larger files.",
                        MaximumFileSize,
                        blockAllocation.AbsoluteOffset.Maximum));
            }
        }

        public BlockAllocationDefinition Allocate(int size)
        {
            if (size <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size), "size must be greater than 0");
            }

            var blockAllocation = new BlockAllocationDefinition(size, _configuration.AMapPageConfiguration.AMapAllocationSize);
            AMap.Allocate(blockAllocation);
            EnsureWithinMaximumFileSize(blockAllocation);

            if (PMap != null)
            {
                PMap.AddFFPageIfNecessary(blockAllocation);
            }

            return blockAllocation;
        }

        public BlockAllocationDefinition Allocate(int size, long position)
        {
            if (size <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size), "size must be greater than 0");
            }

            var blockAllocation = new BlockAllocationDefinition(size, position, _configuration.AMapPageConfiguration.AMapAllocationSize);
            AMap.Allocate(blockAllocation);
            EnsureWithinMaximumFileSize(blockAllocation);

            if (PMap != null)
            {
                PMap.AddFFPageIfNecessary(blockAllocation);
            }

            return blockAllocation;
        }

        internal void BuildDensityList()
        {
            //TODO
            //this._densityList.cEntDList = Convert.ToByte(this.AMap.Pages.Count);

            //var amapPagesOrderedByFreeBlocks = this.AMap.Pages.OrderBy(x => x.GetFreeBlockIndexCount());

            //foreach (var amapPage in amapPagesOrderedByFreeBlocks)
            //{
            //    this._densityList.rgDListPageEnt.Add(new DensityListPageEntry(amapPage.GetFreeBlockIndexCount(), amapPage.AMapPageIndex));
            //}
        }

        internal void CreateEmptyDensityList()
        {
            DensityList.PageTrailer.BlockIdValue = 0x14D;
            DensityList.PageTrailer.Signature = 17229;

        }

        internal void BuildFMap()
        {
            _fMap = new FMap(_header, _configuration, _pstFactory.AllocatorFactory);

            foreach (var page in AMap.Pages)
            {
                int largestFreeSlotSize = page.GetLargestFreeSlotSize();
                byte largestFreeSlotSizeAsByte;

                if (largestFreeSlotSize > byte.MaxValue)
                {
                    largestFreeSlotSizeAsByte = byte.MaxValue;
                }
                else
                {
                    largestFreeSlotSizeAsByte = Convert.ToByte(largestFreeSlotSize);
                }
                _fMap.SetLongestNumberOfFreeSlots(page.AMapPageIndex, largestFreeSlotSizeAsByte);
            }
        }

        public void ReadDensityList()
        {
            _stream.Position = _configuration.DensityListAbsoluteLocation;
            DensityList.Read(new BinaryReader(_stream));
        }
        private void CreateAndInitializePMap()
        {
            if (!_configuration.CreatePageMap)
            {
                return;
            }

            _pMap = new PMap(this, _configuration, _header.Root, _pstFactory.AllocatorFactory);

            if (_configuration.WritePageMapWith0xFF)
            {
                _pMap.FirstPMapPage.AllocateAll();
            }

            if (!AMap.IsAbsoluteByteOffsetFullyAllocated(_configuration.FirstPMapPageAbsolutePosition, _configuration.FirstPMapPageAbsolutePosition + _configuration.PstSettings.PageSize))
            {
                AllocatePage();
            }
        }


        /// <summary>
        ///     Gets whether the position is in an FMap page: the first one or one that is a multiple of the page distance
        ///     behind it (formats without a page map have none).
        /// </summary>
        private bool IsFMapPage(long position)
        {
            if (!_configuration.CreatePageMap || position < FirstFMapPageLocation)
            {
                return false;
            }

            long offset = (position - FirstFMapPageLocation) % FMapPageDistance;
            return offset < _configuration.PstSettings.PageSize;
        }

        public bool IsAllocationPage(long position)
        {
            return AMap.IsAllocationAnAMapPage(position)
                   || (PMap != null && PMap.IsAllocationAPMapPage(position))
                   || IsFMapPage(position);
        }

        internal void AllocateAllocatorSpecificPages()
        {
            if (!AMap.IsAbsoluteByteOffsetFullyAllocated(_configuration.FirstAMapPageAbsolutePosition, _configuration.FirstAMapPageAbsolutePosition + _configuration.PstSettings.PageSize))
            {
                AllocatePage();
            }
        }

        internal void InitInformationPageAllocations()
        {
            //First FMap page.
            //long firstFMapPageLocation = (this._configuration.AMapPageConfiguration.ByteCoverage * 128) + this._configuration.FirstAMapPageAbsolutePosition;
            // TODO this is only firstFMapPageLocation = 32523264, but it should be 32524288
            // Unicode 4K files have no page map and the position of their FMap pages is not known; the fixed position below
            // is the one of the 512 byte page formats, and would only waste space in the middle of a big 4K file.
            if (!_configuration.CreatePageMap)
            {
                return;
            }

            long firstFMapPageLocation = FirstFMapPageLocation;
            InformationPageAllocations.Add(new InformationPageAllocation(firstFMapPageLocation, _configuration.PstSettings.PageSize, PageType.ptypeFMap));

        }

        internal AMap CreateAMap(AllocatorConfiguration configuration, Root root)
        {
            return new AMap(this, configuration, root, _pstFactory);
        }

        public void FreePage(long absoluteOffset)
        {
            AMap.Free(absoluteOffset, Convert.ToInt32(_configuration.PstSettings.PageSize));
        }

        public void Free(long absoluteOffset, int size)
        {
            AMap.Free(absoluteOffset, size);
        }

        public void ReadFirstPages()
        {
            AMap.ReadFirstPage(_stream);

            if (_configuration.UsePageMap)
            {
                PMap.ReadFirstPage(_stream);
            }

        }

        public void ReadAllPagesAfterFirst()
        {
            AMap.ReadAllPagesAfterFirst(_stream);
            if (PMap != null)
            {
                PMap.ReadAllPagesAfterFirst(_stream);
            }
        }

        public void Write()
        {
            AMap.WriteChangedPages(_stream);
            if (PMap != null)
            {
                PMap.WriteAllPages(_stream);
            }

            WriteDensityList();
            AMap.UpdateHeader();

            foreach (var informationPageAllocation in _informationPageAllocations)
            {
                if (informationPageAllocation.PageType == PageType.ptypeFMap)
                {
                    if (informationPageAllocation.AbsolutePositionRange.Maximum < _header.Root.ibFileEof)
                    {
                        _stream.Position = informationPageAllocation.AbsolutePositionRange.Minimum;
                        var writer = new BinaryWriter(_stream);
                        writer.Write(GetBytes(496, 0xFF));
                        //TODO ANsi
                        var trailer = new UnicodePageTrailer();
                        trailer.Crc = 0xA1AAE76E;
                        trailer.Signature = 0;
                        trailer.PageType = PageType.ptypeFMap;
                        trailer.BlockIdValue = informationPageAllocation.AbsolutePositionRange.Minimum;
                        trailer.Write(writer);
                    }
                }
            }
        }

        private const int MaxFillLength = 65536;

        private byte[] GetBytes(int length, byte value)
        {
            if (length < 0 || length > MaxFillLength)
            {
                throw new ArgumentOutOfRangeException(nameof(length),
                    string.Format("length must be between 0 and {0}, but was {1}.",
                        MaxFillLength, length));
            }
            var result = new byte[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = value;
            }
            return result;
        }



        private void WriteDensityList()
        {
            _stream.Position = _configuration.DensityListAbsoluteLocation;
            DensityList.Write(new BinaryWriter(_stream));
        }
    }
}
