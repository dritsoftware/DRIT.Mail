using System;
using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System.Collections;
    using System.IO;
    using System.Linq;
    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.Shared;
    using DRIT.Mail.Pst.Shared.Bytes;
    using DRIT.Mail.Pst.Shared.Linq;

    /// <summary>
    /// 
    /// </summary>
    internal abstract class AbstractAMapPage
    {
        

        protected AMapPageConfiguration _aMapPageConfiguration;

        public BitArray rgbAMapBits;

        private SortedList<int,IntRange> _freeBlockIndexRanges;

        private bool _hasFreeBlocksAtStartOfPage;

        private bool _hasFreeBlocksAtEndOfPage;

        private bool _hasChanged;

        protected AbstractAMapPage(AMapPageConfiguration aMapPageConfiguration)
        {
            _aMapPageConfiguration = aMapPageConfiguration;
            _hasFreeBlocksAtStartOfPage = true;
            _hasFreeBlocksAtEndOfPage = true;
            _hasChanged = false;
            _freeBlockIndexRanges = new SortedList<int, IntRange>();
            _freeBlockIndexRanges.Add(
                0,new IntRange(0, _aMapPageConfiguration.NumberOfBlockAllocationOnPage - 1));
            rgbAMapBits = new BitArray(new byte[_aMapPageConfiguration.PageDataSize]);
            
        }

        public int AMapPageIndex { get; set; }

        internal SortedList<int, IntRange> FreeBlockIndexRanges
        {
            get
            {
                return _freeBlockIndexRanges;
            }
        }

        public IntRange BlockIndexRangeAtEnd
        {
            get
            {
                if (!HasFreeBlocksAtEndOfPage)
                {
                    return null;
                }
                return _freeBlockIndexRanges.Last().Value;
            }
        }

        public IntRange BlockIndexRangeAtStart
        {
            get
            {
                if (!HasFreeBlocksAtStartOfPage)
                {
                    return null;
                }
                return _freeBlockIndexRanges[0];
            }
        }

        /// <summary>
        ///     Gets or sets whether the AMap page has free blocks at the end. This is required for partial allocation on multiple pages.
        /// </summary>
        public bool HasFreeBlocksAtEndOfPage
        {
            get
            {
                return _hasFreeBlocksAtEndOfPage;
            }
        }

        public abstract IPageTrailer PageTrailer { get; }
        
        /// <summary>
        ///     Gets or sets whether the AMap page has free blocks at the end. This is required for partial allocation on multiple pages.
        /// </summary>
        public bool HasFreeBlocksAtStartOfPage
        {
            get
            {
                return _hasFreeBlocksAtStartOfPage;
            }
        }

        /// <summary>
        ///     Gets whether the page has pending changes.
        /// </summary>
        /// <remarks>
        ///     The initial value is false.
        ///     Each allocation sets the value to changed.
        ///     Read an existing page changes the flag to false.
        /// </remarks>
        public bool HasChanged
        {
            get
            {
                return _hasChanged;
            }
        }

        /// <summary>
        ///     Allocate the specified block allocation from the page.
        /// </summary>
        /// <param name="blockAllocation"></param>
        /// <remarks>
        ///     If the requested allocation is already partially allocated, there should be space available at the start to be able to allocate the 
        ///     rest of the space.  
        ///     Check the Free block index ranges by size.
        ///     The allocation should take into account page allocations, where the start position of the page should be divideable by a certain number,
        ///     normally 512. 
        /// </remarks>
        public void Allocate(BlockAllocationDefinition blockAllocation)
        {
            
            int unallocatedBlockCount = blockAllocation.GetUnallocatedBlockCount();

            foreach (var freeBlockIndexRange in _freeBlockIndexRanges.Values)
            {             
                if (freeBlockIndexRange.Count >= unallocatedBlockCount)
                {
                    if (blockAllocation.StartPositionDivideable != blockAllocation.UnitSize)
                    {
                        int startBlockIndexDivider = blockAllocation.StartPositionDivideable /
                                            blockAllocation.UnitSize;

                        int startBlockIndexModulo = freeBlockIndexRange.Minimum % startBlockIndexDivider;

                        if (startBlockIndexModulo != 0)
                        {
                            freeBlockIndexRange.Minimum += startBlockIndexDivider - startBlockIndexModulo;
                        }

                        if (freeBlockIndexRange.Count < unallocatedBlockCount)
                        {
                            continue;
                        }
                    }

                    Allocate(blockAllocation, freeBlockIndexRange, unallocatedBlockCount);
                    
                    return;
                }
            }
        }

        /// <summary>
        ///     Allocates all available free blocks on the AMap page.
        /// </summary>
        internal void AllocateAllFree()
        {
            var toAllocate = new List<IntRange>();
            toAllocate.AddRange(FreeBlockIndexRanges.Values);
            foreach (var freeBlockIndexRange in toAllocate)
            {
                AllocateBlockIndexes(freeBlockIndexRange.Minimum,freeBlockIndexRange.Maximum);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="blockAllocation"></param>
        /// <param name="freeBlockIndexRange"></param>
        /// <param name="unallocatedBlockCount"></param>
        /// <remarks>
        ///     Allocate in AMap.
        ///     Update the free block index cache. If it completely fills the block range, then remove.
        ///     If not update the free block indey range.
        /// </remarks>
        private void Allocate(BlockAllocationDefinition blockAllocation, IntRange freeBlockIndexRange, int unallocatedBlockCount)
        {
            int startBlockIndex = freeBlockIndexRange.Minimum;
            int endBlockIndex = startBlockIndex + unallocatedBlockCount-1;
            AllocateBlockIndexes(startBlockIndex, endBlockIndex);
            blockAllocation.Allocated = true;
            //this._freeBlockIndexRanges.Remove(freeBlockIndexRange.Minimum);
            //if (freeBlockIndexRange.Count != unallocatedBlockCount)
            //{
            //    this.FreeBlockIndexRanges.Add(endBlockIndex + 1, new IntRange(endBlockIndex + 1,freeBlockIndexRange.Maximum));
            //}

            blockAllocation.AMapPageBlockIndexMap.Add(AMapPageIndex, new Range<int>(startBlockIndex, endBlockIndex));


        }
        
        /// <summary>
        ///     Allocates the relative (within the AMap page byte coverage) byte offset range.
        /// </summary>
        /// <param name="start">The start of the bytes offset.</param>
        /// <param name="end"></param>
        public void AllocateByteOffset(long start, long end)
        {
            if (start % _aMapPageConfiguration.AMapAllocationSize != 0)
            {
                throw new ArgumentException(string.Format("start should be divideable by {0}", _aMapPageConfiguration.AMapAllocationSize));
            }

            if (end % _aMapPageConfiguration.AMapAllocationSize != 0)
            {
                throw new ArgumentException(string.Format("end should be divideable by {0}", _aMapPageConfiguration.AMapAllocationSize));
            }

            int startBlockIndex = Convert.ToInt32(start / _aMapPageConfiguration.AMapAllocationSize);
            int endBlockIndex = Convert.ToInt32(end / _aMapPageConfiguration.AMapAllocationSize);

            AllocateBlockIndexes(startBlockIndex, endBlockIndex);
        }

        /// <summary>
        ///     Allocates the specified range of blockindexes.
        /// </summary>
        /// <param name="startBlockIndex">The start index of block.</param>
        /// <param name="endBlockIndex">The end (last) index of block</param>
        public void AllocateBlockIndexes(int startBlockIndex, int endBlockIndex)
        {
            for (int blockIndex = startBlockIndex; blockIndex <= endBlockIndex; blockIndex++)
            {
                SetBlockAllocation(blockIndex, true);
            }


            AllocateUpdateFreeBlockRanges(startBlockIndex,endBlockIndex);

            _hasChanged = true;
        }

        public bool GetBlockAllocation(int blockIndex)
        {
            return rgbAMapBits[blockIndex];
        }

        public int[] GetAllocatedBlockIndexes()
        {
            var result = new List<int>();
            for (int blockIndex = 0; blockIndex < _aMapPageConfiguration.PageDataSize * 8; blockIndex++)
            {
                if (GetBlockAllocation(blockIndex))
                {
                    result.Add(blockIndex);
                }
            }
            return result.ToArray();
        }

        public int GetFreeBlockIndexCount()
        {
            return GetFreeBlockIndexes().Length;
        }

        public int[] GetFreeBlockIndexes()
        {
            var result = new List<int>();
            for (int blockIndex = 0; blockIndex < _aMapPageConfiguration.PageDataSize * 8; blockIndex++)
            {
                if (!GetBlockAllocation(blockIndex))
                {
                    result.Add(blockIndex);
                }
            }
            return result.ToArray();
        }

        public int GetLargestFreeSlotSize()
        {
            int largestSize = 0;
            foreach (var freeBlockIndexRangeStartIndex in FreeBlockIndexRanges.Keys)
            {
                if (_freeBlockIndexRanges[freeBlockIndexRangeStartIndex].Count > largestSize)
                {
                    largestSize = _freeBlockIndexRanges[freeBlockIndexRangeStartIndex].Count;
                }
            }

            return largestSize;
        }

        public bool IsRelativeByteOffsetFullyAllocated(long start, long end)
        {
            if (start % _aMapPageConfiguration.AMapAllocationSize != 0 || end % _aMapPageConfiguration.AMapAllocationSize != 0)
            {
                throw new ArgumentException(string.Format("start and end should be divideable by {0}", _aMapPageConfiguration.AMapAllocationSize));
            }

            int startBlockIndex = Convert.ToInt32(start / _aMapPageConfiguration.AMapAllocationSize);
            int endBlockIndex = Convert.ToInt32(end / _aMapPageConfiguration.AMapAllocationSize);

            for (int blockIndex = startBlockIndex; blockIndex < endBlockIndex; blockIndex++)
            {
                if (!GetBlockAllocation(blockIndex))
                {
                    return false;
                }
            }
            return true;
        }
        
        /// <summary>
        ///     Sets the allocation status of the specified block index.
        /// </summary>
        /// <param name="blockIndex"></param>
        /// <param name="isAllocated"></param>
        /// <remarks>
        ///     Update the flags which indicate whether the AMap page has free block at the start or the end.
        /// </remarks>
        private void SetBlockAllocation(int blockIndex, bool isAllocated)
        {
            rgbAMapBits[blockIndex] = isAllocated;
        }

        internal void AllocateBlock(int blockIndex)
        {
            SetBlockAllocation(blockIndex, true);
            if (blockIndex == 0)
            {
                _hasFreeBlocksAtStartOfPage = false;   
            }

            if (blockIndex == _aMapPageConfiguration.NumberOfBlockAllocationOnPage - 1)
            {
                _hasFreeBlocksAtEndOfPage = false;
            }

            AllocateUpdateFreeBlockRanges(blockIndex);
            
        }

        /// <summary>
        ///     Updates free block ranges after an allocation.
        /// </summary>
        /// <param name="blockIndex"></param>
        private void AllocateUpdateFreeBlockRanges(int blockIndex)
        {
            foreach (var freeBlockIndexRangeKey in FreeBlockIndexRanges.Keys)
            {
                if (FreeBlockIndexRanges[freeBlockIndexRangeKey].ContainsValue(blockIndex))
                {
                    var freeBlockIndexRange = new IntRange(FreeBlockIndexRanges[freeBlockIndexRangeKey]);
                    FreeBlockIndexRanges.Remove(freeBlockIndexRangeKey);

                    if (freeBlockIndexRange.Minimum == blockIndex)
                    {
                        freeBlockIndexRange.Minimum++;
                        FreeBlockIndexRanges.Add(freeBlockIndexRange.Minimum,freeBlockIndexRange);
                        return;
                    }

                    if (freeBlockIndexRange.Maximum == blockIndex)
                    {
                        freeBlockIndexRange.Maximum--;
                        FreeBlockIndexRanges.Add(freeBlockIndexRange.Minimum, freeBlockIndexRange);
                        return;
                    }

                    var freeBlockIndexRange1 = new IntRange(freeBlockIndexRange.Minimum, blockIndex-1);
                    var freeBlockIndexRange2 = new IntRange(blockIndex+1, freeBlockIndexRange.Maximum);

                    FreeBlockIndexRanges.Add(freeBlockIndexRange1.Minimum, freeBlockIndexRange1);
                    FreeBlockIndexRanges.Add(freeBlockIndexRange2.Minimum, freeBlockIndexRange2);

                    return;
                }
            }    
        }

        private void AllocateUpdateFreeBlockRanges(int startBlockIndex, int endBlockIndex)
        {
            var overlappingRanges = new SortedList<int, IntRange>();
            foreach (var freeBlockIndexRangeKey in FreeBlockIndexRanges.Keys)
            {
                if (
                    FreeBlockIndexRanges[freeBlockIndexRangeKey].Overlaps(
                        new IntRange(startBlockIndex, endBlockIndex)))
                {
                    overlappingRanges.Add(freeBlockIndexRangeKey, FreeBlockIndexRanges[freeBlockIndexRangeKey]);
                    
                }
            }

            if (overlappingRanges.Count == 0)
            {
                return;
            }
            overlappingRanges.Keys.ForEach(x=> FreeBlockIndexRanges.Remove(x));

            int freeOverlappingBlockIndexRangesMinimum = overlappingRanges.Keys.First();
            int freeOverlappingBlockIndexRangesMaximum = overlappingRanges[overlappingRanges.Keys.Last()].Maximum;
            if (freeOverlappingBlockIndexRangesMinimum > startBlockIndex)
            {
                FreeBlockIndexRanges.Add(freeOverlappingBlockIndexRangesMinimum, new IntRange(freeOverlappingBlockIndexRangesMinimum,startBlockIndex-1));    
            }

            if (freeOverlappingBlockIndexRangesMaximum > endBlockIndex)
            {
                FreeBlockIndexRanges.Add(endBlockIndex + 1, new IntRange(endBlockIndex +1, freeOverlappingBlockIndexRangesMaximum));
            }

        }

        public long GetFreeSpaceBytes()
        {
            return GetFreeBlockIndexCount() * _aMapPageConfiguration.AMapAllocationSize;
            //return this.FreeBlockIndexRanges.Values.Select(x => x.Count).Sum() * this._aMapPageConfiguration.AMapAllocationSize;          
        }

        internal void UnallocateBlock(int blockIndex)
        {
            if (blockIndex == 0)
            {
                _hasFreeBlocksAtStartOfPage = true;
            }

            if (blockIndex == _aMapPageConfiguration.NumberOfBlockAllocationOnPage - 1)
            {
                _hasFreeBlocksAtEndOfPage = true;
            }
            UnallocateUpdateFreeBlockRanges(blockIndex);
            SetBlockAllocation(blockIndex, false);
        }

        private void UnallocateUpdateFreeBlockRanges(int blockIndex)
        {
            if (FreeBlockIndexRanges.Count == 0)
            {
                FreeBlockIndexRanges.Add(blockIndex, new IntRange(blockIndex, blockIndex));
                return;
            }

            foreach (var freeBlockIndexRangeKey in FreeBlockIndexRanges.Keys)
            {
                //Extend existing free block ranges
                if (FreeBlockIndexRanges[freeBlockIndexRangeKey].Minimum - 1 == blockIndex)
                {
                    FreeBlockIndexRanges[freeBlockIndexRangeKey].Minimum = blockIndex;
                    return;
                }

                if (FreeBlockIndexRanges[freeBlockIndexRangeKey].Maximum + 1 == blockIndex)
                {
                    FreeBlockIndexRanges[freeBlockIndexRangeKey].Maximum = blockIndex;
                    return;
                }
            }

            FreeBlockIndexRanges.Add(blockIndex, new IntRange(blockIndex, blockIndex));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startBlockIndex"></param>
        /// <param name="endBlockIndex"></param>
        /// <remarks>
        ///     Look for overlapping free block index ranges.
        ///     If there are no overlapping ranges then add the block index range to unallocate as a new free block index range.
        ///     If there are one or more overlapping, then remove those, and create a new one with the smalles minimum and largest maximum.
        /// </remarks>
        private void UnallocateUpdateFreeBlockRanges(int startBlockIndex, int endBlockIndex)
        {
            var overlappingRanges = new SortedList<int,IntRange>();
            foreach (var freeBlockIndexRangeKey in FreeBlockIndexRanges.Keys)
            {
                if (
                    FreeBlockIndexRanges[freeBlockIndexRangeKey].Overlaps(
                        new IntRange(startBlockIndex, endBlockIndex)))
                {
                    overlappingRanges.Add(freeBlockIndexRangeKey, FreeBlockIndexRanges[freeBlockIndexRangeKey]);
                }
            }

            if (overlappingRanges.Count == 0)
            {
                FreeBlockIndexRanges.Add(startBlockIndex, new IntRange(startBlockIndex, endBlockIndex));
            }
            else
            {
                
                int newFreeBlockIndexRangeMaximum = FreeBlockIndexRanges[overlappingRanges.Keys.Last()].Maximum;
                overlappingRanges.Keys.ForEach(x => FreeBlockIndexRanges.Remove(x));
                overlappingRanges.Add(startBlockIndex, new IntRange(startBlockIndex, endBlockIndex));
                int newFreeBlockIndexRangeMinimum = overlappingRanges.Keys.First();
                var newFreeBlockIndexRange = new IntRange(newFreeBlockIndexRangeMinimum, newFreeBlockIndexRangeMaximum);

                FreeBlockIndexRanges.Add(newFreeBlockIndexRange.Minimum, newFreeBlockIndexRange);
            }
            
        }

        internal void UnallocateBlockIndexes(int startBlockIndex, int endBlockIndex)
        {

            for (int blockIndex = endBlockIndex; blockIndex >= startBlockIndex; blockIndex--)
            {
                SetBlockAllocation(blockIndex, false);
            }

            // The page has to be written, or the freed space stays allocated in the file while the header says it is
            // free. The cache of free ranges is not updated: the space is not reused in this session, and the cache is
            // built from the bits when the file is opened.
            _hasChanged = true;
        }

        /// <summary>
        ///     Reads the AMap page from the specified reader.
        /// </summary>
        /// <param name="reader"></param>
        /// <remarks>
        ///     Set the changed state to false by default.
        ///     After reading the free block index ranges are not set. We have to set it.
        /// </remarks>
        public virtual void Read(BinaryReader reader)
        {
            _hasChanged = false;
            //TODO Handle non contigous ranges
            var allocatedBlockIndexes = GetAllocatedBlockIndexes();
            if (allocatedBlockIndexes.Length > 0)
            {
                foreach (int blockIndex in allocatedBlockIndexes)
                {
                    //TODO Not performant
                    AllocateUpdateFreeBlockRanges(blockIndex);
                }
                //TODO Range allocation does not work
                //this.AllocateUpdateFreeBlockRanges(allocatedBlockIndexes[0], allocatedBlockIndexes[allocatedBlockIndexes.Length - 1]);
            }
            
        }

        public abstract void Write(BinaryWriter writer);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <remarks>
        ///     The bits in a byte should be reversed before writing and reading. 
        /// </remarks>
        public byte[] GetPageDataToWrite()
        {
            var value = rgbAMapBits.GetByteArray();
            Reverse(value);
            return value;
        }

        protected void Reverse(byte[] value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                value[i] = BitManipulation.ReverseBits(value[i]);
            }
        }
    }
}
