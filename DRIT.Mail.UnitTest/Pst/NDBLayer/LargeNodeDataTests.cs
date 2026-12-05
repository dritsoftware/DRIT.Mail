namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Node data larger than one X block (about 8.3 MB in a Unicode file) is stored under an XX block. The data has
    ///     to come back unchanged, with its exact length, and the file has to describe it consistently.
    /// </summary>
    [TestClass]
    public class LargeNodeDataTests
    {
        private static readonly int XBlockCapacity = UnicodeXBlock.UnicodeXBlockMaximumCapacityBytes;

        private static byte[] Data(int length)
        {
            var data = new byte[length];
            new Random(2026).NextBytes(data);
            return data;
        }

        private static byte[] Write(byte[] data, out uint nid)
        {
            using (var stream = new MemoryStream())
            {
                var file = new PstFile(stream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                nid = node.NbtEntry.Nid.Value;
                file.NodeDatabase.SetNodeData(node, data);
                file.Write();
                return stream.ToArray();
            }
        }

        private static PstFile Reopen(byte[] bytes)
        {
            return new PstFile(new MemoryStream(bytes));
        }

        [TestMethod]
        public void NodeData_ExactlyOneXBlockCapacity_RoundTripsWithoutAnXXBlock()
        {
            uint nid;
            var data = Data(XBlockCapacity);
            var bytes = Write(data, out nid);

            var file = Reopen(bytes);
            var actual = file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(new NodeID { Value = nid }).Value);

            Assert.AreEqual(0, file.NodeDatabase.LargeBlocks.XxBlocks.Count);
            Assert.AreEqual(data.Length, actual.Length);
            Assert.IsTrue(data.SequenceEqual(actual));
        }

        [TestMethod]
        public void NodeData_OneByteOverTheXBlockCapacity_RoundTripsThroughAnXXBlock()
        {
            uint nid;
            var data = Data(XBlockCapacity + 1);
            var bytes = Write(data, out nid);

            var file = Reopen(bytes);
            var actual = file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(new NodeID { Value = nid }).Value);

            Assert.AreEqual(1, file.NodeDatabase.LargeBlocks.XxBlocks.Count);
            Assert.AreEqual(2, file.NodeDatabase.LargeBlocks.XBlocks.Count);
            Assert.AreEqual(data.Length, actual.Length, "The last X block must not pad the item.");
            Assert.IsTrue(data.SequenceEqual(actual));
            Assert.IsTrue(bytes.Length < data.Length + 2 * 1024 * 1024, "The file must not grow by a whole X block of padding.");
        }

        [TestMethod]
        public void NodeData_ThreeXBlocks_RoundTrips()
        {
            uint nid;
            var data = Data(2 * XBlockCapacity + 12345);
            var bytes = Write(data, out nid);

            var file = Reopen(bytes);
            var actual = file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(new NodeID { Value = nid }).Value);

            Assert.AreEqual(1, file.NodeDatabase.LargeBlocks.XxBlocks.Count);
            Assert.AreEqual(3, file.NodeDatabase.LargeBlocks.XBlocks.Count);
            Assert.AreEqual(data.Length, actual.Length);
            Assert.IsTrue(data.SequenceEqual(actual));
        }

        [TestMethod]
        public void NodeData_StoredUnderAnXXBlock_IsDescribedConsistently()
        {
            uint nid;
            var bytes = Write(Data(XBlockCapacity + 500000), out nid);

            var file = Reopen(bytes);
            var results = file.Validate();

            // The XX block, its X blocks and every data block are in the block B-tree, are allocated, and carry
            // the reference count of their references plus one.
            Assert.AreEqual(0, results.Issues.Count, string.Join("; ", results.Issues.Take(5).Select(i => i.Message)));
            var xx = file.NodeDatabase.LargeBlocks.XxBlocks.Single().Value;
            Assert.AreEqual((uint)(XBlockCapacity + 500000), (uint)xx.TotalBytes);
        }
    }
}
