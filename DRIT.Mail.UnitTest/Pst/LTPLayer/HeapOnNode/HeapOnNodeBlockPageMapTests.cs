namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class HeapOnNodeBlockPageMapTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var map = new HeapOnNodeBlockPageMap();
            map.cAlloc = 8;
            map.cFree = 0;
            map.rgibAlloc = new ushort[] { 12, 20, 108, 124, 140, 164, 188, 212, 236 };

            var actual = new HeapOnNodeBlockPageMap();

            using (var stream = new MemoryStream())
            {
                map.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(8, map.cAlloc);
            Assert.AreEqual(0, map.cFree);

            CollectionAssert.AreEqual(new ushort[] { 12, 20, 108, 124, 140, 164, 188, 212, 236 }, map.rgibAlloc);
        }
    }
}
