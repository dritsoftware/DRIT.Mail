namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class Unicode4kBBTPageTests
    {
        [TestMethod]
        public void Write_Read()
        {

            var page = CreateSampleUnicodeBBTPage();
            var actual = new Unicode4kBBTPage();

            using (var stream = new MemoryStream())
            {
                page.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            AssertSampleUnicodeBBTPage(actual);
        }

        private static Unicode4kBBTPage CreateSampleUnicodeBBTPage()
        {
            var trailer = new Unicode4kPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x4AF1;
            trailer.crc = 0xF338DF81;
            trailer.bid.Value = 0xF1;

            var page = new Unicode4kBBTPage(trailer);
            page.cEnt = 2;
            page.cEntMax = 20;
            page.cbEnt = 24;
            page.cLevel = 0;

            page.BbtEntries.Add(0x4,new UnicodeBBTEntry());
            page.BbtEntries[0x4].BlockReference.BlockIdValue = 0x4;
            page.BbtEntries[0x4].BlockReference.Position = 19456;
            page.BbtEntries[0x4].Size = 156;
            page.BbtEntries[0x4].ReferenceCount = 5;

            page.BbtEntries.Add(0x8, new UnicodeBBTEntry());
            page.BbtEntries[0x8].BlockReference.BlockIdValue = 0x8;
            page.BbtEntries[0x8].BlockReference.Position = 19648;
            page.BbtEntries[0x8].Size = 276;
            page.BbtEntries[0x8].ReferenceCount = 6;

            return page;
        }

        internal static void AssertSampleUnicodeBBTPage(Unicode4kBBTPage page)
        {
            Assert.AreEqual(PageType.ptypeBBT, page.Unicode4kPageTrailer.ptype);
            Assert.AreEqual(PageType.ptypeBBT, page.Unicode4kPageTrailer.ptypeRepeat);
            Assert.AreEqual(0x4AF1, page.Unicode4kPageTrailer.wSig);
            Assert.AreEqual(0xF338DF81, page.Unicode4kPageTrailer.crc);
            Assert.AreEqual(0xF1U, page.Unicode4kPageTrailer.bid.Value);

            Assert.AreEqual(2, page.cEnt);
            Assert.AreEqual(20, page.cEntMax);
            Assert.AreEqual(24, page.cbEnt);
            Assert.AreEqual(0, page.cLevel);

            Assert.AreEqual(0x4U, page.BbtEntries[0x4].BlockReference.BlockIdValue);
            Assert.AreEqual(19456U, page.BbtEntries[0x4].BlockReference.Position);
            Assert.AreEqual(156, page.BbtEntries[0x4].Size);
            Assert.AreEqual(5, page.BbtEntries[0x4].ReferenceCount);

            Assert.AreEqual(0x8U, page.BbtEntries[0x8].BlockReference.BlockIdValue);
            Assert.AreEqual(19648U, page.BbtEntries[0x8].BlockReference.Position);
            Assert.AreEqual(276, page.BbtEntries[0x8].Size);
            Assert.AreEqual(6, page.BbtEntries[0x8].ReferenceCount);
        }
    }
}
