namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Unicode4kPAGETRAILERTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var trailer = new Unicode4kPageTrailer();
            trailer.ptype = PageType.ptypeAMap;
            trailer.ptypeRepeat = PageType.ptypeAMap;
            trailer.wSig = ushort.MaxValue;
            trailer.crc = uint.MaxValue;
            trailer.bid.Value = ulong.MaxValue;

            var actual = new Unicode4kPageTrailer();

            using (var stream = new MemoryStream())
            {
                trailer.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(PageType.ptypeAMap, actual.ptype);
            Assert.AreEqual(PageType.ptypeAMap, actual.ptypeRepeat);
            Assert.AreEqual(ushort.MaxValue, actual.wSig);
            Assert.AreEqual(uint.MaxValue, actual.crc);
            Assert.AreEqual(ulong.MaxValue, actual.bid.Value);
        }
    }
}
