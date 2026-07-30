namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class HeapOnNodeBitmapHeaderTests
    {
        [TestMethod]
        public void FillLevel_Initial()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.rgbFillLevel = new uint[16];
            for (int i = 0; i < 128; i++)
            {
                Assert.AreEqual(HeapFillLevel.HeapFillEmpty,header.GetHeapFillLevel(i));
            }
        }

        [TestMethod]
        public void FillLevel()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.rgbFillLevel = new uint[16];
    
            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 1);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill2, 2);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill3, 3);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill4, 4);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill5, 5);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill6, 6);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill7, 7);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill8, 8);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill9, 9);

            this.AssertFillLevel(header);
        }

        [TestMethod]
        public void Write_Read()
        {
            var header = new HeapOnNodeBitmapHeader();
            header.rgbFillLevel = new uint[16];
            header.ibHnpm = 0x00EC;

            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 1);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill2, 2);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill3, 3);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill4, 4);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill5, 5);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill6, 6);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill7, 7);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill8, 8);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill9, 9);

            var actual = new HeapOnNodeBitmapHeader();

            using (var stream = new MemoryStream())
            {
                header.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x00EC, actual.ibHnpm);
            this.AssertFillLevel(actual);
        }

        private void AssertFillLevel(HeapOnNodeBitmapHeader header)
        {
            Assert.AreEqual(HeapFillLevel.HeapFill1, header.GetHeapFillLevel(1));
            Assert.AreEqual(HeapFillLevel.HeapFill2, header.GetHeapFillLevel(2));
            Assert.AreEqual(HeapFillLevel.HeapFill3, header.GetHeapFillLevel(3));
            Assert.AreEqual(HeapFillLevel.HeapFill4, header.GetHeapFillLevel(4));
            Assert.AreEqual(HeapFillLevel.HeapFill5, header.GetHeapFillLevel(5));
            Assert.AreEqual(HeapFillLevel.HeapFill6, header.GetHeapFillLevel(6));
            Assert.AreEqual(HeapFillLevel.HeapFill7, header.GetHeapFillLevel(7));
            Assert.AreEqual(HeapFillLevel.HeapFill8, header.GetHeapFillLevel(8));
            Assert.AreEqual(HeapFillLevel.HeapFill9, header.GetHeapFillLevel(9));
        }
    }
}
