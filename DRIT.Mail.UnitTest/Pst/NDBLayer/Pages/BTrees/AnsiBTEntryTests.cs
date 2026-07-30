namespace DRIT.Mail.Pst.UnitTest.NDBLayer.Pages.BTrees
{
    using DRIT.Mail.Pst.NDBLayer.Pages.BTrees;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class AnsiBTEntryTests
    {
        [TestMethod]
        public void Construct()
        {
            var entry = new AnsiBTEntry();

            entry.key = 0x4;
            entry.@ref.bid = 0xF1;
            entry.@ref.ib = 18944;

            Assert.AreEqual("BTKey: 0x4, Page BID: 0xF1, IB: 18944", entry.ToString());
            Assert.AreEqual(AnsiBTEntry.AnsiBTEntrySize, entry.GetEntrySize());
        }
    }
}
