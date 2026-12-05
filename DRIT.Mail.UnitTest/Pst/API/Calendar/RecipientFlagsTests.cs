namespace DRIT.Mail.Pst.UnitTest.API.Calendar
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API.Calendar;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class RecipientFlagsTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiRecipient _mapiRecipient;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiRecipient = new MapiRecipient(this._propertyStorage);
  
        }
        [TestMethod]
        public void Test()
        {
            var flags = new RecipientFlags(this._mapiRecipient);
            Assert.IsFalse(flags.HasValue, "reading the flags of a recipient that has none does not set them");
            Assert.AreEqual(0,flags.Value);

            Assert.IsFalse(flags.Sendable);
            Assert.IsFalse(flags.MeetingOrganizer);
            Assert.IsFalse(flags.ExceptionalResponse);
            Assert.IsFalse(flags.ExceptionalDeleted);
            Assert.IsFalse(flags.Original);

            flags.Sendable = true;
            flags.MeetingOrganizer = true;
            flags.ExceptionalResponse = true;
            flags.ExceptionalDeleted = true;
            flags.Original = true;

            Assert.IsTrue(flags.HasValue);
            Assert.IsTrue(flags.Sendable);
            Assert.IsTrue(flags.MeetingOrganizer);
            Assert.IsTrue(flags.ExceptionalResponse);
            Assert.IsTrue(flags.ExceptionalDeleted);
            Assert.IsTrue(flags.Original);
        }
    }
}
