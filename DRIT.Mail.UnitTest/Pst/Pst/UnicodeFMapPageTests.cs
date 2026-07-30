namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using System.IO;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeFMapPageTests
    {
        [TestMethod]
        public void SingleBlockAllocations()
        {
            var fMapPage = new UnicodeFMapPage();
            fMapPage.SetLongestNumberOfFreeSlots(5, 20);
            fMapPage.SetLongestNumberOfFreeSlots(10, 30);
            
            Assert.AreEqual(20, fMapPage.GetLongestNumberOfFreeSlots(5));
            Assert.AreEqual(30, fMapPage.GetLongestNumberOfFreeSlots(10));
        }

        [TestMethod]
        public void Write_Read()
        {
            var fMapPage = new UnicodeFMapPage();
            fMapPage.SetLongestNumberOfFreeSlots(5, 20);
            fMapPage.SetLongestNumberOfFreeSlots(10, 30);

            var actual = new UnicodeFMapPage();
            using (var stream = new MemoryStream())
            {
                fMapPage.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(20, actual.GetLongestNumberOfFreeSlots(5));
            Assert.AreEqual(30, actual.GetLongestNumberOfFreeSlots(10));
        }
    }
}
