namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PMapTests
    {
        private IAllocator _allocator;

        private AllocatorConfiguration _allocatorConfiguration;

        private Root _root;

        [TestInitialize]
        public void TestInitialize()
        {
            this._allocator = new StubAllocator();
            this._allocatorConfiguration = new AllocatorConfiguration(new PstSettings());
            this._allocatorConfiguration.PstSettings.PageSize = 512;
            this._allocatorConfiguration.FirstAMapPageAbsolutePosition = 0x4400;

            this._root = new Root();
        }

        [TestMethod]
        public void Construct()
        {
            var amap = new PMap(this._allocator, this._allocatorConfiguration,this._root,new UnicodeAllocatorFactory());
            Assert.IsNotNull(amap.FirstPMapPage);
            Assert.AreEqual(1, amap.Pages.Count);
        }

        [TestMethod]
        public void Allocate_Two_Pages()
        {
            var pMap = new PMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodeAllocatorFactory());
            var allocation1 = new PageAllocation(512);
            var allocation2 = new PageAllocation(512);
            pMap.Allocate(allocation1);
            pMap.Allocate(allocation2);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocation1.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 512, allocation1.AbsoluteOffset.Maximum);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 512, allocation2.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 1024, allocation2.AbsoluteOffset.Maximum);
        }

        [TestMethod]
        public void GetAllocatedOffsetPairs()
        {
            var pMap = new PMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodeAllocatorFactory());

            pMap.FirstPMapPage.AllocatePageIndexes(0, 2);
            pMap.FirstPMapPage.AllocatePageIndexes(6, 8);

            var allocatedOffsetPairs = pMap.GetAllocatedOffsetPairs();
            Assert.AreEqual(2, allocatedOffsetPairs.Count);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocatedOffsetPairs[0][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 1024, allocatedOffsetPairs[0][1]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 3072, allocatedOffsetPairs[1][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 4096, allocatedOffsetPairs[1][1]);
        }

        [TestMethod]
        public void Write_Read_Page_Unicode()
        {
            var pMap = new PMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodeAllocatorFactory());
            pMap.FirstPMapPage.AllocatePageIndexes(0, 2);
            pMap.FirstPMapPage.AllocatePageIndexes(6, 8);

            var actualPMap = new PMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodeAllocatorFactory());
            using (var stream = new MemoryStream())
            {
                pMap.WriteAllPages(stream);
                stream.Position = 0;
                actualPMap.ReadFirstPage(stream);
            }

            var allocatedOffsetPairs = actualPMap.GetAllocatedOffsetPairs();
            Assert.AreEqual(2, allocatedOffsetPairs.Count);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocatedOffsetPairs[0][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 1024, allocatedOffsetPairs[0][1]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 3072, allocatedOffsetPairs[1][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 4096, allocatedOffsetPairs[1][1]);
        }

        [TestMethod]
        public void Write_Read_MultiPage_Unicode()
        {
            var pMap = new PMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodeAllocatorFactory());
            var allocation1 = new PageAllocation(2032128);
            pMap.Allocate(allocation1);

            var actualPMap = new PMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodeAllocatorFactory());
            using (var stream = new MemoryStream())
            {
                pMap.WriteAllPages(stream);
                stream.Position = 0;
                actualPMap.ReadAllPagesAfterFirst(stream);
            }

            Assert.AreEqual(2, actualPMap.Pages.Count);
        }
    }
}
