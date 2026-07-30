namespace DRIT.Mail.Pst.UnitTest.API.Calendar
{
    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Mapi.Structures.OXCDATA;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Calendar;

    [TestClass]
    public class AppointmentUnsendableRecipientsTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiAppointment _mapiAppointment;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiAppointment = new MapiAppointment(this._propertyStorage, this._propertyStorage);
        }

        [TestMethod]
        public void Test()
        {
            var appointmentUnsendableRecipients = new AppointmentUnsendableRecipients(this._mapiAppointment);

            var row1 = new RecipientRow();
            row1.DisplayName = "TestDisplayName1";
            row1.DisplayType = RecipientRowDisplayType.DistributionList;
            
            appointmentUnsendableRecipients.RecipientRows.Add(row1);

            appointmentUnsendableRecipients.Write();

            var actualAppointmentUnsendableRecipients = new AppointmentUnsendableRecipients(this._mapiAppointment);

            Assert.AreEqual("TestDisplayName1",actualAppointmentUnsendableRecipients.RecipientRows[0].DisplayName);
        }
    }
}
