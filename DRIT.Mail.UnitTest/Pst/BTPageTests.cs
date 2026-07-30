using System.Reflection;

namespace DRIT.Mail.Pst.UnitTest
{
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;
    using DRIT.Mail.Pst.Shared.IO;
    using DRIT.Mail.Pst.Shared.Reflection;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using System.IO;
    using System.Linq;

    /// <summary>
    ///     MS-PST 3.4 Sample Leaf NBT Page Page 154
    /// </summary>
    [TestClass]
    public class BTPageTests
    {
        [TestMethod]
        public void SampleIntermediateBTPage()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleIntermediateBTPage.txt", Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();

            using (var stream = new MemoryStream(bytes))
            {
                var reader = new BinaryReader(stream);
                
                var page = new UnicodeBTPage();
                page.Read(reader);

                Assert.AreEqual(1, page.cLevel);
                Assert.AreEqual(3, page.cEnt);
                Assert.AreEqual(24, page.cbEnt);
                Assert.AreEqual(20, page.cEntMax);

                Assert.AreEqual(3, page.Entries.Count);
            }
        }

        [TestMethod]
        public void SampleLeafNBTPageTest()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleLeafNBTPage.txt", Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();

            using (var stream = new MemoryStream(bytes))
            {
                var reader = new BinaryReader(stream);

                var page = new UnicodeNBTPage();
                page.Read(reader);
                Assert.AreEqual(0, page.cLevel);
                Assert.AreEqual(14, page.cEnt);
                Assert.AreEqual(32, page.cbEnt);
                Assert.AreEqual(15, page.cEntMax);

                Assert.AreEqual(14, page.Entries.Count);
            }
        }

        [TestMethod]
        public void SampleLeafBBTPageTest()
        {
            var testFileLines =
                ResourceHelper.ReadStringLines("DRIT.Mail.Pst.UnitTest.TestFiles.SampleLeafBBTPage.txt",Assembly.GetExecutingAssembly()).ToList();
            var bytes = new HexTextDisplayByteArrayReader(testFileLines).ReadBytes();

            using (var stream = new MemoryStream(bytes))
            {
                var reader = new BinaryReader(stream);

                var page = new UnicodeBBTPage();
                page.Read(reader);
                Assert.AreEqual(0, page.cLevel);
                Assert.AreEqual(8, page.cEnt);
                Assert.AreEqual(24, page.cbEnt);
                Assert.AreEqual(20, page.cEntMax);

                Assert.AreEqual(8, page.Entries.Count);
            }
        }
    }
}
