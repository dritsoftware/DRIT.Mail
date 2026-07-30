namespace DRIT.Mail.Pst.UnitTest.Pst
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeDensityListTests
    {
        [TestMethod]
        public void Write_Read()
        {
            var page = new UnicodeDensityList();
            page.bFlags = 1;
            page.cEntDList = 2;
            page.ulCurrentPage = 3U;
            page.rgDListPageEnt.Add(new DensityListPageEntry(4U));
            page.rgDListPageEnt.Add(new DensityListPageEntry(5U));

            page.UnicodePageTrailer.ptype = PageType.ptypeDL;
            page.UnicodePageTrailer.ptypeRepeat = PageType.ptypeDL;
            page.UnicodePageTrailer.wSig = ushort.MaxValue;
            page.UnicodePageTrailer.crc = uint.MaxValue;
            page.UnicodePageTrailer.bid.Value = ulong.MaxValue;

            var actual = new UnicodeDensityList();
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

            Assert.AreEqual(PageType.ptypeDL, actual.UnicodePageTrailer.ptype);
            Assert.AreEqual(PageType.ptypeDL, actual.UnicodePageTrailer.ptypeRepeat);
            Assert.AreEqual(ushort.MaxValue, actual.UnicodePageTrailer.wSig);
            Assert.AreEqual(uint.MaxValue, actual.UnicodePageTrailer.crc);
            Assert.AreEqual(ulong.MaxValue, actual.UnicodePageTrailer.bid.Value);
        }
    }
}
