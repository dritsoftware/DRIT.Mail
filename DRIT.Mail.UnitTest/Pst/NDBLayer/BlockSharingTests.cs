namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using System;
    using System.IO;
    using System.Linq;

    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using DRIT.Mail.Pst.Shared.Algorithms;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     Nodes whose data is the same share one data block; nodes whose data only has the same CRC do not.
    /// </summary>
    [TestClass]
    public class BlockSharingTests
    {
        private static byte[] Data(int seed, int length)
        {
            var data = new byte[length];
            new Random(seed).NextBytes(data);
            return data;
        }

        /// <summary>
        ///     Returns the four bytes that, appended to the prefix, give the data the CRC of the target data. The CRC is
        ///     linear in the appended bits, so the bytes are found by solving a 32 by 32 system over GF(2).
        /// </summary>
        private static byte[] WithSameCrc(byte[] prefix, byte[] target)
        {
            uint wanted = Crc32.Compute(target);
            Func<uint, uint> crcWith = bits =>
            {
                var data = new byte[prefix.Length + 4];
                Array.Copy(prefix, data, prefix.Length);
                for (int i = 0; i < 4; i++)
                {
                    data[prefix.Length + i] = (byte)(bits >> (8 * i));
                }

                return Crc32.Compute(data);
            };

            uint baseCrc = crcWith(0);
            var columns = new uint[32];
            for (int bit = 0; bit < 32; bit++)
            {
                columns[bit] = crcWith(1u << bit) ^ baseCrc;
            }

            // Solve sum(x_bit * columns[bit]) = wanted ^ baseCrc.
            uint goal = wanted ^ baseCrc;
            var rows = new uint[32];
            var solutionOf = new uint[32];
            int rank = 0;
            for (int bit = 0; bit < 32; bit++)
            {
                uint vector = columns[bit];
                uint combination = 1u << bit;
                for (int r = 0; r < rank; r++)
                {
                    uint lead = rows[r] & ~(rows[r] - 1);
                    if ((vector & lead) != 0)
                    {
                        vector ^= rows[r];
                        combination ^= solutionOf[r];
                    }
                }

                if (vector != 0)
                {
                    rows[rank] = vector;
                    solutionOf[rank] = combination;
                    rank++;
                }
            }

            uint x = 0;
            for (int r = 0; r < rank; r++)
            {
                uint lead = rows[r] & ~(rows[r] - 1);
                if ((goal & lead) != 0)
                {
                    goal ^= rows[r];
                    x ^= solutionOf[r];
                }
            }

            Assert.AreEqual(0u, goal, "the CRC cannot be reached with four bytes");
            var result = new byte[prefix.Length + 4];
            Array.Copy(prefix, result, prefix.Length);
            for (int i = 0; i < 4; i++)
            {
                result[prefix.Length + i] = (byte)(x >> (8 * i));
            }

            Assert.AreEqual(wanted, Crc32.Compute(result));
            return result;
        }

        private static PstFile NewFile(MemoryStream stream)
        {
            return PstFile.CreateBlank(stream, new PstCreateArguments(ClientSignatureType.Pst, NdbVersion.Unicode) { Encryption = PstEncryption.None });
        }

        [TestMethod]
        public void Nodes_WithTheSameData_ShareOneBlock()
        {
            var stream = new MemoryStream();
            var data = Data(1, 300);
            using (var file = NewFile(stream))
            {
                var first = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var second = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(first, data);
                file.NodeDatabase.SetNodeData(second, data);

                Assert.AreEqual(first.BlockIdValue, second.BlockIdValue);
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                var nodes = file.NodeDatabase.Nodes.Values.Where(n => n.BlockIdValue != 0 && (n.Nid.Value & 0x1F) == 4).ToArray();
                Assert.AreEqual(2, nodes.Length);
                Assert.AreEqual(nodes[0].BlockIdValue, nodes[1].BlockIdValue);
                Assert.AreEqual(3, file.NodeDatabase.Blocks[nodes[0].BlockIdValue].ReferenceCount, "two references and one");
                foreach (var node in nodes)
                {
                    CollectionAssert.AreEqual(data, file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(node.Nid).Value));
                }
            }
        }

        [TestMethod]
        public void NodeThatSharesItsBlock_WhenItsDataIsReplaced_LeavesTheOtherNodeIntact()
        {
            var shared = Data(5, 300);
            var stream = new MemoryStream();
            using (var file = NewFile(stream))
            {
                var first = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var second = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(first, shared);
                file.NodeDatabase.SetNodeData(second, shared);
                file.NodeDatabase.SetNodeData(first, Data(6, 400));
                file.Write();
            }

            AssertBothNodesAreReadable(stream.ToArray(), shared, 400);
        }

        [TestMethod]
        public void NodeThatSharesItsBlock_WhenRemoved_LeavesTheOtherNodeIntact()
        {
            var shared = Data(10, 300);
            var stream = new MemoryStream();
            using (var file = NewFile(stream))
            {
                var first = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var second = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(first, shared);
                file.NodeDatabase.SetNodeData(second, shared);
                file.NodeDatabase.RemoveNode(first.Nid);
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                var nodes = file.NodeDatabase.Nodes.Values.Where(n => n.BlockIdValue != 0 && (n.Nid.Value & 0x1F) == 4).ToArray();
                Assert.AreEqual(1, nodes.Length);
                CollectionAssert.AreEqual(shared, file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(nodes[0].Nid).Value));
            }
        }

        [TestMethod]
        public void FileOpenedForChange_WhoseNodesShareABlock_KeepsItWhenOneNodeIsRewritten()
        {
            var shared = Data(7, 300);
            var stream = new MemoryStream();
            using (var file = NewFile(stream))
            {
                var first = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var second = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var third = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(first, shared);
                file.NodeDatabase.SetNodeData(second, shared);
                file.NodeDatabase.SetNodeData(third, shared);
                file.Write();
            }

            var changed = new MemoryStream();
            var bytes = stream.ToArray();
            changed.Write(bytes, 0, bytes.Length);
            changed.Position = 0;
            using (var file = new PstFile(changed))
            {
                var nodes = file.NodeDatabase.Nodes.Values.Where(n => n.BlockIdValue != 0 && (n.Nid.Value & 0x1F) == 4).ToArray();
                Assert.AreEqual(3, nodes.Length);
                // Two of the three are rewritten, one after the other, and written; the third still refers to the block.
                file.NodeDatabase.SetNodeData(file.NodeDatabase.GetNode(nodes[0].Nid).Value, Data(8, 350));
                file.NodeDatabase.SetNodeData(file.NodeDatabase.GetNode(nodes[1].Nid).Value, Data(9, 360));
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(changed.ToArray())))
            {
                var nodes = file.NodeDatabase.Nodes.Values.Where(n => n.BlockIdValue != 0 && (n.Nid.Value & 0x1F) == 4).ToArray();
                var lengths = nodes.Select(n => file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(n.Nid).Value)).Select(d => d.Length).OrderBy(l => l).ToArray();
                CollectionAssert.AreEqual(new[] { 300, 350, 360 }, lengths);
                Assert.IsTrue(file.NodeDatabase.Blocks.ContainsKey(nodes.Single(n => file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(n.Nid).Value).Length == 300).BlockIdValue), "the shared block is still in the file");
                var references = file.NodeDatabase.GetBlockReferenceCounts();
                foreach (var entry in file.NodeDatabase.Blocks.Values)
                {
                    Assert.IsTrue(references.ContainsKey(entry.BlockReference.BlockIdValue), "no block is left that nothing refers to");
                    Assert.AreEqual(references[entry.BlockReference.BlockIdValue] + 1, (int)entry.ReferenceCount, "the count is the references and one");
                }
            }
        }

        private static void AssertBothNodesAreReadable(byte[] bytes, byte[] expectedShared, int expectedOtherLength)
        {
            using (var file = new PstFile(new MemoryStream(bytes)))
            {
                var nodes = file.NodeDatabase.Nodes.Values.Where(n => n.BlockIdValue != 0 && (n.Nid.Value & 0x1F) == 4).ToArray();
                Assert.AreEqual(2, nodes.Length);
                var contents = nodes.Select(n => file.NodeDatabase.GetBlockData(file.NodeDatabase.GetNode(n.Nid).Value)).ToArray();
                Assert.AreEqual(1, contents.Count(c => c.SequenceEqual(expectedShared)), "the node that was not rewritten");
                Assert.AreEqual(1, contents.Count(c => c.Length == expectedOtherLength), "the node that was rewritten");
            }
        }

        [TestMethod]
        public void Nodes_WhoseDataHasTheSameCrcButIsNotTheSame_DoNotShareABlock()
        {
            var stream = new MemoryStream();
            var first = Data(2, 200);
            var second = WithSameCrc(Data(3, 196), first);
            Assert.IsFalse(first.SequenceEqual(second));
            using (var file = NewFile(stream))
            {
                var nodeA = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var nodeB = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                var nodeC = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);
                file.NodeDatabase.SetNodeData(nodeA, first);
                file.NodeDatabase.SetNodeData(nodeB, second);
                file.NodeDatabase.SetNodeData(nodeC, first);

                Assert.AreNotEqual(nodeA.BlockIdValue, nodeB.BlockIdValue, "different data must not be shared");
                Assert.AreEqual(nodeA.BlockIdValue, nodeC.BlockIdValue, "the data that is the same still is");
                file.Write();
            }

            using (var file = new PstFile(new MemoryStream(stream.ToArray())))
            {
                var database = file.NodeDatabase;
                var contents = database.Nodes.Values.Where(n => n.BlockIdValue != 0 && (n.Nid.Value & 0x1F) == 4)
                    .Select(n => database.GetBlockData(database.GetNode(n.Nid).Value))
                    .ToArray();
                Assert.AreEqual(3, contents.Length);
                Assert.AreEqual(2, contents.Count(c => c.SequenceEqual(first)));
                Assert.AreEqual(1, contents.Count(c => c.SequenceEqual(second)));
            }
        }
    }
}
