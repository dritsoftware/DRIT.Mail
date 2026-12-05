namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.API.Messages;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    ///     A property that is not set reads as <see langword="null"/>, and <see langword="null"/> removes it: neither one
    ///     throws.
    /// </summary>
    [TestClass]
    public class NullContractTests
    {
        private StubMapiPropertyReaderWriter _storage;

        private MapiMessage _mapiMessage;

        private Message _message;

        [TestInitialize]
        public void TestInitialize()
        {
            this._storage = new StubMapiPropertyReaderWriter();
            this._mapiMessage = new MapiMessage(this._storage, this._storage);
            this._message = new Message(this._mapiMessage);
        }

        [TestMethod]
        public void Subject_SetToNull_RemovesTheSubject()
        {
            this._message.Subject = "Hello";
            Assert.AreEqual("Hello", this._message.Subject);

            this._message.Subject = null;

            Assert.IsNull(this._message.Subject);
            Assert.IsNull(this._mapiMessage.NormalizedSubject);
        }

        [TestMethod]
        public void ImportanceAndPriority_WhenNotSet_AreNull()
        {
            var empty = new Message(new MapiMessage(new StubMapiPropertyReaderWriter(), new StubMapiPropertyReaderWriter()));

            Assert.IsNull(empty.Importance);
            Assert.IsNull(empty.Priority);
        }

        [TestMethod]
        public void ImportanceAndPriority_SetToNull_AreRemoved()
        {
            this._message.Importance = Importance.High;
            this._message.Priority = Priority.Urgent;

            this._message.Importance = null;
            this._message.Priority = null;

            Assert.IsNull(this._message.Importance);
            Assert.IsNull(this._message.Priority);
            Assert.IsNull(this._mapiMessage.Importance);
            Assert.IsNull(this._mapiMessage.Priority);
        }

        [DataTestMethod]
        [DataRow(Priority.Normal, 0)]
        [DataRow(Priority.Urgent, 1)]
        [DataRow(Priority.NotUrgent, -1)]
        public void Priority_IsStoredAsTheSignedInteger(Priority priority, int stored)
        {
            this._message.Priority = priority;

            Assert.AreEqual(stored, this._mapiMessage.Priority);
            Assert.AreEqual(priority, this._message.Priority);
        }

        [DataTestMethod]
        [DataRow(Importance.Low, 0)]
        [DataRow(Importance.Normal, 1)]
        [DataRow(Importance.High, 2)]
        public void Importance_IsStoredAsTheInteger(Importance importance, int stored)
        {
            this._message.Importance = importance;

            Assert.AreEqual(stored, this._mapiMessage.Importance);
            Assert.AreEqual(importance, this._message.Importance);
        }

        [TestMethod]
        public void Flags_ThatAreNotSet_ReadAsZeroAndAreNotWritten()
        {
            var mapi = new MapiAppointment();
            var appointment = new Appointment(mapi);

            Assert.AreEqual(0, appointment.AuxiliaryFlags.Value);
            Assert.AreEqual(0, appointment.StateFlags.Value);
            Assert.IsNull(mapi.AppointmentAuxiliaryFlags, "reading the flags does not set them");
            Assert.IsNull(mapi.AppointmentStateFlags);

            appointment.StateFlags.Value = 4;
            Assert.AreEqual(4, mapi.AppointmentStateFlags);
        }

        [TestMethod]
        public void RecipientFlags_ThatAreNotSet_ReadAsZeroAndAreNotWritten()
        {
            var storage = new StubMapiPropertyReaderWriter();
            var mapi = new MapiRecipient(storage);
            var flags = new DRIT.Mail.Mapi.API.Calendar.RecipientFlags(mapi);

            Assert.AreEqual(0, flags.Value);
            Assert.IsFalse(flags.HasValue);
        }

        [TestMethod]
        public void RecipientSearchKey_WhenThereIsNone_IsNull()
        {
            var recipient = new Recipient(new MapiRecipient(new StubMapiPropertyReaderWriter()));

            Assert.IsNull(recipient.SearchKey);
        }

        [TestMethod]
        public void AllDayEvent_WhenNotSet_IsNull()
        {
            Assert.IsNull(new Appointment(new MapiAppointment()).AllDayEvent);
        }

        [TestMethod]
        public void AllDayEvent_SetWithoutTimes_OnlySetsTheFlag()
        {
            var appointment = new Appointment(new MapiAppointment());

            appointment.AllDayEvent = true;

            Assert.AreEqual(true, appointment.AllDayEvent);
            Assert.IsNull(appointment.Start);
            Assert.IsNull(appointment.End);
        }

        [TestMethod]
        public void AllDayEvent_SetToTrue_MovesTheTimesToTheMidnightsOfTheDay()
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById("Central Europe Standard Time");
            var appointment = Appointment.CreateNew(new MapiAppointment(), zone);
            appointment.Start = new DateTime(2021, 7, 14, 9, 30, 0);
            appointment.End = new DateTime(2021, 7, 14, 10, 30, 0);

            appointment.AllDayEvent = true;

            Assert.AreEqual(new DateTime(2021, 7, 14), appointment.Start, "midnight in the zone of the appointment");
            Assert.AreEqual(new DateTime(2021, 7, 15), appointment.End);
            Assert.AreEqual(new DateTime(2021, 7, 13, 22, 0, 0), appointment.StartUTC, "UTC+2 in summer");
            Assert.AreEqual(TimeSpan.FromDays(1), appointment.Duration);
        }

        [TestMethod]
        public void AllDayEvent_SetToTrueOnTheLastDayOfAMonth_EndsOnTheFirstOfTheNext()
        {
            var appointment = Appointment.CreateNew(new MapiAppointment(), TimeZoneInfo.Utc);
            appointment.Start = new DateTime(2021, 7, 31, 9, 0, 0);

            appointment.AllDayEvent = true;

            Assert.AreEqual(new DateTime(2021, 7, 31), appointment.Start);
            Assert.AreEqual(new DateTime(2021, 8, 1), appointment.End);
        }

        [TestMethod]
        public void AllDayEvent_SetToFalse_DoesNotChangeTheTimes()
        {
            var appointment = Appointment.CreateNew(new MapiAppointment(), TimeZoneInfo.Utc);
            appointment.Start = new DateTime(2021, 7, 14, 9, 30, 0);
            appointment.End = new DateTime(2021, 7, 14, 10, 30, 0);

            appointment.AllDayEvent = false;

            Assert.AreEqual(false, appointment.AllDayEvent);
            Assert.AreEqual(new DateTime(2021, 7, 14, 9, 30, 0), appointment.Start);
            Assert.AreEqual(new DateTime(2021, 7, 14, 10, 30, 0), appointment.End);
        }
    }
}
