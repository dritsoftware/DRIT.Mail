namespace DRIT.Mail.Pst.UnitTest.NDBLayer.DataStructures
{
    using DRIT.Mail.Pst.NDBLayer.DataStructures;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeBlockIDTests
    {
        [TestMethod]
        public void Create()
        {
            var blockId0 = UnicodeBlockID.CreateWithBidIndex(0); 
            var blockId1 = UnicodeBlockID.CreateWithBidIndex(1);
            var blockId2 = UnicodeBlockID.CreateWithBidIndex(2);

            Assert.AreEqual(0x0U, blockId0.Value);
            Assert.AreEqual(0x4U, blockId1.Value);
            Assert.AreEqual(0x8U, blockId2.Value);
        }

        [TestMethod]
        public void PageBid()
        {
            var pageBid251 = new UnicodeBlockID(0x251);
            Assert.AreEqual(148,pageBid251.BidIndex);
            Assert.IsTrue(pageBid251.IsA);

            var pageBid14C = new UnicodeBlockID(0x14C);
            Assert.AreEqual(83, pageBid14C.BidIndex);
            Assert.IsFalse(pageBid14C.IsA);

            var pageBid14D = new UnicodeBlockID(0x14D);
            Assert.AreEqual(83, pageBid14D.BidIndex);
            Assert.IsTrue(pageBid14D.IsA);
        }

        [TestMethod]
        public void PageBid_BlockBTPage()
        {
            var pageBid533 = new UnicodeBlockID(0x533);
            Assert.IsTrue(pageBid533.IsA);

            var pageBid52C = new UnicodeBlockID(0x52C);
            Assert.IsFalse(pageBid52C.IsA);


            var pageBid552 = new UnicodeBlockID(0x552);
            Assert.IsFalse(pageBid552.IsA);


            var pageBid23E1 = new UnicodeBlockID(0x23E1);
            Assert.AreEqual(2296, pageBid23E1.BidIndex);
            Assert.IsTrue(pageBid23E1.IsA);
            Assert.IsFalse(pageBid23E1.IsInternal);

            var pageBid237B = new UnicodeBlockID(0x237B);
            Assert.AreEqual(2270, pageBid237B.BidIndex);
            Assert.IsTrue(pageBid23E1.IsA);
            Assert.IsFalse(pageBid23E1.IsInternal);

            var pageBid4794 = new UnicodeBlockID(0x4794);
            Assert.AreEqual(4581, pageBid4794.BidIndex);
            //Assert.IsTrue(pageBid4794.IsA);
            //Assert.IsFalse(pageBid4794.IsInternal);
        }

        [TestMethod]
        public void PageBid_EmptyInbox()
        {
            var pageBid145 = new UnicodeBlockID(0x145);
            Assert.AreEqual(81, pageBid145.BidIndex);
            Assert.IsTrue(pageBid145.IsA);
            Assert.IsFalse(pageBid145.IsInternal);

            var pageBid8D = new UnicodeBlockID(0x8D);
            Assert.AreEqual(35, pageBid8D.BidIndex);
            Assert.IsTrue(pageBid8D.IsA);
            Assert.IsFalse(pageBid8D.IsInternal);

            var pageBidAA = new UnicodeBlockID(0xAA);
            Assert.AreEqual(42, pageBidAA.BidIndex);
            //Assert.IsTrue(pageBidAA.IsA);
            //Assert.IsFalse(pageBidAA.IsInternal);

            var pageBidBC = new UnicodeBlockID(0xBC);
            Assert.AreEqual(35, pageBid8D.BidIndex);
            //Assert.IsTrue(pageBidBC.IsA);
            Assert.IsFalse(pageBidBC.IsInternal);
            #region BBT Pages

            var pageBidC9 = new UnicodeBlockID(0xC9);
            Assert.AreEqual(50, pageBidC9.BidIndex);
            Assert.IsTrue(pageBidC9.IsA);

            var pageBid14B = new UnicodeBlockID(0x14B);
            Assert.AreEqual(82, pageBid14B.BidIndex);
            Assert.IsTrue(pageBid14B.IsA);

            #endregion

            var pageBid14C = new UnicodeBlockID(0x14C);
            Assert.AreEqual(83, pageBid14C.BidIndex);
            Assert.IsFalse(pageBid14C.IsA);
            Assert.IsFalse(pageBid14C.IsInternal);

            var pageBid146 = new UnicodeBlockID(0x146);
            Assert.AreEqual(81, pageBid146.BidIndex);
            Assert.IsFalse(pageBid146.IsA);
            Assert.IsTrue(pageBid146.IsInternal);
        }
    }
}
