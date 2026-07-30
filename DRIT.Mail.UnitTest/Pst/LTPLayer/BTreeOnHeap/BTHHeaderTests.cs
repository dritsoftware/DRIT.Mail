namespace DRIT.Mail.Pst.UnitTest.LTPLayer.BTreeOnHeap
{
    using System.IO;
    using DRIT.Mail.Pst.LTPLayer.BTreeOnHeap;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class BTHHeaderTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var header = new BTHHeader();
            header.bType = (byte)HeapClientSignature.BTreeOnHeap;
            header.cbKey = 8;
            header.cbEnt = 32;
            header.bIdxLevels = 1;
            header.hidRoot.Value = 0x40;

            var actual = new BTHHeader();

            using (var stream = new MemoryStream())
            {
                header.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(HeapClientSignature.BTreeOnHeap, (HeapClientSignature)header.bType);
            Assert.AreEqual(8, header.cbKey);
            Assert.AreEqual(32, header.cbEnt);
            Assert.AreEqual(1, header.bIdxLevels);
            Assert.AreEqual(0x40U, header.hidRoot.Value);
        }
    }
}
