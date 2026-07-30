namespace DRIT.Mail.Pst.UnitTest.API
{
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.API.Calendar;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class PidLidTimeZoneTests
    {
        [TestMethod]
        public void Construct()
        {
            var timeZone = new PidLidTimeZone();
            Assert.AreEqual(60,timeZone.Items.Count);
        }
    }
}
