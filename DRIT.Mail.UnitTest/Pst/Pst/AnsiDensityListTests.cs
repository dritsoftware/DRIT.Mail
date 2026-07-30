namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiDensityListTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var page = new AnsiDensityList();
            page.bFlags = 1;
            page.cEntDList = 2;
            page.ulCurrentPage = 3U;
            page.rgDListPageEnt.Add(new DensityListPageEntry(4U));
            page.rgDListPageEnt.Add(new DensityListPageEntry(5U));

            page.AnsiPageTrailer.ptype = PageType.ptypeDL;
            page.AnsiPageTrailer.ptypeRepeat = PageType.ptypeDL;
            page.AnsiPageTrailer.wSig = ushort.MaxValue;
            page.AnsiPageTrailer.crc = uint.MaxValue;
            page.AnsiPageTrailer.bid.Value = uint.MaxValue;

            var actual = new AnsiDensityList();
            using (var stream = new MemoryStream())
            {
                page.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            Assert.AreEqual(1, actual.bFlags);
            Assert.AreEqual(2, actual.cEntDList);
            Assert.AreEqual(3U, actual.ulCurrentPage);
            Assert.AreEqual(2, actual.rgDListPageEnt.Count);
            Assert.AreEqual(4U, actual.rgDListPageEnt[0].Value);
            Assert.AreEqual(5U, actual.rgDListPageEnt[1].Value);

            Assert.AreEqual(PageType.ptypeDL, actual.AnsiPageTrailer.ptype);
            Assert.AreEqual(PageType.ptypeDL, actual.AnsiPageTrailer.ptypeRepeat);
            Assert.AreEqual(ushort.MaxValue, actual.AnsiPageTrailer.wSig);
            Assert.AreEqual(uint.MaxValue, actual.AnsiPageTrailer.crc);
            Assert.AreEqual(uint.MaxValue, actual.AnsiPageTrailer.bid.Value);
        }
    }
}
