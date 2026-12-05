using System.Collections.Generic;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.Shared;

    internal interface IAllocator
    {
        AMap AMap { get; }

        /// <summary>
        ///     Allocates the specified size of bytes.
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        BlockAllocationDefinition Allocate(int size);

        /// <summary>
        ///     Gets the number of bytes one bit of the allocation map stands for: the unit blocks are aligned to.
        /// </summary>
        int AllocationUnitSize { get; }

        /// <summary>
        ///     Allocates the specified size of bytes starting from the specified position.
        /// </summary>
        /// <param name="size"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        BlockAllocationDefinition Allocate(int size, long position);

        long AllocatePage();

        void AllocatePage(long position);

        IDensityList DensityList { get; }

        void ReadDensityList();

        void Free(long absoluteOffset, int size);

        void FreePage(long absoluteOffset);

        List<InformationPageAllocation> InformationPageAllocations { get; }

        /// <summary>
        ///     Returns whether the specified position in the file is an AMap, PMap or other allocation page.
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        bool IsAllocationPage(long position);

        void OnAllocationPagesAddedForBytesRange(Range<long> bytesRange);

        PMap PMap { get; }

        void ReadFirstPages();

        void ReadAllPagesAfterFirst();

        void Write();
    }
}
