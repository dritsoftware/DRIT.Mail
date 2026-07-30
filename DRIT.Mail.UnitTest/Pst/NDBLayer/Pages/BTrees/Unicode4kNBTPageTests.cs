namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Unicode4kNBTPageTests
    {
        [TestMethod]
        public void Write_Read()
        {

            var page = CreateSampleUnicodeNBTPage();
            var actual = new Unicode4kNBTPage();

            using (var stream = new MemoryStream())
            {
                page.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            AssertSampleUnicodeNBTPage(actual);
        }

        private static Unicode4kNBTPage CreateSampleUnicodeNBTPage()
        {
            var trailer = new Unicode4kPageTrailer();
            trailer.ptype = PageType.ptypeNBT;
            trailer.ptypeRepeat = PageType.ptypeNBT;
            trailer.wSig = 0x86E3;
            trailer.crc = 0x1F6B7862;
            trailer.bid.Value = 0xE31;

            var page = new Unicode4kNBTPage(trailer);
            page.cEnt = 2;
            page.cEntMax = 15;
            page.cbEnt = 32;
            page.cLevel = 0;

            page.NbtEntries.Add(0x21,new UnicodeNbtEntry());
            page.NbtEntries[0x21].Nid = 0x21;
            page.NbtEntries[0x21].BlockIdValue = 0xAC;
            page.NbtEntries[0x21].SubNodeBlockIdValue = 0x0;
            page.NbtEntries[0x21].ParentNid = 0x0;

            page.NbtEntries.Add(0x61,new UnicodeNbtEntry());
            page.NbtEntries[0x61].Nid = 0x61;
            page.NbtEntries[0x61].BlockIdValue = 0xE0;
            page.NbtEntries[0x61].SubNodeBlockIdValue = 0x0;
            page.NbtEntries[0x61].ParentNid = 0x0;

            return page;
        }

        internal static void AssertSampleUnicodeNBTPage(Unicode4kNBTPage page)
        {
            Assert.AreEqual(PageType.ptypeNBT, page.Unicode4kPageTrailer.ptype);
            Assert.AreEqual(PageType.ptypeNBT, page.Unicode4kPageTrailer.ptypeRepeat);
            Assert.AreEqual(0x86E3, page.Unicode4kPageTrailer.wSig);
            Assert.AreEqual(0x1F6B7862U, page.Unicode4kPageTrailer.crc);
            Assert.AreEqual(0xE31U, page.Unicode4kPageTrailer.bid.Value);

            Assert.AreEqual(2, page.cEnt);
            Assert.AreEqual(15, page.cEntMax);
            Assert.AreEqual(32, page.cbEnt);
            Assert.AreEqual(0, page.cLevel);

            Assert.AreEqual(0x21U, page.NbtEntries[0x21].Nid.Value);
            Assert.AreEqual(0xACU, page.NbtEntries[0x21].BlockIdValue);
            Assert.AreEqual(0x0U, page.NbtEntries[0x21].SubNodeBlockIdValue);
            Assert.AreEqual(0x0U, page.NbtEntries[0x21].ParentNid.Value);

            Assert.AreEqual(0x61U, page.NbtEntries[0x61].Nid.Value);
            Assert.AreEqual(0xE0U, page.NbtEntries[0x61].BlockIdValue);
            Assert.AreEqual(0x0U, page.NbtEntries[0x61].SubNodeBlockIdValue);
            Assert.AreEqual(0x0U, page.NbtEntries[0x61].ParentNid.Value);
        }
    }
}
