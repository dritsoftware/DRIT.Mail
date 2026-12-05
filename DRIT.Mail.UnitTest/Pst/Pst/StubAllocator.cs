using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DRIT.Mail.Pst.PhysicalLayout;
using DRIT.Mail.Pst.Shared;

namespace DRIT.Mail.Pst.UnitTest.Pst
{
    internal class StubAllocator : IAllocator
    {
        public AMap AMap { get; private set; }

        public int AllocationUnitSize { get { return 64; } }

        public BlockAllocationDefinition Allocate(int size)
        {
            throw new NotImplementedException();
        }

        public BlockAllocationDefinition Allocate(int size, long position)
        {
            throw new NotImplementedException();
        }

        public long AllocatePage()
        {
            // No-op for unit testing
            return 0;
        }

        public void AllocatePage(long position)
        {
            // No-op for unit testing
        }

        public IDensityList DensityList { get; private set; }
        public void ReadDensityList()
        {
            throw new NotImplementedException();
        }

        public void Free(long absoluteOffset, int size)
        {
            throw new NotImplementedException();
        }

        public void FreePage(long absoluteOffset)
        {
            throw new NotImplementedException();
        }

        public List<InformationPageAllocation> InformationPageAllocations { get; private set; }

        public bool IsAllocationPage(long position)
        {
            throw new NotImplementedException();
        }

        public void OnAllocationPagesAddedForBytesRange(Range<long> bytesRange)
        {
            
        }

        public PMap PMap { get; private set; }
        public void ReadFirstPages()
        {
            throw new NotImplementedException();
        }

        public void ReadAllPagesAfterFirst()
        {
            throw new NotImplementedException();
        }

        public void Write()
        {
            throw new NotImplementedException();
        }
    }
}
