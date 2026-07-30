namespace DRIT.Mail.Mapi.UnitTest
{
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiDelegateInformationTests
    {
        private MapiDelegateInformation _mapiDelegateInformation;

        [TestInitialize]
        public void TestInitialize()
        {

            this._mapiDelegateInformation = new MapiDelegateInformation();
            
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiDelegateInformation.MessageClass = "TestMessageClass";
            Assert.AreEqual("TestMessageClass", this._mapiDelegateInformation.MessageClass);

            this._mapiDelegateInformation.NormalizedSubject = "TestNormalizedSubject";
            Assert.AreEqual("TestNormalizedSubject", this._mapiDelegateInformation.NormalizedSubject);

            this._mapiDelegateInformation.ScheduleInfoDelegatorWantsCopy = true;
            Assert.IsTrue(this._mapiDelegateInformation.ScheduleInfoDelegatorWantsCopy.Value);

            this._mapiDelegateInformation.ScheduleInfoDelegatorWantsInfo = true;
            Assert.IsTrue(this._mapiDelegateInformation.ScheduleInfoDelegatorWantsInfo.Value);

            this._mapiDelegateInformation.ScheduleInfoDelegateNames = new string[] { "TestScheduleInfoDelegateName1", "TestScheduleInfoDelegateName2" };
            CollectionAssert.AreEqual(new string[] { "TestScheduleInfoDelegateName1", "TestScheduleInfoDelegateName2" }, this._mapiDelegateInformation.ScheduleInfoDelegateNames);

            this._mapiDelegateInformation.ScheduleInfoDelegateNamesW = new string[] { "TestScheduleInfoDelegateNameW1", "TestScheduleInfoDelegateNameW2" };
            CollectionAssert.AreEqual(new string[] { "TestScheduleInfoDelegateNameW1", "TestScheduleInfoDelegateNameW2" }, this._mapiDelegateInformation.ScheduleInfoDelegateNamesW);

            var scheduleInfoDelegateEntryIds = new byte[2][];
            scheduleInfoDelegateEntryIds[0] = new byte[] { 1, 2 };
            scheduleInfoDelegateEntryIds[1] = new byte[] { 3, 4 };
            this._mapiDelegateInformation.ScheduleInfoDelegateEntryIds = scheduleInfoDelegateEntryIds;
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiDelegateInformation.ScheduleInfoDelegateEntryIds[0]);

            this._mapiDelegateInformation.DelegateFlags = new int[]{1,2};
            CollectionAssert.AreEqual(new int[] { 1, 2 }, this._mapiDelegateInformation.DelegateFlags);

            this._mapiDelegateInformation.ScheduleInfoDontMailDelegates = true;
            Assert.IsTrue(this._mapiDelegateInformation.ScheduleInfoDontMailDelegates.Value);

            this._mapiDelegateInformation.FreeBusyCountMonths = 2;
            Assert.AreEqual(2, this._mapiDelegateInformation.FreeBusyCountMonths);

            this._mapiDelegateInformation.ScheduleInfoAutoAcceptAppointments = true;
            Assert.IsTrue(this._mapiDelegateInformation.ScheduleInfoAutoAcceptAppointments.Value);

            this._mapiDelegateInformation.ScheduleInfoDisallowRecurringAppts = true;
            Assert.IsTrue(this._mapiDelegateInformation.ScheduleInfoDisallowRecurringAppts.Value);

            this._mapiDelegateInformation.ScheduleInfoDisallowOverlappingAppts = true;
            Assert.IsTrue(this._mapiDelegateInformation.ScheduleInfoDisallowOverlappingAppts.Value);

            this._mapiDelegateInformation.ScheduleInfoAppointmentTombstone = new byte[] { 1, 2 };
            CollectionAssert.AreEqual(new byte[] { 1, 2 }, this._mapiDelegateInformation.ScheduleInfoAppointmentTombstone);
        }
    }
}
