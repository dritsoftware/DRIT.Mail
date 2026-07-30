namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Unicode4kBTPageTests
    {
        [TestMethod]
        public void Test()
        {
            var trailer = new Unicode4kPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x84F3;
            trailer.crc = 0x6D830137;
            trailer.bid.Value = 0xF3;

            var page = new Unicode4kBTPage(trailer);
            page.NumberOfEntries = 3;
            Assert.AreEqual(3, page.NumberOfEntries);
            page.MaximumNumberOfEntries = 20;
            Assert.AreEqual(20, page.MaximumNumberOfEntries);
            page.EntrySize = 24;
            Assert.AreEqual(24, page.EntrySize);
            page.Level = 1;
            Assert.AreEqual(1, page.Level);

            Assert.AreEqual(trailer, page.PageTrailer);
        }

        [TestMethod]
        public void AddEntries()
        {
            var trailer = new Unicode4kPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x84F3;
            trailer.crc = 0x6D830137;
            trailer.bid.Value = 0xF3;

            var page = new Unicode4kBTPage(trailer);
            page.cEnt = 3;
            page.cEntMax = 20;
            page.cbEnt = 24;
            page.cLevel = 1;



            var entry1 = new UnicodeBTEntry();
            entry1.Key = 0x4;
            entry1.BlockReference.BlockIdValue = 0xF1;
            entry1.BlockReference.Position = 18944;

            var entry2 = new UnicodeBTEntry();
            entry2.Key = 0x8C;
            entry2.BlockReference.BlockIdValue = 0xEF;
            entry2.BlockReference.Position = 28672;

            page.AddEntries(new IBtEntry[] { entry1 ,entry2});
        }

        [TestMethod]
        public void Write_Read()
        {

            var page = CreateSampleUnicodeBTPage();
            var actual = new Unicode4kBTPage();

            using (var stream = new MemoryStream())
            {
                page.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            AssertSampleUnicodeBTPage(actual);
        }

        private static Unicode4kBTPage CreateSampleUnicodeBTPage()
        {
            var trailer = new Unicode4kPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x84F3;
            trailer.crc = 0x6D830137;
            trailer.bid.Value = 0xF3;

            var page = new Unicode4kBTPage(trailer);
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

        internal static void AssertSampleUnicodeBTPage(Unicode4kBTPage page)
        {
            Assert.AreEqual(PageType.ptypeBBT, page.Unicode4kPageTrailer.ptype);
            Assert.AreEqual(PageType.ptypeBBT, page.Unicode4kPageTrailer.ptypeRepeat);
            Assert.AreEqual(0x84F3, page.Unicode4kPageTrailer.wSig);
            Assert.AreEqual(0x6D830137U, page.Unicode4kPageTrailer.crc);
            Assert.AreEqual(0xF3U, page.Unicode4kPageTrailer.bid.Value);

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
