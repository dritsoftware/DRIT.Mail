namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeNbtEntryTests
    {
        [TestMethod]
        public void Construct()
        {
            var entry = new UnicodeNbtEntry();

            entry.NidValue = 0x122;
            entry.BlockIdValue = 0x64;
            entry.ParentNid = 0x122;

            Assert.AreEqual("NID: 0x122 (NID_TYPE_NORMAL_FOLDER)", entry.ToString());
            Assert.AreEqual(UnicodeNbtEntry.UnicodeNbtEntrySize, entry.GetEntrySize());
        }
    }
}
