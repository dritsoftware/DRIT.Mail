using System.IO;
using DRIT.Mail.Pst.PhysicalLayout;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DRIT.Mail.Pst.UnitTest.Pst
{
    [TestClass]
    public class AnsiAMapPageTests
    {
        private AMapPageConfiguration _amapPageConfiguration;

        [TestInitialize]
        public void TestInitialize()
        {
            this._amapPageConfiguration = new AMapPageConfiguration();
        }

        [TestMethod]
        public void SingleBlockAllocations()
        {
            var amapPage = new AnsiAMapPage();
            amapPage.AllocateBlock(0);
            amapPage.AllocateBlock(1);
            amapPage.AllocateBlock(496);
            amapPage.AllocateBlock(this._amapPageConfiguration.PageDataSize * 8 - 1);


            Assert.IsTrue(amapPage.GetBlockAllocation(0));
            Assert.IsTrue(amapPage.GetBlockAllocation(1));
            Assert.IsFalse(amapPage.GetBlockAllocation(2));
            Assert.IsTrue(amapPage.GetBlockAllocation(496));
            Assert.IsTrue(amapPage.GetBlockAllocation(this._amapPageConfiguration.PageDataSize * 8 - 1));

            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(0, 128));
        }

        [TestMethod]
        public void OffsetAllocations()
        {
            var amapPage = new AnsiAMapPage();
            amapPage.AllocateByteOffset(0, 512);
            amapPage.AllocateByteOffset(34816, 35328);

            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(0, 512));
            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(34816, 35328));
        }

        [TestMethod]
        public void Write_Read()
        {
            var amapPage = new AnsiAMapPage();
            amapPage.AllocateByteOffset(0, 512);
            amapPage.AllocateByteOffset(34816, 35328);

            var actual = new AnsiAMapPage();
            using (var stream = new MemoryStream())
            {
                amapPage.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(0, 512));
            Assert.IsTrue(amapPage.IsRelativeByteOffsetFullyAllocated(34816, 35328));
        }
    }
}
