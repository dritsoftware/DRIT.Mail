namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.DataStructures;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AMapTests
    {
        private IAllocator _allocator;

        private AllocatorConfiguration _allocatorConfiguration;

        private Root _root;

        [TestInitialize]
        public void TestInitialize()
        {
            this._allocatorConfiguration = new AllocatorConfiguration(new PstSettings());
            this._allocatorConfiguration.PstSettings.PageSize = 512;
            this._allocatorConfiguration.FirstAMapPageAbsolutePosition = 0x4400;
            this._allocator = new StubAllocator();
            this._root = new Root();
        }

        [TestMethod]
        public void Construct()
        {
            var amap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());
            Assert.IsNotNull(amap.FirstAMapPage);
            Assert.AreEqual(1, amap.Pages.Count);
        }

        [TestMethod]
        public void Allocate_Page()
        {
            var amap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());
            var allocation1 = new BlockAllocationDefinition(512);
            var allocation2 = new BlockAllocationDefinition(512);
            amap.Allocate(allocation1);
            amap.Allocate(allocation2);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocation1.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 512, allocation1.AbsoluteOffset.Maximum);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 512, allocation2.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 1024, allocation2.AbsoluteOffset.Maximum);
        }

        [TestMethod]
        public void Allocate_Blocks_8_8()
        {
            var amap = new AMap(this._allocator,this._allocatorConfiguration, this._root, new UnicodePstFactory());
            var allocation1 = new BlockAllocationDefinition(8);
            var allocation2 = new BlockAllocationDefinition(8);
            amap.Allocate(allocation1);
            amap.Allocate(allocation2);

            Assert.AreEqual(0, allocation1.AMapPageBlockIndexMap[0].Minimum);
            Assert.AreEqual(0, allocation1.AMapPageBlockIndexMap[0].Maximum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocation1.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 64, allocation1.AbsoluteOffset.Maximum);

            Assert.AreEqual(1, allocation2.AMapPageBlockIndexMap[0].Minimum);
            Assert.AreEqual(1, allocation2.AMapPageBlockIndexMap[0].Maximum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 64, allocation2.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 128, allocation2.AbsoluteOffset.Maximum);

            Assert.AreEqual(1,amap.GetAllocatedOffsetPairs().Count);
        }

        [TestMethod]
        public void Allocate_Blocks_1_65()
        {
            var amap = new AMap(this._allocator,this._allocatorConfiguration, this._root, new UnicodePstFactory());
            var allocation1 = new BlockAllocationDefinition(1);
            var allocation2 = new BlockAllocationDefinition(65);
            amap.Allocate(allocation1);
            amap.Allocate(allocation2);

            Assert.AreEqual(0, allocation1.AMapPageBlockIndexMap[0].Minimum);
            Assert.AreEqual(0, allocation1.AMapPageBlockIndexMap[0].Maximum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocation1.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 64, allocation1.AbsoluteOffset.Maximum);

            Assert.AreEqual(1, allocation2.AMapPageBlockIndexMap[0].Minimum);
            Assert.AreEqual(2, allocation2.AMapPageBlockIndexMap[0].Maximum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 64, allocation2.AbsoluteOffset.Minimum);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 192, allocation2.AbsoluteOffset.Maximum);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Allocate_too_large()
        {
            var amap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());
            var allocation1 = new BlockAllocationDefinition(300000);
            amap.Allocate(allocation1);
        }

        [TestMethod]
        public void GetAllocatedOffsetPairs()
        {
            var amap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());

            amap.FirstAMapPage.AllocateBlockIndexes(0,2);
            amap.FirstAMapPage.AllocateBlockIndexes(6, 8);

            var allocatedOffsetPairs = amap.GetAllocatedOffsetPairs();
            Assert.AreEqual(2, allocatedOffsetPairs.Count);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocatedOffsetPairs[0][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 128, allocatedOffsetPairs[0][1]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 384, allocatedOffsetPairs[1][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 512, allocatedOffsetPairs[1][1]);
        }

        [TestMethod]
        public void GetAllocationIndexes()
        {
            var amap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());
            var allocationIndexes = amap.GetAllocationIndexes(60962816, 60963327);

        }

        [TestMethod]
        public void IsAbsoluteByteOffsetFullyAllocated()
        {
            var amap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());

            amap.FirstAMapPage.AllocateBlockIndexes(0, 2);
            amap.FirstAMapPage.AllocateBlockIndexes(6, 8);

            Assert.IsTrue(amap.IsAbsoluteByteOffsetFullyAllocated(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 128));
            Assert.IsTrue(amap.IsAbsoluteByteOffsetFullyAllocated(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 384, this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 512));
        }

        [TestMethod]
        public void Write_Read_Page_Unicode()
        {
            var amap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());
            amap.FirstAMapPage.AllocateBlockIndexes(0, 2);
            amap.FirstAMapPage.AllocateBlockIndexes(6, 8);

            var actualAMap = new AMap(this._allocator, this._allocatorConfiguration, this._root, new UnicodePstFactory());
            using (var stream = new MemoryStream())
            {
                amap.WriteChangedPages(stream);
                stream.Position = 0;
                actualAMap.ReadFirstPage(stream);
            }

            var allocatedOffsetPairs = actualAMap.GetAllocatedOffsetPairs();
            Assert.AreEqual(2, allocatedOffsetPairs.Count);

            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition, allocatedOffsetPairs[0][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 128, allocatedOffsetPairs[0][1]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 384, allocatedOffsetPairs[1][0]);
            Assert.AreEqual(this._allocatorConfiguration.FirstAMapPageAbsolutePosition + 512, allocatedOffsetPairs[1][1]);
        }
    }
}
