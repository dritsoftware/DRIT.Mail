using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DRIT.Mail.Pst.NDBLayer;
using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
using DRIT.Mail.Pst.PhysicalLayout;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    [TestClass]
    public class BtPagesManagerTests
    {
        [TestMethod]
        public void Build()
        {
            var value1 = new byte[] { 1, 2, 3, 4 };
            var value2 = new byte[] { 5, 6, 7, 8 };
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, value1);
                file.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, value2);

                file.NodeDatabase.BtPagesManager.BuildBTPages();
            }
        }

        [TestMethod]
        public void Replace_Block()
        {
            var value1 = new byte[] { 1, 2, 3, 4 };
            var value2 = new byte[] { 5, 6, 7, 8 };
            var value3 = new byte[] { 5, 6, 7, 8, 9 };
            using (var stream = new MemoryStream())
            {
                var originalFile = PstFile.CreateBlank(stream);

                originalFile.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, value1);
                originalFile.NodeDatabase.AddNodeWithData(NidType.NID_TYPE_INTERNAL, value2);

                originalFile.Write();

                var readFile = new PstFile(stream);

                var node = readFile.NodeDatabase.GetNode(0x8021).Value;
                var bbtEntry = node.Block;
                Assert.AreEqual(8, bbtEntry.BlockReference.BlockIdValue);
                Assert.AreEqual(18432,bbtEntry.BlockReference.Position);
                Assert.AreEqual(4,bbtEntry.Size);
                Assert.IsTrue(readFile.Allocator.AMap.IsAbsoluteByteOffsetFullyAllocated(18432,18432+64));

                readFile.NodeDatabase.SetNodeData( readFile.NodeDatabase.GetNode(0x8021).Value, value3);
                readFile.Write();

                var changedFile = new PstFile(stream);
                var changedNode = changedFile.NodeDatabase.GetNode(0x8021).Value;
                var changedBbtEntry = changedNode.Block;
                Assert.AreEqual(20, changedBbtEntry.BlockReference.BlockIdValue);
                Assert.AreEqual(18560, changedBbtEntry.BlockReference.Position);
                Assert.AreEqual(5, changedBbtEntry.Size);
                Assert.IsFalse(changedFile.Allocator.AMap.IsAbsoluteByteOffsetFullyAllocated(18432, 18432 + 64),"Replaced block allocation is not freed.");
            }
        }

        [TestMethod]
        public void Build_Two_Level_Pages()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                for (int i = 0; i < 1000; i++)
                {
                    var blockIdValue = file.NodeDatabase.AllocateNextBlockId();

                    IBBTEntry entry = file.NodeDatabase.CreateBBTEntry(blockIdValue, i, 64);
                    entry.ReferenceCount = 3;
                    entry.UnalignedBlockSize = 64;

                    file.NodeDatabase.Blocks.Add(blockIdValue,entry);
                }

                file.NodeDatabase.BtPagesManager.BuildBTPages();

                Assert.AreNotEqual(0, file.NodeDatabase.BtPagesManager.BbtRootPage.SubPages.Count);
                Assert.AreNotEqual(0, file.NodeDatabase.BtPagesManager.BbtRootPage.SubPages[0].SubPages.Count);
            }
        }

        [TestMethod]
        public void Build_Three_Level_Pages()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                for (int i = 0; i < 15000; i++)
                {
                    var blockIdValue = file.NodeDatabase.AllocateNextBlockId();

                    IBBTEntry entry = file.NodeDatabase.CreateBBTEntry(blockIdValue, i, 64);
                    entry.ReferenceCount = 3;
                    entry.UnalignedBlockSize = 64;

                    file.NodeDatabase.Blocks.Add(blockIdValue, entry);
                }

                file.NodeDatabase.BtPagesManager.BuildBTPages();

                Assert.AreNotEqual(0, file.NodeDatabase.BtPagesManager.BbtRootPage.SubPages.Count);
                Assert.AreNotEqual(0, file.NodeDatabase.BtPagesManager.BbtRootPage.SubPages[0].SubPages.Count);
                Assert.AreNotEqual(0, file.NodeDatabase.BtPagesManager.BbtRootPage.SubPages[0].SubPages[0].SubPages.Count);
            }
        }

        [TestMethod]
        public void BuildNodeBtPages_MultipleNodes_BuildsCorrectTree()
        {
            using (var stream = new MemoryStream())
            {
                var file = PstFile.CreateBlank(stream);

                for (int i = 0; i < 2000; i++)
                {
                    file.NodeDatabase.AddNode(NidType.NID_TYPE_INTERNAL);
                }

                file.NodeDatabase.BtPagesManager.BuildBTPages();

                Assert.IsNotNull(file.NodeDatabase.BtPagesManager.NbtRootPage);
                Assert.AreNotEqual(0, file.NodeDatabase.BtPagesManager.NbtRootPage.SubPages.Count);
            }
        }
    }
}
