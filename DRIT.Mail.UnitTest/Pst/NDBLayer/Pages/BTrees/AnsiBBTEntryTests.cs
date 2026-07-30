namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiBBTEntryTests
    {
        [TestMethod]
        public void Construct_bid_size()
        {
            var entry = new AnsiBBTEntry(0x4, 156);

            Assert.AreEqual((ushort)0x4U, entry.@ref.bid);
            Assert.AreEqual(156, entry.Size);

            Assert.AreEqual(AnsiBBTEntry.AnsiBBTEntrySize, entry.GetEntrySize());
        }

        [TestMethod]
        public void Construct_bid_ib_size()
        {
            var entry = new AnsiBBTEntry(0x4, 18944, 156);

            Assert.AreEqual((ushort)0x4U, entry.@ref.bid);
            Assert.AreEqual(18944, entry.@ref.ib);
            Assert.AreEqual(18944U, entry.GetBlockStartPosition());
            Assert.AreEqual(156, entry.Size);

            Assert.AreEqual("Page BID: 0x4, IB: 18944", entry.ToString());
        }

        [TestMethod]
        public void BlockSignature()
        {
            var entry = new AnsiBBTEntry(0x4, 19456, 156);
            Assert.AreEqual(0x4C04U, entry.GetBlockSignature());
            Assert.AreEqual("0x4C04", entry.GetHexBlockSignature());
        }

        [TestMethod]
        public void BlockSize()
        {
            Assert.AreEqual(192, new AnsiBBTEntry(0x4, 128).AlignedBlockSize);
            Assert.AreEqual(192, new AnsiBBTEntry(0x4, 156).AlignedBlockSize);
        }
    }
}
