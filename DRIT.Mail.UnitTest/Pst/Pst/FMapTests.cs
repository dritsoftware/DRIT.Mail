namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.PhysicalLayout.Header;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class FMapTests
    {
        private AllocatorConfiguration _allocatorConfiguration;

        [TestInitialize]
        public void TestInitialize()
        {
            this._allocatorConfiguration = new AllocatorConfiguration(new PstSettings());
            this._allocatorConfiguration.PstSettings.PageSize = 512;
            this._allocatorConfiguration.FirstAMapPageAbsolutePosition = 0x4400;
        }

        [TestMethod]
        public void Set_Get_Header()
        {
            var header = new UnicodeHeader();
            var fmap = new FMap(header,this._allocatorConfiguration,new UnicodeAllocatorFactory());

            fmap.SetLongestNumberOfFreeSlots(0, 100);
            fmap.SetLongestNumberOfFreeSlots(127, 200);

            Assert.AreEqual(0, fmap.Pages.Count);

            Assert.AreEqual(100, fmap.GetLongestNumberOfFreeSlots(0));
            Assert.AreEqual(200, fmap.GetLongestNumberOfFreeSlots(127));
        }

        [TestMethod]
        public void Set_Get_One_Page()
        {
            var header = new UnicodeHeader();
            var fmap = new FMap(header, this._allocatorConfiguration, new UnicodeAllocatorFactory());

            fmap.SetLongestNumberOfFreeSlots(128, 100);
            fmap.SetLongestNumberOfFreeSlots(623, 200);

            Assert.AreEqual(1, fmap.Pages.Count);

            Assert.AreEqual(100, fmap.GetLongestNumberOfFreeSlots(128));
            Assert.AreEqual(200, fmap.GetLongestNumberOfFreeSlots(623));
        }
    }
}
