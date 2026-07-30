namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiAppointmentTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiAppointment _mapiAppointment;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiAppointment = new MapiAppointment(this._propertyStorage,this._propertyStorage);
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiAppointment.Keywords = new string[] { "Keyword1", "Keyword2" };
            CollectionAssert.AreEqual(new string[] { "Keyword1", "Keyword2" }, this._mapiAppointment.Keywords);

            this._mapiAppointment.Recurring = true;
            Assert.IsTrue(this._mapiAppointment.Recurring.Value);

            this._mapiAppointment.AllAttendeesString = "TestAllAttendeesString";
            Assert.AreEqual("TestAllAttendeesString", this._mapiAppointment.AllAttendeesString);

            this._mapiAppointment.ToAttendeesString = "TestToAttendeesString";
            Assert.AreEqual("TestToAttendeesString", this._mapiAppointment.ToAttendeesString);

            this._mapiAppointment.CcAttendeesString = "TestCcAttendeesString";
            Assert.AreEqual("TestCcAttendeesString", this._mapiAppointment.CcAttendeesString);

            this._mapiAppointment.NonSendableTo = "TestNonSendableTo";
            Assert.AreEqual("TestNonSendableTo", this._mapiAppointment.NonSendableTo);

            this._mapiAppointment.NonSendableCc = "TestNonSendableCc";
            Assert.AreEqual("TestNonSendableCc", this._mapiAppointment.NonSendableCc);

            this._mapiAppointment.NonSendableBcc = "TestNonSendableBcc";
            Assert.AreEqual("TestNonSendableBcc", this._mapiAppointment.NonSendableBcc);

            this._mapiAppointment.NonSendToTrackStatus = new int[]{1,2};
            CollectionAssert.AreEqual(new int[] { 1, 2 }, this._mapiAppointment.NonSendToTrackStatus);

            this._mapiAppointment.NonSendCcTrackStatus = new int[] { 3, 4 };
            CollectionAssert.AreEqual(new int[] { 3, 4 }, this._mapiAppointment.NonSendCcTrackStatus);

            this._mapiAppointment.NonSendBccTrackStatus = new int[] { 5, 6 };
            CollectionAssert.AreEqual(new int[] { 5, 6 }, this._mapiAppointment.NonSendBccTrackStatus);

            this._mapiAppointment.AppointmentUnsendableRecipients = new byte[] { 7, 8 };
            CollectionAssert.AreEqual(new byte[] { 7, 8 }, this._mapiAppointment.AppointmentUnsendableRecipients);

            this._mapiAppointment.AppointmentNotAllowPropose = true;
            Assert.IsTrue(this._mapiAppointment.AppointmentNotAllowPropose.Value);

            this._mapiAppointment.GlobalObjectId = new byte[] { 9, 10 };
            CollectionAssert.AreEqual(new byte[] { 9, 10 }, this._mapiAppointment.GlobalObjectId);

            this._mapiAppointment.CleanGlobalObjectId = new byte[] { 11, 12 };
            CollectionAssert.AreEqual(new byte[] { 11, 12 }, this._mapiAppointment.CleanGlobalObjectId);

            this._mapiAppointment.OwnerAppointmentId = 2;
            Assert.AreEqual(2, this._mapiAppointment.OwnerAppointmentId);

            this._mapiAppointment.StartDate = new DateTime(2010,1,2);
            Assert.AreEqual(new DateTime(2010, 1, 2), this._mapiAppointment.StartDate);

            this._mapiAppointment.EndDate = new DateTime(2010, 1, 3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._mapiAppointment.EndDate);

            this._mapiAppointment.CommonStart = new DateTime(2010, 1, 4);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._mapiAppointment.CommonStart);

            this._mapiAppointment.CommonEnd = new DateTime(2010, 1, 5);
            Assert.AreEqual(new DateTime(2010, 1, 5), this._mapiAppointment.CommonEnd);

            this._mapiAppointment.OwnerCriticalChange = new DateTime(2010, 1, 6);
            Assert.AreEqual(new DateTime(2010, 1, 6), this._mapiAppointment.OwnerCriticalChange);

            this._mapiAppointment.IsException = true;
            Assert.IsTrue(this._mapiAppointment.IsException.Value);

            this._mapiAppointment.ResponseRequested = true;
            Assert.IsTrue(this._mapiAppointment.ResponseRequested.Value);

            this._mapiAppointment.ReplyRequested = true;
            Assert.IsTrue(this._mapiAppointment.ReplyRequested.Value);
        }

        [TestMethod]
        public void BestBodyProperties()
        {
            this._mapiAppointment.TimeZoneStruct = new byte[]{1,2};
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiAppointment.TimeZoneStruct);

            this._mapiAppointment.TimeZoneDescription = "TestTimeZoneDescription";
            Assert.AreEqual("TestTimeZoneDescription", this._mapiAppointment.TimeZoneDescription);

            this._mapiAppointment.AppointmentTimeZoneDefinitionRecur = new byte[] { 3, 4 };
            CollectionAssert.AreEqual(new byte[] { 3, 4 }, this._mapiAppointment.AppointmentTimeZoneDefinitionRecur);

            this._mapiAppointment.AppointmentRecur = new byte[] { 5, 6 };
            CollectionAssert.AreEqual(new byte[] { 5, 6 }, this._mapiAppointment.AppointmentRecur);

            this._mapiAppointment.RecurrenceType = 2;
            Assert.AreEqual(2, this._mapiAppointment.RecurrenceType);

            this._mapiAppointment.RecurrencePattern = "TestRecurrencePattern";
            Assert.AreEqual("TestRecurrencePattern", this._mapiAppointment.RecurrencePattern);

            var linkedTaskItemsValue = new byte[2][];
            linkedTaskItemsValue[0] = new byte[] { 1, 2 };
            linkedTaskItemsValue[1] = new byte[] { 3, 4 };
            this._mapiAppointment.LinkedTaskItems = linkedTaskItemsValue;
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiAppointment.LinkedTaskItems[0]);

            this._mapiAppointment.MeetingWorkspaceUrl = "TestMeetingWorkspaceUrl";
            Assert.AreEqual("TestMeetingWorkspaceUrl", this._mapiAppointment.MeetingWorkspaceUrl);

            this._mapiAppointment.IconIndex = 3;
            Assert.AreEqual(3, this._mapiAppointment.IconIndex);

            this._mapiAppointment.AppointmentColor = 4;
            Assert.AreEqual(4, this._mapiAppointment.AppointmentColor);
        }

        [TestMethod]
        public void CalendarObjectProperties()
        {
            this._mapiAppointment.Directory = "TestMessageClass";
            Assert.AreEqual("TestMessageClass", this._mapiAppointment.Directory);

            this._mapiAppointment.SideEffects = 2;
            Assert.AreEqual(2, this._mapiAppointment.SideEffects);

            this._mapiAppointment.FExceptionalAttendees = true;
            Assert.IsTrue(this._mapiAppointment.FExceptionalAttendees.Value);
        }

        [TestMethod]
        public void DeprecatedProperties()
        {
            this._mapiAppointment.AutoStartCheck = true;
            Assert.IsTrue(this._mapiAppointment.AutoStartCheck.Value);

            this._mapiAppointment.ConferencingCheck = true;
            Assert.IsTrue(this._mapiAppointment.ConferencingCheck.Value);

            this._mapiAppointment.ConferencingType = 2;
            Assert.AreEqual(2, this._mapiAppointment.ConferencingType);

            this._mapiAppointment.Directory = "TestDirectory";
            Assert.AreEqual("TestDirectory", this._mapiAppointment.Directory);

            this._mapiAppointment.AllowExternalCheck = true;
            Assert.IsTrue(this._mapiAppointment.AllowExternalCheck.Value);

            this._mapiAppointment.OrganizerAlias = "TestOrganizerAlias";
            Assert.AreEqual("TestOrganizerAlias", this._mapiAppointment.OrganizerAlias);

            this._mapiAppointment.CollaborateDoc = "TestCollaborateDoc";
            Assert.AreEqual("TestCollaborateDoc", this._mapiAppointment.CollaborateDoc);

            this._mapiAppointment.NetShowUrl = "TestNetShowUrl";
            Assert.AreEqual("TestNetShowUrl", this._mapiAppointment.NetShowUrl);

            this._mapiAppointment.OnlinePassword = "TestOnlinePassword";
            Assert.AreEqual("TestOnlinePassword", this._mapiAppointment.OnlinePassword);

            this._mapiAppointment.SendMeetingAsIcal = true;
            Assert.IsTrue(this._mapiAppointment.SendMeetingAsIcal.Value);

            //this._mapiAppointment.AutoStartWhen = true;
            //Assert.IsTrue(this._mapiAppointment.AutoStartWhen.Value);
        }
    }
}
