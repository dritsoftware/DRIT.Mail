namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using System.IO;

    using DRIT.Mail.Pst.NDBLayer.Pages;
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiBBTPageTests
    {
        [TestMethod]
        public void Write_Read()
        {

            var page = CreateSampleAnsiBBTPage();
            var actual = new AnsiBBTPage();

            using (var stream = new MemoryStream())
            {
                page.Write(new BinaryWriter(stream));
                stream.Position = 0;
                actual.Read(new BinaryReader(stream));
            }

            AssertSampleAnsiBBTPage(actual);
        }

        private static AnsiBBTPage CreateSampleAnsiBBTPage()
        {
            var trailer = new AnsiPageTrailer();
            trailer.ptype = PageType.ptypeBBT;
            trailer.ptypeRepeat = PageType.ptypeBBT;
            trailer.wSig = 0x4AF1;
            trailer.crc = 0xF338DF81;
            trailer.bid.Value = 0xF1;

            var page = new AnsiBBTPage(trailer);
            page.cEnt = 2;
            page.cEntMax = 20;
            page.cbEnt = 24;
            page.cLevel = 0;

            page.Entries.Add(0x4,new AnsiBBTEntry());
            page.Entries[0x4].BlockReference.BlockIdValue = 0x4;
            page.Entries[0x4].BlockReference.Position = 19456;
            page.Entries[0x4].Size = 156;
            page.Entries[0x4].ReferenceCount = 5;

            page.Entries.Add(0x8,new AnsiBBTEntry());
            page.Entries[0x8].BlockReference.BlockIdValue = 0x8;
            page.Entries[0x8].BlockReference.Position = 19648;
            page.Entries[0x8].Size = 276;
            page.Entries[0x8].ReferenceCount = 6;

            return page;
        }

        internal static void AssertSampleAnsiBBTPage(AnsiBBTPage page)
        {
            Assert.AreEqual(PageType.ptypeBBT, page.AnsiPageTrailer.PageType);
            Assert.AreEqual(PageType.ptypeBBT, page.AnsiPageTrailer.ptypeRepeat);
            Assert.AreEqual(0x4AF1, page.AnsiPageTrailer.wSig);
            Assert.AreEqual(0xF338DF81, page.AnsiPageTrailer.crc);
            Assert.AreEqual(0xF1U, page.AnsiPageTrailer.bid.Value);

            Assert.AreEqual(2, page.cEnt);
            Assert.AreEqual(20, page.cEntMax);
            Assert.AreEqual(24, page.cbEnt);
            Assert.AreEqual(0, page.cLevel);

            Assert.AreEqual(0x4, page.Entries[0x4].BlockReference.BlockIdValue);
            Assert.AreEqual(19456, page.Entries[0x4].BlockReference.Position);
            Assert.AreEqual(156, page.Entries[0x4].Size);
            Assert.AreEqual(5, page.Entries[0x4].ReferenceCount);

            Assert.AreEqual(0x8U, page.Entries[0x8].BlockReference.BlockIdValue);
            Assert.AreEqual(19648U, page.Entries[0x8].BlockReference.Position);
            Assert.AreEqual(276, page.Entries[0x8].Size);
            Assert.AreEqual(6, page.Entries[0x8].ReferenceCount);
        }
    }
}
