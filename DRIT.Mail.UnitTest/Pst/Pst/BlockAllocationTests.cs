namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class BlockAllocationTests
    {
        [TestMethod]
        public void BlockSize()
        {
            Assert.AreEqual(64, new BlockAllocationDefinition(64).BlockSize);
            Assert.AreEqual(128, new BlockAllocationDefinition(128).BlockSize);
            Assert.AreEqual(64, new BlockAllocationDefinition(1).BlockSize);
            Assert.AreEqual(128, new BlockAllocationDefinition(65).BlockSize);
        }

        [TestMethod]
        public void TotalBlockCount()
        {
            Assert.AreEqual(1, new BlockAllocationDefinition(64).TotalBlockCount);
            Assert.AreEqual(2, new BlockAllocationDefinition(128).TotalBlockCount);
            Assert.AreEqual(1, new BlockAllocationDefinition(1).TotalBlockCount);
            Assert.AreEqual(2, new BlockAllocationDefinition(65).TotalBlockCount);
        }
    }
}
