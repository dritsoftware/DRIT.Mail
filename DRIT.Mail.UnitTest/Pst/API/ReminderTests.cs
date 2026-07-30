namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ReminderTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiReminder _mapiReminder;

        private Reminder _reminder;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiReminder = new MapiReminder(this._propertyStorage, this._propertyStorage);
            this._reminder = new Reminder(this._mapiReminder);
        }

        [TestMethod]
        public void Test()
        {
            this._reminder.OverrideDefault = true;
            this._reminder.Set = true;
            this._reminder.SoundFile = "TestSoundFile";
            this._reminder.Time  = new DateTime(2010,1,2);

            Assert.IsTrue(this._reminder.OverrideDefault.Value);
            Assert.IsTrue(this._reminder.Set.Value);
            Assert.AreEqual("TestSoundFile", this._reminder.SoundFile);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._reminder.Time);
        }

    }
}
