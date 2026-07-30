namespace DRIT.Mail.Pst.UnitTest.LTPLayer.HeapOnNode
{
    using System.IO;

    using DRIT.Mail.Pst.LTPLayer;
    using DRIT.Mail.Pst.LTPLayer.HeapOnNode;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class HeapOnNodePageHeaderTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var header = new HeapOnNodePageHeader();
            header.ibHnpm = 0x00EC;

            var actual = new HeapOnNodePageHeader();

            using (var stream = new MemoryStream())
            {
                header.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(0x00EC, header.ibHnpm);
        }
    }
}
