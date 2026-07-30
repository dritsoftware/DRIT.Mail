namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiJournalTests
    {
        private MapiJournal _mapiJournal;

        [TestInitialize]
        public void TestInitialize()
        {

            this._mapiJournal = new MapiJournal();
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiJournal.LogType = "TestLogType";
            this._mapiJournal.LogTypeDesc = "TestLogTypeDesc";
            this._mapiJournal.LogStart = new DateTime(2010,1,2);
            this._mapiJournal.LogEnd = new DateTime(2010, 1, 3);
            this._mapiJournal.Companies = new string[] { "TestCompanies" };

            Assert.AreEqual("TestLogType",this._mapiJournal.LogType);
            Assert.AreEqual("TestLogTypeDesc", this._mapiJournal.LogTypeDesc);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiJournal.LogStart);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiJournal.LogEnd);
            CollectionAssert.AreEqual(new string[] { "TestCompanies" }, this._mapiJournal.Companies);
        }
    }
}