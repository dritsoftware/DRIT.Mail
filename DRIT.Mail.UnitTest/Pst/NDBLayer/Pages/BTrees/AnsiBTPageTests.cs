namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiBTPageTests
    {
        [TestMethod]
        public void Test()
        {
            var trailer = new AnsiPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x84F3;
            trailer.crc = 0x6D830137;
            trailer.bid.Value = 0xF3;

            var page = new AnsiBTPage(trailer);
            page.NumberOfEntries = 3;
            Assert.AreEqual(3, page.NumberOfEntries);
            page.MaximumNumberOfEntries = 20;
            Assert.AreEqual(20, page.MaximumNumberOfEntries);
            page.EntrySize = 24;
            Assert.AreEqual(24, page.EntrySize);
            page.Level = 1;
            Assert.AreEqual(1,page.Level);

            Assert.AreEqual(trailer,page.PageTrailer);
        }

        [TestMethod]
        public void Write_Read()
        {

            var page = CreateSampleAnsiBTPage();
            var actual = new AnsiBTPage();

            using (var stream = new MemoryStream())
            {
                page.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            AssertSampleAnsiBTPage(actual);
        }

        private static AnsiBTPage CreateSampleAnsiBTPage()
        {
            var trailer = new AnsiPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x84F3;
            trailer.crc = 0x6D830137;
            trailer.bid.Value = 0xF3;

            var page = new AnsiBTPage(trailer);
            page.cEnt = 3;
            page.cEntMax = 20;
            page.cbEnt = 24;
            page.cLevel = 1;



            page.Entries.Add(0xF1, new AnsiBTEntry());
            page.Entries[0xF1].Key = 0x4;
            page.Entries[0xF1].BlockReference.BlockIdValue = 0xF1;
            page.Entries[0xF1].BlockReference.Position = 18944;

            page.Entries.Add(0xEF, new AnsiBTEntry());
            page.Entries[0xEF].Key = 0x8C;
            page.Entries[0xEF].BlockReference.BlockIdValue = 0xEF;
            page.Entries[0xEF].BlockReference.Position = 28672;

            page.Entries.Add(0xE0, new AnsiBTEntry());
            page.Entries[0xE0].Key = 0x136;
            page.Entries[0xE0].BlockReference.BlockIdValue = 0xE0;
            page.Entries[0xE0].BlockReference.Position = 27136;

            return page;
        }

        internal static void AssertSampleAnsiBTPage(AnsiBTPage page)
        {
            Assert.AreEqual(PageType.ptypeBBT, page.AnsiPageTrailer.ptype);
            Assert.AreEqual(PageType.ptypeBBT, page.AnsiPageTrailer.ptypeRepeat);
            Assert.AreEqual(0x84F3, page.AnsiPageTrailer.wSig);
            Assert.AreEqual(0x6D830137, page.AnsiPageTrailer.crc);
            Assert.AreEqual(0xF3U, page.AnsiPageTrailer.bid.Value);

            Assert.AreEqual(3, page.cEnt);
            Assert.AreEqual(20, page.cEntMax);
            Assert.AreEqual(24, page.cbEnt);
            Assert.AreEqual(1, page.cLevel);

            Assert.AreEqual(0x4, page.Entries[0xF1].Key);
            Assert.AreEqual(0xF1, page.Entries[0xF1].BlockReference.BlockIdValue);
            Assert.AreEqual(18944, page.Entries[0xF1].BlockReference.Position);

            Assert.AreEqual(0x8C, page.Entries[0xEF].Key);
            Assert.AreEqual(0xEF, page.Entries[0xEF].BlockReference.BlockIdValue);
            Assert.AreEqual(28672, page.Entries[0xEF].BlockReference.Position);

            Assert.AreEqual(0x136, page.Entries[0xE0].Key);
            Assert.AreEqual(0xE0, page.Entries[0xE0].BlockReference.BlockIdValue);
            Assert.AreEqual(27136, page.Entries[0xE0].BlockReference.Position);
        }
    }
}
