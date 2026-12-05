namespace DRIT.Mail.Pst.UnitTest.LTPLayer.BTreeOnHeap
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.LTPLayer.BTreeOnHeap;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A BTH is written as leaf allocations plus as many index levels as the number of leaves needs. The entries are
    ///     written in key order, and a count that is an exact multiple of the leaf capacity leaves no empty leaf.
    /// </summary>
    [TestClass]
    public class BTreeOnHeapLevelsTests
    {
        // With 64 byte allocations a leaf of 2 byte keys and 8 byte data holds 6 entries, an index allocation 10 records.
        private const int SmallAllocationSize = 64;

        private const int EntriesPerLeaf = 6;

        private const int RecordsPerIndexAllocation = 10;

        private static BTreeOnHeapReaderWriter Create(PstFile file, out Node node)
        {
            node = file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
            var bth = BTreeOnHeapReaderWriter.Create(file.NodeDatabase, node, 2, 8);
            bth.HeapOnNode.HeapOnNodeConfiguration.MaximumAllocationSize = SmallAllocationSize;
            return bth;
        }

        private static BTreeOnHeapReaderWriter WriteAndReadBack(PstFile file, Node node, BTreeOnHeapReaderWriter written)
        {
            written.Write();

            var heap = new HeapOnNodeReaderWriter(file.NodeDatabase, node);
            heap.Read(file.GetDataBlockStream());
            var read = new BTreeOnHeapReaderWriter(heap);
            read.Read();
            return read;
        }

        private static void Check(int count, int expectedIndexLevels, bool descending = false)
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);
                Node node;
                var bth = Create(file, out node);
                var ids = Enumerable.Range(1, count);
                foreach (int i in descending ? ids.Reverse() : ids)
                {
                    bth.AddEntry(BitConverter.GetBytes((ushort)i), BitConverter.GetBytes((long)i * 7));
                }

                var read = WriteAndReadBack(file, node, bth);

                Assert.AreEqual(expectedIndexLevels, read.BTHHeader.bIdxLevels, "index levels");
                Assert.AreEqual(0, file.ValidationResults.Issues.Count, "read issues");
                Assert.AreEqual(count, read.DataEntries.Count);

                var keysInFileOrder = read.DataEntries.Keys.Select(k => (int)BitConverter.ToUInt16(k, 0)).ToList();
                CollectionAssert.AreEqual(Enumerable.Range(1, count).ToList(), keysInFileOrder, "keys in ascending order");
                foreach (var entry in read.DataEntries)
                {
                    Assert.AreEqual((long)BitConverter.ToUInt16(entry.Key, 0) * 7, BitConverter.ToInt64(entry.Value.Data, 0));
                }
            }
        }

        [TestMethod]
        public void Write_OneLeaf_HasNoIndexLevel()
        {
            Check(EntriesPerLeaf, 0);
        }

        [TestMethod]
        public void Write_CountThatIsAMultipleOfTheLeafCapacity_LeavesNoEmptyLeaf()
        {
            // This count made the writer fail: it created an empty trailing leaf and then read its first entry.
            Check(EntriesPerLeaf * 4, 1);
            Check(EntriesPerLeaf * RecordsPerIndexAllocation, 1);
        }

        [TestMethod]
        public void Write_OneMoreThanAFullIndexAllocation_AddsALevel()
        {
            Check(EntriesPerLeaf * RecordsPerIndexAllocation + 1, 2);
        }

        [TestMethod]
        public void Write_ManyEntries_WritesAsManyIndexLevelsAsNeeded()
        {
            // 400 entries: 67 leaves, 7 allocations on level 1, the root above them.
            Check(400, 2);
            // 1,000 entries: 167 leaves, 17 allocations on level 1, 2 on level 2, the root above them.
            Check(1000, 3);
        }

        [TestMethod]
        public void Write_EntriesAddedInDescendingOrder_AreWrittenInAscendingOrder()
        {
            Check(200, 2, descending: true);
        }
    }
}
