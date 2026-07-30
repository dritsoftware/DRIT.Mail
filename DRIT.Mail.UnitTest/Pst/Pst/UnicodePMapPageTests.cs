namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using System.IO;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodePMapPageTests
    {
        [TestMethod]
        public void SinglePageAllocations()
        {
            var pmapPage = new UnicodePMapPage();
            pmapPage.SetPageAllocation(0, true);
            pmapPage.SetPageAllocation(1, true);
            pmapPage.SetPageAllocation(496, true);
            pmapPage.SetPageAllocation(AbstractPMapPage.PageDataSize * 8 - 1, true);

            Assert.IsTrue(pmapPage.GetPageAllocation(0));
            Assert.IsTrue(pmapPage.GetPageAllocation(1));
            Assert.IsFalse(pmapPage.GetPageAllocation(2));
            Assert.IsTrue(pmapPage.GetPageAllocation(496));
            Assert.IsTrue(pmapPage.GetPageAllocation(AbstractPMapPage.PageDataSize * 8 - 1));

            //Assert.IsTrue(pmapPage.IsRelativeByteOffsetFullyAllocated(0, 128));
        }

        [TestMethod]
        public void OffsetAllocations()
        {
            var pmapPage = new UnicodePMapPage();
            pmapPage.AllocateByteOffset(0, 512);
            pmapPage.AllocateByteOffset(34816, 35328);

            Assert.IsTrue(pmapPage.IsRelativeByteOffsetFullyAllocated(0, 512));
            Assert.IsTrue(pmapPage.IsRelativeByteOffsetFullyAllocated(34816, 35328));
        }

        [TestMethod]
        public void Write_Read()
        {
            var pmapPage = new UnicodePMapPage();
            pmapPage.AllocateByteOffset(0, 512);
            pmapPage.AllocateByteOffset(34816, 35328);

            var actual = new UnicodePMapPage();
            using (var stream = new MemoryStream())
            {
                pmapPage.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.IsTrue(pmapPage.IsRelativeByteOffsetFullyAllocated(0, 512));
            Assert.IsTrue(pmapPage.IsRelativeByteOffsetFullyAllocated(34816, 35328));
        }
    }
}


