using System.Linq;

namespace DRIT.Mail.Pst.UnitTest.NDBLayer
{
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.NDBLayer.Blocks;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeNodeTests
    {
        [TestMethod]
        public void Construct()
        {
            var nbtEntry = new UnicodeNbtEntry();
            nbtEntry.NidValue = 1;
            nbtEntry.BlockIdValue = 2;

            var node = new Node(nbtEntry);
            Assert.AreEqual(nbtEntry, node.NbtEntry);

            Assert.IsNull(node.Block);
        }

        [TestMethod]
        public void Add_Get_Block()
        {
            var nbtEntry = new UnicodeNbtEntry();
            nbtEntry.NidValue = 1;
            nbtEntry.BlockIdValue = 2;

            var node = new Node(nbtEntry);

            var bbtEntry = new UnicodeBBTEntry();
            bbtEntry.@ref.bid.Value = 1;
            bbtEntry.@ref.ib = 2;
            node.Block = bbtEntry;

            Assert.AreEqual(bbtEntry, node.Block);
        }

        [TestMethod]
        public void Add_Get_Block_Subnode()
        {
            var nbtEntry = new UnicodeNbtEntry();
            nbtEntry.NidValue = 1;
            nbtEntry.BlockIdValue = 2;

            var node = new Node(nbtEntry);

            var slEntry = new UnicodeSLEntry();
            slEntry.NidValue = 3;
            slEntry.BlockIdValue = 4;
            var subNode = new Subnode(slEntry,node);
            node.SubNodes.Add(3, subNode);

            var bbtEntry = new UnicodeBBTEntry();
            bbtEntry.@ref.bid.Value = 12;
            bbtEntry.@ref.ib = 22;

            subNode.Block = bbtEntry;

            Assert.AreEqual(bbtEntry, subNode.Block);
        }

        [TestMethod]
        public void GetFirstSubnodeByType()
        {
            var nbtEntry = new UnicodeNbtEntry();
            nbtEntry.NidValue = 1;
            nbtEntry.BlockIdValue = 2;

            var node = new Node(nbtEntry);

            var slEntry = new UnicodeSLEntry();
            slEntry.NidValue = 0x12D;
            slEntry.BlockIdValue = 4;
            var subNode = new Subnode(slEntry,node);
            node.SubNodes.Add(3, subNode);

            var actual = node.GetFirstSubnodeByType(NidType.NID_TYPE_HIERARCHY_TABLE);

            Assert.AreEqual(subNode, actual);
        }
    }
}
