namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class BlockAllocationParameters
    {
        public BlockAllocationParameters(int unallocatedBlockCount)
        {
            ToAllocateStartBlockIndex = 0;
            ToAllocateEndBlockIndex = 0;
            FreeBlockCount = 0;
            UnallocatedBlockCount = unallocatedBlockCount;
        }

        public int ToCheckStartBlockIndex { get; set; }

        public int ToCheckEndBlockIndex { get; set; }

        public int ToAllocateStartBlockIndex { get; set; }

        public int ToAllocateEndBlockIndex { get; set; }

        public int FreeBlockCount { get; set; }

        public int UnallocatedBlockCount { get; set; }
    }
}
