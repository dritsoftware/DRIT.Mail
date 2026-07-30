using DRIT.Mail.Pst.PhysicalLayout;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.Pst
{
    [TestClass]
    public class UnicodeAllocatorTests
    {
        [TestMethod]
        public void Construct_sets_information_page_allocations()
        {
            using (var file = PstFile.CreateBlank())
            {
                Assert.AreEqual(32524288,file.Allocator.InformationPageAllocations[0].AbsolutePositionRange.Minimum);
            } 
        }

        [TestMethod]
        public void AllocatePage_empty()
        {
            using (var file = PstFile.CreateBlank())
            {
                var position = file.Allocator.AllocatePage();
                Assert.AreEqual(0,position % 512);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        ///     
        /// </remarks>
        [TestMethod]
        public void AllocatePage_after_block()
        {
            using (var file = PstFile.CreateBlank())
            {
                var allocation = file.Allocator.Allocate(1);
                var position = file.Allocator.AllocatePage();
                Assert.AreEqual(0, position % 512);
            }
        }

        [TestMethod]
        public void Write_DoesNotThrow()
        {
            using (var file = PstFile.CreateBlank())
            {
                file.Allocator.Allocate(512);

                file.Allocator.Write();
            }
        }

        [TestMethod]
        public void Allocate_AtPosition_ReturnsAllocationAtRequestedOffset()
        {
            using (var file = PstFile.CreateBlank())
            {
                // Allocate a block to get a valid in-range position, then free it so we can
                // re-allocate at the same explicit position (exercises the Allocate(int,long) overload).
                var first = file.Allocator.Allocate(64);
                long targetPosition = first.AbsoluteOffset.Minimum;
                file.Allocator.Free(targetPosition, 64);

                var allocation = file.Allocator.Allocate(64, targetPosition);

                Assert.AreEqual(targetPosition, allocation.AbsoluteOffset.Minimum);
            }
        }

        [TestMethod]
        public void Free_AfterAllocate_DoesNotThrow()
        {
            using (var file = PstFile.CreateBlank())
            {
                var allocation = file.Allocator.Allocate(64);
                long position = allocation.AbsoluteOffset.Minimum;

                file.Allocator.Free(position, 64);
            }
        }
    }
}
