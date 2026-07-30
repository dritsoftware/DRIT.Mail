namespace DRIT.Mail.Pst.UnitTest.API
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Contacts;

    [TestClass]
    public class BusinessCardFieldInfoLabelFormatTests
    {
        [TestMethod]
        public void Test()
        {
            var labelFormat = new BusinessCardFieldInfoLabelFormat(){Value = 0};

            labelFormat.RightToLeftReadingOrder = true;
            labelFormat.LabelLeft = true;
            labelFormat.LabelRight = true;

            Assert.IsTrue(labelFormat.RightToLeftReadingOrder);
            Assert.IsTrue(labelFormat.LabelLeft);
            Assert.IsTrue(labelFormat.LabelRight);
        }
    }
}
