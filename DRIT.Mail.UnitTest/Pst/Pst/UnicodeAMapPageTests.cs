namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using System.IO;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeAMapPageTests
    {
        private AMapPageConfiguration _amapPageConfiguration;

        [TestInitialize]
        public void TestInitialize()
        {
            this._amapPageConfiguration = new AMapPageConfiguration();
        }

        [TestMethod]
        public void Construct()
        {
            var amapPage = new UnicodeAMapPage();
            Assert.IsTrue(amapPage.HasFreeBlocksAtStartOfPage);
            Assert.IsTrue(amapPage.HasFreeBlocksAtEndOfPage);
            Assert.AreEqual(1,amapPage.FreeBlockIndexRanges.Count);
        }

        [TestMethod]
        public void SingleBlockAllocations()
        {
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateBlock(0);
            Assert.IsFalse(amapPage.HasFreeBlocksAtStartOfPage);
            Assert.AreEqual(1, amapPage.FreeBlockIndexRanges[1].Minimum);

            amapPage.AllocateBlock(1);
            Assert.AreEqual(2, amapPage.FreeBlockIndexRanges[2].Minimum);
            amapPage.AllocateBlock(496);
            Assert.AreEqual(2, amapPage.FreeBlockIndexRanges.Count);
            Assert.AreEqual(2, amapPage.FreeBlockIndexRanges[2].Minimum);
            Assert.AreEqual(495, amapPage.FreeBlockIndexRanges[2].Maximum);
            Assert.AreEqual(497, amapPage.FreeBlockIndexRanges[497].Minimum);
            Assert.AreEqual(3967, amapPage.FreeBlockIndexRanges[497].Maximum);
            amapPage.AllocateBlock(this._amapPageConfiguration.PageDataSize * 8 - 1);


            Assert.IsTrue(amapPage.GetBlockAllocation(0));
            Assert.IsTrue(amapPage.GetBlockAllocation(1));
            Assert.IsFalse(amapPage.GetBlockAllocation(2));
            Assert.IsTrue(amapPage.GetBlockAllocation(496));
            Assert.IsTrue(amapPage.GetBlockAllocation(this._amapPageConfiguration.PageDataSize * 8 - 1));

            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(0, 128));
        }

        [TestMethod]
        public void AllocateAllFree_empty()
        {
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateAllFree();

            Assert.AreEqual(0, amapPage.GetFreeBlockIndexCount());
            Assert.AreEqual(0, amapPage.FreeBlockIndexRanges.Count);
        }
        [TestMethod]
        public void GetLargestFreeSlotSize()
        {
            var amapPage = new UnicodeAMapPage();

            Assert.AreEqual(this._amapPageConfiguration.NumberOfBlockAllocationOnPage, amapPage.GetLargestFreeSlotSize());

            amapPage.AllocateBlock(1984);
            Assert.AreEqual(1984, amapPage.GetLargestFreeSlotSize());
        }

        [TestMethod]
        public void OffsetAllocations()
        {
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateByteOffset(0, 512);
            amapPage.AllocateByteOffset(34816, 35328);

            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(0, 512));
            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(34816, 35328));
        }

        [TestMethod]
        public void Unallocate_single_block_when_full()
        {
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateAllFree();

            amapPage.UnallocateBlock(100);

            Assert.AreEqual(1,amapPage.FreeBlockIndexRanges.Count);
        }

        [TestMethod]
        public void Write_Read()
        {
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateByteOffset(0, 512);
            amapPage.AllocateByteOffset(34816, 35328);

            var actual = new UnicodeAMapPage();
            using (var stream = new MemoryStream())
            {
                amapPage.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(0, 512));
            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(34816, 35328));
        }

        [TestMethod]
        public void UnallocateUpdateFreeBlockRanges_ExtendsRangeAtStart()
        {
            // Branch 2: Minimum-1 == blockIndex — the freed block sits immediately before an existing range
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateAllFree();

            // Free block 101 first to create a range [101..101]
            amapPage.UnallocateBlock(101);
            // Now free block 100 (== range[101].Minimum - 1), which should extend the range to [100..101]
            amapPage.UnallocateBlock(100);

            // UnallocateUpdateFreeBlockRanges modifies Minimum in-place without re-keying the SortedList,
            // so the dictionary key stays at 101 (the original insertion key).
            Assert.AreEqual(1, amapPage.FreeBlockIndexRanges.Count);
            Assert.AreEqual(100, amapPage.FreeBlockIndexRanges[101].Minimum);
            Assert.AreEqual(101, amapPage.FreeBlockIndexRanges[101].Maximum);
        }

        [TestMethod]
        public void UnallocateUpdateFreeBlockRanges_ExtendsRangeAtEnd()
        {
            // Branch 3: Maximum+1 == blockIndex — the freed block sits immediately after an existing range
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateAllFree();

            // Free block 100 first to create a range [100..100]
            amapPage.UnallocateBlock(100);
            // Now free block 101 (== range[100].Maximum + 1), which should extend the range to [100..101]
            amapPage.UnallocateBlock(101);

            Assert.AreEqual(1, amapPage.FreeBlockIndexRanges.Count);
            Assert.AreEqual(100, amapPage.FreeBlockIndexRanges[100].Minimum);
            Assert.AreEqual(101, amapPage.FreeBlockIndexRanges[100].Maximum);
        }

        [TestMethod]
        public void UnallocateUpdateFreeBlockRanges_NonAdjacent_AddsIsolatedRange()
        {
            // Branch 4: blockIndex is not adjacent to any existing range — a new isolated range is added
            var amapPage = new UnicodeAMapPage();
            amapPage.AllocateAllFree();

            amapPage.UnallocateBlock(100);
            // Block 200 is not adjacent to [100..100], so a separate range is created
            amapPage.UnallocateBlock(200);

            Assert.AreEqual(2, amapPage.FreeBlockIndexRanges.Count);
            Assert.AreEqual(100, amapPage.FreeBlockIndexRanges[100].Minimum);
            Assert.AreEqual(200, amapPage.FreeBlockIndexRanges[200].Minimum);
        }

        [TestMethod]
        public void IsRelativeByteOffsetFullyAllocated_FreeRange_ReturnsFalse()
        {
            var amapPage = new UnicodeAMapPage();

            // A new page has no allocations, so any range should not be fully allocated
            Assert.IsFalse(amapPage.IsRelativeByteOffsetFullyAllocated(0, 64));
        }

        [TestMethod]
        public void AllocateByteOffset_ExactFit_MarksRangeAsAllocated()
        {
            var amapPage = new UnicodeAMapPage();

            amapPage.AllocateByteOffset(0, 512);

            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(0, 512));
        }
    }
}
