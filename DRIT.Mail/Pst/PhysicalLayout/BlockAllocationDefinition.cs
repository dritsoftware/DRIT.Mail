namespace DRIT.Mail.Pst.PhysicalLayout
{
    using System;
    using System.Collections.Generic;
    using DRIT.Mail.Pst.Shared;

    internal class BlockAllocationDefinition
    {
        public const int BlockAllocationBytes = 64;

        private BlockAllocationDefinition(int unitSize, bool initialize)
        {
            AMapPageBlockIndexMap = new Dictionary<int, Range<int>>();
            AbsoluteOffset = new Range<long>();
            UnitSize = unitSize;
            StartPositionDivideable = unitSize;
        }

        private BlockAllocationDefinition():this(BlockAllocationBytes, true)
        {
        }

        public BlockAllocationDefinition(int size):this()
        {

            Size = size;
        }

        /// <param name="size">The number of bytes.</param>
        /// <param name="unitSize">The number of bytes one bit of the allocation map stands for (64, or 512 in Unicode 4K files).</param>
        public BlockAllocationDefinition(int size, int unitSize):this(unitSize, true)
        {
            Size = size;
        }

        public BlockAllocationDefinition(int size, long position):this(size)
        {
            AbsoluteOffset = new Range<long>(position,position + CalculateBlockSize(size)-1);
        }

        public BlockAllocationDefinition(int size, long position, int unitSize):this(size, unitSize)
        {
            AbsoluteOffset = new Range<long>(position,position + CalculateBlockSize(size, unitSize)-1);
        }

        /// <summary>
        ///     Gets the number of bytes one bit of the allocation map stands for.
        /// </summary>
        public int UnitSize { get; private set; }

        public BlockAllocationDefinition(bool allocated):this()
        {
            Allocated = allocated;            
        }

        public BlockAllocationDefinition(bool allocated,int pageIndex, int startBlockIndex, int endBlockIndex)
            : this(allocated)
        {
            AMapPageBlockIndexMap.Add(pageIndex, new Range<int>(startBlockIndex,endBlockIndex));
        }

        public bool Allocated { get; set; }

        /// <summary>
        ///     Gets whether the block allocation is partially allocated.
        /// </summary>
        public bool IsPartiallyAllocated
        {
            get
            {
                if (Allocated)
                {
                    if(AMapPageBlockIndexMap.Count >1)
                    {
                        return true;
                    }
                }
                else
                {
                    if (AMapPageBlockIndexMap.Count > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public int GetUnallocatedBlockCount()
        {
            int result = TotalBlockCount;

            foreach (var pageIndex in AMapPageBlockIndexMap.Keys)
            {
                var range = AMapPageBlockIndexMap[pageIndex];
                result = result - (range.Maximum - range.Minimum);
            }

            return result;
        }

        public int TotalBlockCount
        {
            get
            {
                return BlockSize / UnitSize;
            }
        }

        public int BlockSize
        {
            get
            {
                return Convert.ToInt32(CalculateBlockSize(Size, UnitSize));
            }
        }

        public static int CalculateBlockSize(int size)
        {
            return CalculateBlockSize(size, BlockAllocationBytes);
        }

        public static int CalculateBlockSize(int size, int unitSize)
        {
            if (size % unitSize == 0)
            {
                return size;
            }
            return (size / unitSize + 1) * unitSize;
        }

        /// <summary>
        ///     Gets or sets a value by what number the start position of the allocation should be divideable.
        /// </summary>
        /// <remarks>
        ///     Block allocation start positions are the multiplactions of 64. However page allocations should be the multiplication of 512.
        /// </remarks>
        public int StartPositionDivideable { get; set; }

        public int Size { get; set; }


        public Dictionary<int, Range<int>> AMapPageBlockIndexMap { get; set; }

        public Range<long> AbsoluteOffset { get; set; }
    }
}
