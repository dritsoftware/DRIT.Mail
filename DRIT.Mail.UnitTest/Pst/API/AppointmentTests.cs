namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.LTPLayer.PropertyContext;
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.Structures.OXCDATA;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;
    using DRIT.Mail.Pst.NDBLayer;
    using DRIT.Mail.Pst.PhysicalLayout;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Calendar;

    [TestClass]
    public class AppointmentTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiAppointment _mapiAppointment;

        private Appointment _appointment;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiAppointment = new MapiAppointment(this._propertyStorage, this._propertyStorage);
            this._appointment = new Appointment(this._mapiAppointment,TimeZoneInfo.Local);
        }

        [TestMethod]
        public void Setting_AllDayEvent_true_without_a_time_only_sets_the_flag()
        {
            this._appointment.AllDayEvent = true;

            Assert.IsTrue(this._appointment.AllDayEvent.Value);
            Assert.IsNull(this._appointment.Start);
            Assert.IsNull(this._appointment.End);
        }

        [TestMethod]
        public void Setting_AllDayEvent_true_with_StartUTC_set()
        {
            this._appointment.Start = new DateTime(2010, 1, 5, 2, 1, 4);
            this._appointment.AllDayEvent = true;

            // Midnight in the time zone of the appointment, whatever it is.
            Assert.AreEqual(new DateTime(2010, 1, 5, 0, 0, 0), this._appointment.Start.Value);
            Assert.AreEqual(new DateTime(2010, 1, 6, 0, 0, 0), this._appointment.End.Value);

            Assert.IsTrue(this._appointment.AllDayEvent.Value);
            Assert.AreEqual(1, this._appointment.Duration.Value.TotalDays);
        }

        [TestMethod]
        public void Setting_AllDayEvent_true_with_EndUTC_set()
        {
            this._appointment.End = new DateTime(2010, 1, 5, 2, 1, 4);
            this._appointment.AllDayEvent = true;

            Assert.AreEqual(new DateTime(2010, 1, 5, 0, 0, 0), this._appointment.Start.Value);
            Assert.AreEqual(new DateTime(2010, 1, 6, 0, 0, 0), this._appointment.End.Value);

            Assert.IsTrue(this._appointment.AllDayEvent.Value);
            Assert.AreEqual(1, this._appointment.Duration.Value.TotalDays);
        }

        [TestMethod]
        public void Start_End()
        {
            Assert.IsNull(this._appointment.Start);
            Assert.IsNull(this._appointment.End);

            this._appointment.Start = new DateTime(2010, 1, 2);
            this._appointment.End = new DateTime(2010, 1, 3);

            Assert.AreEqual(new DateTime(2010, 1, 2), this._appointment.Start);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._appointment.End);

            this._appointment.Start = null;
            this._appointment.End = null;
        }

        [TestMethod]
        public void Test()
        {
            this._appointment.AuxiliaryFlags.Copied = true;
            Assert.IsTrue(this._appointment.AuxiliaryFlags.Copied);

            this._appointment.AuxiliaryFlags.ForceMeetingResponse = true;
            Assert.IsTrue(this._appointment.AuxiliaryFlags.ForceMeetingResponse);

            this._appointment.AuxiliaryFlags.Forwarded = true;
            Assert.IsTrue(this._appointment.AuxiliaryFlags.Forwarded);

            this._appointment.AuxiliaryFlags.RepairUpdateMessage = true;
            Assert.IsTrue(this._appointment.AuxiliaryFlags.RepairUpdateMessage);

            Assert.IsNull(this._appointment.BusyStatus);
            this._appointment.BusyStatus = BusyStatus.Busy;
            Assert.AreEqual(BusyStatus.Busy, this._appointment.BusyStatus);
            Assert.AreEqual(0x00000002, this._mapiAppointment.BusyStatus);
            this._appointment.BusyStatus = null;
            Assert.IsNull(this._appointment.BusyStatus);

            this._appointment.ClipEnd = new DateTime(2010,1,2);
            Assert.AreEqual(new DateTime(2010, 1, 2),this._appointment.ClipEnd);

            this._appointment.ClipStart = new DateTime(2010,1,3);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._appointment.ClipStart);

            Assert.IsNull(this._appointment.Duration);

            this._appointment.IsRecurring = true;
            Assert.IsTrue(this._appointment.IsRecurring.Value);

            Assert.IsNotNull(this._appointment.GlobalObjectId);

            this._appointment.Location = "TestLocation";
            Assert.AreEqual("TestLocation",this._appointment.Location);

            Assert.IsNull(this._appointment.ResponseStatus);
            this._appointment.ResponseStatus = ResponseStatus.Organized;
            Assert.AreEqual(ResponseStatus.Organized, this._appointment.ResponseStatus);
            Assert.AreEqual(0x00000001, this._mapiAppointment.ResponseStatus);
            this._appointment.ResponseStatus = null;
            Assert.IsNull(this._appointment.ResponseStatus);

            this._appointment.Sequence = 5;
            Assert.AreEqual(5,this._appointment.Sequence);

            this._appointment.StateFlags.Meeting = true;
            Assert.IsTrue(this._appointment.StateFlags.Meeting);

            this._appointment.StateFlags.Received = true;
            Assert.IsTrue(this._appointment.StateFlags.Received);

            this._appointment.StateFlags.Canceled = true;
            Assert.IsTrue(this._appointment.StateFlags.Canceled);

            this._mapiAppointment.Subject = "TestSubject";
            Assert.AreEqual("TestSubject", this._appointment.Subject);
        }

        [TestMethod]
        public void Categories()
        {
            Assert.AreEqual(0, this._appointment.Categories.Count);
            this._appointment.Categories.Add("Category1");
            this._appointment.Categories.Add("Category2");
            this._appointment.Save();
            Assert.AreEqual(2, this._appointment.Categories.Count);
            Assert.AreEqual(2, this._mapiAppointment.Categories.Length);
            Assert.AreEqual("Category1", this._mapiAppointment.Categories[0]);
            Assert.AreEqual("Category2", this._mapiAppointment.Categories[1]);
        }

        [TestMethod]
        public void ClientIntent()
        {
            this._appointment.ClientIntent.Manager = true;
            Assert.IsTrue(this._appointment.ClientIntent.Manager);

            this._appointment.ClientIntent.Delegate = true;
            Assert.IsTrue(this._appointment.ClientIntent.Delegate);

            this._appointment.ClientIntent.DeletedWithNoResponse = true;
            Assert.IsTrue(this._appointment.ClientIntent.DeletedWithNoResponse);

            this._appointment.ClientIntent.DeletedExceptionWithNoResponse = true;
            Assert.IsTrue(this._appointment.ClientIntent.DeletedExceptionWithNoResponse);

            this._appointment.ClientIntent.RespondedTentative = true;
            Assert.IsTrue(this._appointment.ClientIntent.RespondedTentative);

            this._appointment.ClientIntent.RespondedAccept = true;
            Assert.IsTrue(this._appointment.ClientIntent.RespondedAccept);

            this._appointment.ClientIntent.RespondedDecline = true;
            Assert.IsTrue(this._appointment.ClientIntent.RespondedDecline);

            this._appointment.ClientIntent.ModifiedStartTime = true;
            Assert.IsTrue(this._appointment.ClientIntent.ModifiedStartTime);

            this._appointment.ClientIntent.ModifiedEndTime = true;
            Assert.IsTrue(this._appointment.ClientIntent.ModifiedEndTime);

            this._appointment.ClientIntent.ModifiedLocation = true;
            Assert.IsTrue(this._appointment.ClientIntent.ModifiedLocation);

            this._appointment.ClientIntent.RespondedExceptionDecline = true;
            Assert.IsTrue(this._appointment.ClientIntent.RespondedExceptionDecline);

            this._appointment.ClientIntent.Canceled = true;
            Assert.IsTrue(this._appointment.ClientIntent.Canceled);

            this._appointment.ClientIntent.ExceptionCanceled = true;
            Assert.IsTrue(this._appointment.ClientIntent.ExceptionCanceled);
        }

        [TestMethod]
        public void Recurrence()
        {
            Assert.IsNotNull(this._appointment.Recurrence);
        }

        [TestMethod]
        public void UnsendableRecipients()
        {
            Assert.IsNotNull(this._appointment.UnsendableRecipients);
            //TODO Convert from Recipient
            var recipientRow = new RecipientRow();
            recipientRow.AddressType = "SMTP";
            recipientRow.DisplayName = "Test";
            recipientRow.EmailAddress = "test@test.com";
            this._appointment.UnsendableRecipients.RecipientRows.Add(recipientRow);
        }

        [TestMethod]
        public void Constructor_SetsInnerAppointment()
        {
            using (var fileStream = new MemoryStream())
            {
                var file = new PstFile(fileStream);
                var node = file.NodeDatabase.AddNode(NidType.NID_TYPE_NORMAL_MESSAGE);

                var propertyContext = PropertyContextReaderWriter.Create(file.NodeDatabase, node);
                var mapiPropertyReaderWriter = new PropertyContextMapiPropertyReaderWriter(propertyContext, file.NamePropertyLookupMap);
                var pstMapiAppointment = new PstMapiAppointment(mapiPropertyReaderWriter);

                var pstAppointment = new PstAppointment(pstMapiAppointment);

                Assert.IsNotNull(pstAppointment);
                Assert.AreSame(pstMapiAppointment, pstAppointment.PstMapiAppointment);
            }
        }
    }
}
