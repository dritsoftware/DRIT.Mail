namespace DRIT.Mail.Pst.UnitTest.API
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Contacts;

    [TestClass]
    public class BusinessCardFieldInfoTextFormatTests
    {
        [TestMethod]
        public void Test()
        {
            var textFormat = new BusinessCardFieldInfoTextFormat() { Value = 0 };

            textFormat.CenterAlign = true;
            textFormat.RightAlign = true; //TODO Should not be able to set different alignments?
            textFormat.Underline = true;
            textFormat.Italic = true;
            textFormat.Bold = true;
            textFormat.Multiline = true;

            Assert.IsTrue(textFormat.CenterAlign);
            Assert.IsTrue(textFormat.RightAlign);
            Assert.IsTrue(textFormat.Underline);
            Assert.IsTrue(textFormat.Italic);
            Assert.IsTrue(textFormat.Bold);
            Assert.IsTrue(textFormat.Multiline);

            textFormat.RightAlign = false;
            textFormat.Italic = false;

            Assert.IsTrue(textFormat.CenterAlign);
            Assert.IsFalse(textFormat.RightAlign);
            Assert.IsTrue(textFormat.Underline);
            Assert.IsFalse(textFormat.Italic);
            Assert.IsTrue(textFormat.Bold);
            Assert.IsTrue(textFormat.Multiline);
        }
    }
}
