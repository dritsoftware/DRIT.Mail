namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class DensityListPageEntryTests
    {
        [TestMethod]
        public void Construct()
        {
            var entry = new DensityListPageEntry(0);

            entry.PageNumber = 1;
            entry.FreeSlots = 2;

            Assert.AreEqual(1U, entry.PageNumber);
            Assert.AreEqual(2U, entry.FreeSlots);
        }
    }
}
