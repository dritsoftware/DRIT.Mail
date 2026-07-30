namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeBBTEntryTests
    {
        [TestMethod]
        public void Construct_bid_size()
        {
            var entry = new UnicodeBBTEntry(0x4, 156);

            Assert.AreEqual(0x4, entry.@ref.bid.BlockIdValue);
            Assert.AreEqual(156, entry.Size);

            Assert.AreEqual(UnicodeBBTEntry.UnicodeBBTEntrySize,entry.GetEntrySize());
        }

        [TestMethod]
        public void Construct_bid_ib_size()
        {
            var entry = new UnicodeBBTEntry(0x4, 18944, 156);

            Assert.AreEqual(0x4, entry.@ref.bid.BlockIdValue);
            Assert.AreEqual(18944, entry.@ref.ib);
            Assert.AreEqual(18944, entry.GetBlockStartPosition());
            Assert.AreEqual(156, entry.Size);

            Assert.AreEqual("Page BID: 0x4, IB: 18944", entry.ToString());
        }

        [TestMethod]
        public void BlockSignature()
        {
            var entry = new UnicodeBBTEntry(0x4, 19456, 156);
            Assert.AreEqual(0x4C04U, entry.GetBlockSignature());
            Assert.AreEqual("0x4C04", entry.GetHexBlockSignature());
        }

        [TestMethod]
        public void BlockSize()
        {
            Assert.AreEqual(192, new UnicodeBBTEntry(0x4, 128).AlignedBlockSize);
            Assert.AreEqual(192, new UnicodeBBTEntry(0x4, 156).AlignedBlockSize);
        }


    }
}
