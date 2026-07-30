namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PageAllocationTests
    {
        

        [TestMethod]
        public void TotalPageCount()
        {
            Assert.AreEqual(1, new PageAllocation(512).TotalPageCount);
            Assert.AreEqual(2, new PageAllocation(1024).TotalPageCount);
            
        }
    }
}
