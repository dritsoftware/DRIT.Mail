namespace DRIT.Mail.Mapi.UnitTest
{
    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class MapiTaskTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiTask _mapiTask;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiTask = new MapiTask(this._propertyStorage,this._propertyStorage);
        }

        [TestMethod]
        public void Properties()
        {
            this._mapiTask.MessageClass = "IPM";
            Assert.AreEqual("IPM", this._mapiTask.MessageClass);

            this._mapiTask.CommonStart = new DateTime(2010, 1, 10);
            Assert.AreEqual(new DateTime(2010, 1, 10), this._mapiTask.CommonStart);

            this._mapiTask.CommonEnd = new DateTime(2010, 1, 11);
            Assert.AreEqual(new DateTime(2010, 1, 11), this._mapiTask.CommonEnd);

            this._mapiTask.IconIndex = 0x00000501;
            Assert.AreEqual(0x00000501, this._mapiTask.IconIndex);

            this._mapiTask.TaskMode = 0;
            Assert.AreEqual(0, this._mapiTask.TaskMode);

            this._mapiTask.TaskStatus = 0x00000001;
            Assert.AreEqual(0x00000001, this._mapiTask.TaskStatus);

            this._mapiTask.PercentComplete = 0.2;
            Assert.AreEqual(0.2, this._mapiTask.PercentComplete);

            this._mapiTask.TaskStartDate = new DateTime(2010, 1, 12);
            Assert.AreEqual(new DateTime(2010, 1, 12), this._mapiTask.TaskStartDate);

            this._mapiTask.TaskDueDate = new DateTime(2010, 1, 13);
            Assert.AreEqual(new DateTime(2010, 1, 13), this._mapiTask.TaskDueDate);

            this._mapiTask.TaskResetReminder = true;
            Assert.AreEqual(true, this._mapiTask.TaskResetReminder);
            this._mapiTask.TaskResetReminder = null;

            this._mapiTask.TaskAccepted = true;
            Assert.AreEqual(true, this._mapiTask.TaskAccepted);
            this._mapiTask.TaskAccepted = null;

            this._mapiTask.TaskDeadOccurrence = true;
            Assert.AreEqual(true, this._mapiTask.TaskDeadOccurrence);
            this._mapiTask.TaskDeadOccurrence = null;

            this._mapiTask.TaskDateCompleted = new DateTime(2010, 1, 14);
            Assert.AreEqual(new DateTime(2010, 1, 14), this._mapiTask.TaskDateCompleted);

            this._mapiTask.TaskLastUpdate = new DateTime(2010, 1, 15);
            Assert.AreEqual(new DateTime(2010, 1, 15), this._mapiTask.TaskLastUpdate);

            this._mapiTask.TaskActualEffort = 1;
            Assert.AreEqual(1, this._mapiTask.TaskActualEffort);
            this._mapiTask.TaskActualEffort = null;

            this._mapiTask.TaskEstimatedEffort = 2;
            Assert.AreEqual(2, this._mapiTask.TaskEstimatedEffort);
            this._mapiTask.TaskEstimatedEffort = null;

            this._mapiTask.TaskVersion = 3;
            Assert.AreEqual(3, this._mapiTask.TaskVersion);
            this._mapiTask.TaskVersion = null;

            this._mapiTask.TaskState = 0x00000002;
            Assert.AreEqual(0x00000002, this._mapiTask.TaskState);
            this._mapiTask.TaskState = null;

            this._mapiTask.TaskRecurrence = new byte[] { 1, 2, 3 };
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, this._mapiTask.TaskRecurrence);
            this._mapiTask.TaskRecurrence = null;

            this._mapiTask.TaskAssigners = new byte[] { 4, 5, 6 };
            CollectionAssert.AreEqual(new byte[] { 4, 5, 6 }, this._mapiTask.TaskAssigners);
            this._mapiTask.TaskAssigners = null;

            this._mapiTask.TaskStatusOnComplete = true;
            Assert.AreEqual(true, this._mapiTask.TaskStatusOnComplete);
            this._mapiTask.TaskStatusOnComplete = null;

            this._mapiTask.TaskHistory = 0x00000005;
            Assert.AreEqual(0x00000005, this._mapiTask.TaskHistory);
            this._mapiTask.TaskHistory = null;

            this._mapiTask.TaskUpdates = true;
            Assert.AreEqual(true, this._mapiTask.TaskUpdates);
            this._mapiTask.TaskUpdates = null;

            this._mapiTask.TaskComplete = true;
            Assert.AreEqual(true, this._mapiTask.TaskComplete);
            this._mapiTask.TaskComplete = null;

            this._mapiTask.TaskFCreator = true;
            Assert.AreEqual(true, this._mapiTask.TaskFCreator);
            this._mapiTask.TaskFCreator = null;

            this._mapiTask.TaskOwner = "TestTaskOwner";
            Assert.AreEqual("TestTaskOwner", this._mapiTask.TaskOwner);
            this._mapiTask.TaskOwner = null;

            this._mapiTask.TaskMultipleRecipients = 0x00001000;
            Assert.AreEqual(0x00001000, this._mapiTask.TaskMultipleRecipients);
            this._mapiTask.TaskMultipleRecipients = 0x00001000;

            this._mapiTask.TaskAssigner = "TestTaskAssigner";
            Assert.AreEqual("TestTaskAssigner", this._mapiTask.TaskAssigner);
            this._mapiTask.TaskAssigner = null;

            this._mapiTask.TaskLastUser = "TestTaskLastUser";
            Assert.AreEqual("TestTaskLastUser", this._mapiTask.TaskLastUser);
            this._mapiTask.TaskLastUser = null;

            this._mapiTask.TaskOrdinal = 4;
            Assert.AreEqual(4, this._mapiTask.TaskOrdinal);
            this._mapiTask.TaskOrdinal = null;

            this._mapiTask.TaskLastDelegate = "TestTaskLastDelegate";
            Assert.AreEqual("TestTaskLastDelegate", this._mapiTask.TaskLastDelegate);
            this._mapiTask.TaskLastDelegate = null;

            this._mapiTask.TaskFRecurring = true;
            Assert.AreEqual(true, this._mapiTask.TaskFRecurring);
            this._mapiTask.TaskFRecurring = null;

            this._mapiTask.TaskOwnership = 0x00000001;
            Assert.AreEqual(0x00000001, this._mapiTask.TaskOwnership);
            this._mapiTask.TaskOwnership = 0x00000001;

            this._mapiTask.TaskAcceptanceState = 0x00000003;
            Assert.AreEqual(0x00000003, this._mapiTask.TaskAcceptanceState);
            this._mapiTask.TaskAcceptanceState = 0x00000003;

            this._mapiTask.TaskFFixOffline = true;
            Assert.AreEqual(true, this._mapiTask.TaskFFixOffline);
            this._mapiTask.TaskFFixOffline = null;

            this._mapiTask.TaskGlobalId = new byte[] { 7, 8, 9 };
            CollectionAssert.AreEqual(new byte[] { 7, 8, 9 }, this._mapiTask.TaskGlobalId);
            this._mapiTask.TaskGlobalId = null;

            this._mapiTask.TaskCustomFlags = 5;
            Assert.AreEqual(5, this._mapiTask.TaskCustomFlags);
            this._mapiTask.TaskCustomFlags = null;

            this._mapiTask.TaskRole = "TestTaskRole";
            Assert.AreEqual("TestTaskRole", this._mapiTask.TaskRole);
            this._mapiTask.TaskRole = null;

            this._mapiTask.TaskNoCompute = true;
            Assert.AreEqual(true, this._mapiTask.TaskNoCompute);
            this._mapiTask.TaskNoCompute = null;

            this._mapiTask.TeamTask = true;
            Assert.AreEqual(true, this._mapiTask.TeamTask);
            this._mapiTask.TeamTask = null;
        }

    }
}
