namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeBTPageTests
    {
        [TestMethod]
        public void Test()
        {
            var page = new UnicodeBTPage();
            page.UnicodePageTrailer.ptype = PageType.ptypeBBT;
            page.UnicodePageTrailer.ptypeRepeat = PageType.ptypeBBT;
            page.UnicodePageTrailer.wSig = 0x84F3;
            page.UnicodePageTrailer.crc = 0x6D830137;
            page.UnicodePageTrailer.bid.Value = 0xF3;

            page.NumberOfEntries = 3;
            Assert.AreEqual(3, page.NumberOfEntries);
            page.MaximumNumberOfEntries = 20;
            Assert.AreEqual(20, page.MaximumNumberOfEntries);
            page.EntrySize = 24;
            Assert.AreEqual(24, page.EntrySize);
            page.Level = 1;
            Assert.AreEqual(1, page.Level);
        }

        [TestMethod]
        public void Write_Read()
        {

            var page = CreateSampleUnicodeBTPage();
            var actual = new UnicodeBTPage();

            using (var stream = new MemoryStream())
            {
                page.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            AssertSampleUnicodeBTPage(actual);
        }

        private static UnicodeBTPage CreateSampleUnicodeBTPage()
        {
            var page = new UnicodeBTPage();
            page.UnicodePageTrailer.ptype = PageType.ptypeBBT;
            page.UnicodePageTrailer.ptypeRepeat = PageType.ptypeBBT;
            page.UnicodePageTrailer.wSig = 0x84F3;
            page.UnicodePageTrailer.crc = 0x6D830137;
            page.UnicodePageTrailer.bid.Value = 0xF3;

            page.cEnt = 3;
            page.cEntMax = 20;
            page.cbEnt = 24;
            page.cLevel = 1;

            page.Entries.Add(0xF1, new UnicodeBTEntry());
            page.Entries[0xF1].Key = 0x4;
            page.Entries[0xF1].BlockReference.BlockIdValue = 0xF1;
            page.Entries[0xF1].BlockReference.Position = 18944;

            page.Entries.Add(0xEF, new UnicodeBTEntry());
            page.Entries[0xEF].Key = 0x8C;
            page.Entries[0xEF].BlockReference.BlockIdValue = 0xEF;
            page.Entries[0xEF].BlockReference.Position = 28672;

            page.Entries.Add(0xE0, new UnicodeBTEntry());
            page.Entries[0xE0].Key = 0x136;
            page.Entries[0xE0].BlockReference.BlockIdValue = 0xE0;
            page.Entries[0xE0].BlockReference.Position = 27136;

            return page;
        }

        internal static void AssertSampleUnicodeBTPage(UnicodeBTPage page)
        {
            Assert.AreEqual(PageType.ptypeBBT, page.UnicodePageTrailer.ptype);
            Assert.AreEqual(PageType.ptypeBBT, page.UnicodePageTrailer.ptypeRepeat);
            Assert.AreEqual(0x84F3, page.UnicodePageTrailer.wSig);
            Assert.AreEqual(0x6D830137U, page.UnicodePageTrailer.crc);
            Assert.AreEqual(0xF3U, page.UnicodePageTrailer.bid.Value);

            Assert.AreEqual(3, page.cEnt);
            Assert.AreEqual(20, page.cEntMax);
            Assert.AreEqual(24, page.cbEnt);
            Assert.AreEqual(1, page.cLevel);

            Assert.AreEqual(0x4U, page.Entries[0xF1].Key);
            Assert.AreEqual(0xF1U, page.Entries[0xF1].BlockReference.BlockIdValue);
            Assert.AreEqual(18944U, page.Entries[0xF1].BlockReference.Position);

            Assert.AreEqual(0x8CU, page.Entries[0xEF].Key);
            Assert.AreEqual(0xEFU, page.Entries[0xEF].BlockReference.BlockIdValue);
            Assert.AreEqual(28672U, page.Entries[0xEF].BlockReference.Position);

            Assert.AreEqual(0x136U, page.Entries[0xE0].Key);
            Assert.AreEqual(0xE0U, page.Entries[0xE0].BlockReference.BlockIdValue);
            Assert.AreEqual(27136U, page.Entries[0xE0].BlockReference.Position);
        }
    }
}
