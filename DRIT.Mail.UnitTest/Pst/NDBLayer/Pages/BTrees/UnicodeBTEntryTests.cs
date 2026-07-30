namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class UnicodeBTEntryTests
    {
        [TestMethod]
        public void Construct()
        {
            var entry = new UnicodeBTEntry();

            entry.key = 0x4;
            entry.@ref.bid.Value = 0xF1;
            entry.@ref.ib = 18944;

            Assert.AreEqual("BTKey: 0x4, Page BID: 0xF1, IB: 18944", entry.ToString());
            Assert.AreEqual(UnicodeBTEntry.UnicodeBTEntrySize,entry.GetEntrySize());
        }
    }
}
