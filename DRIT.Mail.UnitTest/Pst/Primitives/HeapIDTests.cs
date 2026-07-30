namespace DRIT.Mail.Pst.UnitTest.Primitives
{
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class HeapIDTests
    {
        [TestMethod]
        public void Construct()
        {
            Assert.AreEqual(32U, new HeapID(0, 1, 0).Value);
        }

        [TestMethod]
        public void GetHidType()
        {
            Assert.AreEqual(1U, HeapID.GetType(1));
            Assert.AreEqual(16U, HeapID.GetType(16));
            Assert.AreEqual(31U, HeapID.GetType(31));
            Assert.AreEqual(31U, HeapID.GetType(uint.MaxValue));
        }

        [TestMethod]
        public void GetHeapIndex()
        {
            Assert.AreEqual(1U, HeapID.GetHeapIndex(32));
            Assert.AreEqual(3U, HeapID.GetHeapIndex(96));
            Assert.AreEqual(2047U, HeapID.GetHeapIndex(uint.MaxValue));
            Assert.AreEqual(2047U, HeapID.GetHeapIndex(131040));
        }

        [TestMethod]
        public void SetHeapIndex()
        {
            Assert.AreEqual(32U, HeapID.SetHeapIndex(0, 1));
            Assert.AreEqual(96U, HeapID.SetHeapIndex(0, 3));
            Assert.AreEqual(65504U, HeapID.SetHeapIndex(0, 2047));
        }

        [TestMethod]
        public void GetBlockIndex()
        {
            Assert.AreEqual(0U, HeapID.GetHeapBlockIndex(65535U));
            Assert.AreEqual(65535U, HeapID.GetHeapBlockIndex(uint.MaxValue - 65535U));
            Assert.AreEqual(65535U, HeapID.GetHeapBlockIndex(uint.MaxValue));
        }


        [TestMethod]
        public void Type_Index_BlockIndex_32()
        {
            HeapID heapID = 32;


            Assert.AreEqual(0U, HeapID.GetType(heapID));
            Assert.AreEqual(1U, HeapID.GetHeapIndex(heapID));
            Assert.AreEqual(0U, HeapID.GetHeapBlockIndex(heapID));
        }

        [TestMethod]
        public void Type_Index_BlockIndex_96()
        {
            HeapID heapID = 96;


            Assert.AreEqual(0U, HeapID.GetType(heapID));
            Assert.AreEqual(3U, HeapID.GetHeapIndex(heapID));
            Assert.AreEqual(0U, HeapID.GetHeapBlockIndex(heapID));
        }

        [TestMethod]
        public void F80()
        {
            HeapID heapID = 0xF80;

            Assert.AreEqual(0U, HeapID.GetType(heapID));
            Assert.AreEqual(124U, HeapID.GetHeapIndex(heapID));
            Assert.AreEqual(0U, HeapID.GetHeapBlockIndex(heapID));
        }
    }
}
