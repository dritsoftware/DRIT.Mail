namespace DRIT.Mail.Rfc.Imap.UnitTest
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ImapMessageSetTests
    {
        [TestMethod]
        public void All_ProducesStarRange()
        {
            Assert.AreEqual("1:*", ImapMessageSet.All().ToCommandString());
        }

        [TestMethod]
        public void Single_ProducesSingleNumber()
        {
            Assert.AreEqual("1", ImapMessageSet.Single(1).ToCommandString());
            Assert.AreEqual("42", ImapMessageSet.Single(42).ToCommandString());
        }

        [TestMethod]
        public void Range_ProducesRangeString()
        {
            Assert.AreEqual("1:5", ImapMessageSet.Range(1, 5).ToCommandString());
        }

        [TestMethod]
        public void FromSequenceNumbers_CollapsesRanges()
        {
            var set = ImapMessageSet.FromSequenceNumbers(new long[] { 1, 2, 3, 5, 7, 8 });
            Assert.AreEqual("1:3,5,7:8", set.ToCommandString());
        }

        [TestMethod]
        public void FromSequenceNumbers_SingleNumber()
        {
            var set = ImapMessageSet.FromSequenceNumbers(new long[] { 5 });
            Assert.AreEqual("5", set.ToCommandString());
        }

        [TestMethod]
        public void FromSequenceNumbers_NonContiguous()
        {
            var set = ImapMessageSet.FromSequenceNumbers(new long[] { 1, 3, 5, 7 });
            Assert.AreEqual("1,3,5,7", set.ToCommandString());
        }

        [TestMethod]
        public void FromUids_SetsIsUidFlag()
        {
            var set = ImapMessageSet.FromUids(new long[] { 100, 200 });
            Assert.IsTrue(set.IsUid);
        }

        [TestMethod]
        public void FromSequenceNumbers_IsUidFalse()
        {
            var set = ImapMessageSet.FromSequenceNumbers(new long[] { 1, 2 });
            Assert.IsFalse(set.IsUid);
        }

        [TestMethod]
        public void FromUids_CollapsesAndSorts()
        {
            var set = ImapMessageSet.FromUids(new long[] { 200, 100, 101, 102 });
            Assert.AreEqual("100:102,200", set.ToCommandString());
        }

        [TestMethod]
        public void FromUids_Deduplicates()
        {
            var set = ImapMessageSet.FromUids(new long[] { 5, 5, 3, 3, 1 });
            Assert.AreEqual("1,3,5", set.ToCommandString());
        }

        [TestMethod]
        public void Single_LessThanOne_Throws()
        {
            Assert.ThrowsException<System.ArgumentOutOfRangeException>(
                () => ImapMessageSet.Single(0));
        }
    }
}