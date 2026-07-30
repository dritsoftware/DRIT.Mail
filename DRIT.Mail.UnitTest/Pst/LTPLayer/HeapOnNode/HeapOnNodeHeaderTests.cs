namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.IO;

    using DRIT.Mail.Pst.LTPLayer;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class HeapOnNodeHeaderTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var header = new HeapOnNodeHeader();
            header.ibHnpm = 0x00EC;
            header.bSig = 0xEC;
            header.bClientSig = HeapClientSignature.PropertyContext;
            header.hidUserRoot = 0x00000020;
            header.SetHeapFillLevel(HeapFillLevel.HeapFillEmpty, 0);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill1, 1);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill2, 2);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill3, 3);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill4, 4);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill5, 5);
            header.SetHeapFillLevel(HeapFillLevel.HeapFill6, 6);
            header.SetHeapFillLevel(HeapFillLevel.HeapFillFull, 7);

            var actual = new HeapOnNodeHeader();

            using (var stream = new MemoryStream())
            {
                header.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x00EC, header.ibHnpm);
            Assert.AreEqual(0xEC, header.bSig);
            Assert.AreEqual(HeapClientSignature.PropertyContext, header.bClientSig);
            Assert.AreEqual(0x00000020U, header.hidUserRoot.Value);
            Assert.AreEqual(HeapFillLevel.HeapFillEmpty, header.GetHeapFillLevel(0));
            Assert.AreEqual(HeapFillLevel.HeapFill1, header.GetHeapFillLevel(1));
            Assert.AreEqual(HeapFillLevel.HeapFill2, header.GetHeapFillLevel(2));
            Assert.AreEqual(HeapFillLevel.HeapFill3, header.GetHeapFillLevel(3));
            Assert.AreEqual(HeapFillLevel.HeapFill4, header.GetHeapFillLevel(4));
            Assert.AreEqual(HeapFillLevel.HeapFill5, header.GetHeapFillLevel(5));
            Assert.AreEqual(HeapFillLevel.HeapFill6, header.GetHeapFillLevel(6));
            Assert.AreEqual(HeapFillLevel.HeapFillFull, header.GetHeapFillLevel(7));
        }
    }
}
