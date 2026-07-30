namespace DRIT.Mail.Pst.UnitTest.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API;
    using DRIT.Mail.Pst.API;
    using DRIT.Mail.Pst.MessagingLayer;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using DRIT.Mail.Mapi.API.Tasks;

    [TestClass]
    public class TaskTests
    {
        private StubMapiPropertyReaderWriter _propertyStorage;

        private MapiTask _mapiTask;

        private Task _task;

        [TestInitialize]
        public void TestInitialize()
        {
            this._propertyStorage = new StubMapiPropertyReaderWriter();
            this._mapiTask = new MapiTask(this._propertyStorage, this._propertyStorage);
            this._task = Task.CreateNew(this._mapiTask);
        }

        [TestMethod]
        public void Test()
        {
            this._task.ActualWork = 5;
            Assert.AreEqual(5, this._task.ActualWork);

            Assert.AreEqual(TaskState.NotAssigned,this._task.AssignmentState);
            this._task.AssignmentState = TaskState.AssignersCopyRejected;
            Assert.AreEqual(TaskState.AssignersCopyRejected, this._task.AssignmentState.Value);
            Assert.AreEqual(0x00000004, this._mapiTask.TaskState.Value);
            this._task.AssignmentState = null;
            Assert.IsNull(this._task.AssignmentState);

            Assert.AreEqual(Class.Task,this._task.Class);

            this._task.EstimatedWork = 6;
            Assert.AreEqual(6, this._task.EstimatedWork);

            Assert.AreEqual(TaskStatus.NotStarted,this._task.Status);
            this._task.Status = TaskStatus.Deferred;
            Assert.AreEqual(TaskStatus.Deferred, this._task.Status.Value);
            Assert.AreEqual(0x00000004, this._mapiTask.TaskStatus.Value);
            this._task.Status = null;
            Assert.IsNull(this._task.Status);
        }

        /// <summary>
        ///     
        /// </summary>
        /// <remarks>
        ///     If PercentComplete is already set to desired value it should not set again.
        /// </remarks>
        [TestMethod]
        public void TaskStatus_PercentComplete()
        {
            this._task.Status = TaskStatus.Completed;
            Assert.AreEqual(1, this._task.PercentComplete);

            this._task.Status = TaskStatus.Completed;
            Assert.AreEqual(1, this._task.PercentComplete);

            this._task.Status = TaskStatus.NotStarted;
            Assert.AreEqual(0, this._task.PercentComplete);

            this._task.Status = TaskStatus.NotStarted;
            Assert.AreEqual(0, this._task.PercentComplete);
        }

        [TestMethod]
        public void Setting_PercentComplete_to_1_should_set_Status()
        {
            this._task.PercentComplete = 1;
            Assert.AreEqual(TaskStatus.Completed,this._task.Status);
        }

        [TestMethod]
        public void Dates()
        {
            this._task.StartDate = new DateTime(2010,1,2);
            this._task.DueDate = new DateTime(2010,1,3);
            this._task.DateCompleted = new DateTime(2010,1,4);

            Assert.AreEqual(new DateTime(2010, 1, 2), this._task.StartDate);
            Assert.AreEqual(new DateTime(2010, 1, 3), this._task.DueDate);
            Assert.AreEqual(new DateTime(2010, 1, 4), this._task.DateCompleted);
        }

        [TestMethod]
        public void Dates_value_0x5AE980E0_should_represent_null()
        {
            this._mapiTask.TaskStartDate = DateTime.FromFileTimeUtc(0x5AE980E0);
            this._mapiTask.TaskDueDate = DateTime.FromFileTimeUtc(0x5AE980E0);

            Assert.IsNull(this._task.StartDate);
            Assert.IsNull(this._task.DueDate);
        }

        [TestMethod]
        public void Save_should_set_LastUpdate()
        {
            this._task.StartDate = new DateTime(2010, 1, 2);
            this._task.Save();
            //TODO Shim
            Assert.AreEqual(DateTime.Now.Day,this._task.LastUpdate.Value.Day);
        }
    }
}
