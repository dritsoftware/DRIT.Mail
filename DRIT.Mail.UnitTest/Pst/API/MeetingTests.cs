namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.API.Messages;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MeetingTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiMeeting _mapiMeeting;

        private Meeting _meeting;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiMeeting = new MapiMeeting(this._propertyStorage, this._propertyStorage);
            this._meeting = new Meeting(this._mapiMeeting);
        }

        [TestMethod]
        public void Subject_Get_ReturnsStoredValue()
        {
            this._mapiMeeting.Subject = "Test Meeting Subject";

            Assert.AreEqual("Test Meeting Subject", this._meeting.Subject);
        }

        [TestMethod]
        public void Subject_Set_UpdatesUnderlyingStore()
        {
            this._meeting.Subject = "Updated Subject";

            Assert.AreEqual("Updated Subject", this._meeting.Subject);
        }

        [TestMethod]
        public void Body_Set_Get_RoundTrip()
        {
            this._meeting.Body = "Test meeting body text.";

            Assert.AreEqual("Test meeting body text.", this._meeting.Body);
        }

        [TestMethod]
        public void Sensitivity_Set_Get_RoundTrip()
        {
            this._meeting.Sensitivity = Sensitivity.Private;

            Assert.AreEqual(Sensitivity.Private, this._meeting.Sensitivity);
        }

        [TestMethod]
        public void Importance_Set_Get_RoundTrip()
        {
            this._meeting.Importance = Importance.High;

            Assert.AreEqual(Importance.High, this._meeting.Importance);
        }

        [TestMethod]
        public void AppointmentSequenceTime_Set_Get_RoundTrip()
        {
            var expectedTime = new DateTime(2024, 3, 15, 10, 0, 0);
            this._mapiMeeting.AppointmentSequenceTime = expectedTime;

            Assert.AreEqual(expectedTime, this._mapiMeeting.AppointmentSequenceTime.Value);
        }

        [TestMethod]
        public void Constructor_WithTimeZone_DoesNotThrow()
        {
            var meeting = new Meeting(this._mapiMeeting, TimeZoneInfo.Utc);

            Assert.IsNotNull(meeting);
        }

        [TestMethod]
        public void StartUTC_Set_Get_RoundTrip()
        {
            var expectedStart = new DateTime(2024, 3, 15, 9, 0, 0);
            this._meeting.StartUTC = expectedStart;

            Assert.AreEqual(expectedStart, this._meeting.StartUTC.Value);
        }

        [TestMethod]
        public void EndUTC_Set_Get_RoundTrip()
        {
            var expectedEnd = new DateTime(2024, 3, 15, 10, 0, 0);
            this._meeting.EndUTC = expectedEnd;

            Assert.AreEqual(expectedEnd, this._meeting.EndUTC.Value);
        }
    }
}
