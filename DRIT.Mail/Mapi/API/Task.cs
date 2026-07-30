using System.IO;
using DRIT.Mail.Mapi.Property;
using DRIT.Mail.Mapi.Structures.OXCDATA;

namespace DRIT.Mail.Mapi.API
{
    using System;

    using DRIT.Mail.Mapi;
    using DRIT.Mail.Mapi.API.Tasks;
    using DRIT.Mail.Mapi.Structures.OXOCAL;
    // removed Ensure usage

    /// <summary>
    ///     Represents a task item (IPM.Task), extending <see cref="Message"/> with
    ///     task-specific properties defined in [MS-OXOTASK].
    /// </summary>
    public class Task : Message
    {
        internal const string TaskMessageClass = "IPM.Task";

        private MapiTask _mapiTask;


        /// <summary>
        ///     Initialises a new instance of <see cref="Task"/> backed by the given MAPI task node.
        /// </summary>
        /// <param name="mapiTask">The underlying MAPI task property accessor.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="mapiTask"/> is <see langword="null"/>.</exception>
        public Task(MapiTask mapiTask):base(mapiTask)
        {
            if (mapiTask == null) throw new ArgumentNullException(nameof(mapiTask));
            this._mapiTask = mapiTask;
        }

        /// <summary>
        ///     Creates a new <see cref="Task"/> with default property values applied.
        /// </summary>
        /// <param name="mapiTask">The underlying MAPI task node.</param>
        /// <returns>A new <see cref="Task"/> instance with default values set.</returns>
        public static Task CreateNew(MapiTask mapiTask)
        {
            var task = new Task(mapiTask);
            task.SetDefaultValues();
            return task;
        }

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        protected override void SetDefaultValues()
        {
            base.SetDefaultValues();
            
            this.Class = API.Class.Task;
            
            this._mapiTask.IconIndex = 1280;
            //TODO PidTagSearchKey
            

            this._mapiTask.SetBoolean(PropertySetIdentifier.Common, Constants.PidLidReminderSet,false);
            this._mapiTask.TaskState = 1;
            this.Status = TaskStatus.NotStarted;
            this._mapiTask.SetInteger32(PropertySetIdentifier.Common, Constants.PidLidSideEffects, 272);
            this._mapiTask.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskComplete, false);
            this.PercentComplete = 0;
            this.ActualWork = 0;
            this.EstimatedWork = 0;
            this._mapiTask.TaskNoCompute = false;
            this._mapiTask.TaskFFixOffline = false;
            this._mapiTask.TaskOwnership = 0;
            this._mapiTask.TaskAcceptanceState = 0;
            this._mapiTask.SetNull(PropertySetIdentifier.Task,Constants.PidLidTaskRole,PropertyType.PtypString);
            this._mapiTask.TaskVersion = 0;
            this._mapiTask.SetNull(PropertySetIdentifier.Task, Constants.PidLidTaskAssigner, PropertyType.PtypString);
            this._mapiTask.TaskOwner = "Unknown";
            this._mapiTask.TeamTask = false;
            this._mapiTask.TaskOrdinal = -1000;
            this._mapiTask.TaskFRecurring = false;
           
            
            this._mapiTask.CommonStart = new DateTime(2015,10,7,10,0,0);
            this._mapiTask.CommonEnd = new DateTime(2015, 10, 7, 10, 0, 0);
            
            
            this._mapiTask.SetTime(PropertySetIdentifier.Common, 34208, DateTime.Now);
            this._mapiTask.SetString(PropertySetIdentifier.Common, 34209, "5555555");
            
        }

        /// <summary>
        ///     Gets or sets the actual number of minutes the user has worked on the task.
        /// </summary>
        /// <remarks>
        ///     Must be between 0 and 1,525,252,319 inclusive.
        ///     Reference: MS-OXOTASK 2.2.2.2.6 PidLidTaskActualEffort Property
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is outside the valid range.</exception>
        public int? ActualWork
        {
            get
            {
                return this._mapiTask.TaskActualEffort;
            }

            set
            {
                if (value.HasValue)
                {
                    if (value.Value < 0 || value.Value > 1525252319)
                        throw new ArgumentOutOfRangeException(nameof(value), "ActualWork must be between 0 and 1525252319 inclusive.");
                }
                this._mapiTask.TaskActualEffort = value;
            }
        }

        /// <summary>
        ///     Gets or sets the assignment state of the task (not assigned, assignee's copy, assigner's copy, or conflict).
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.10 PidLidTaskState Property
        /// </remarks>
        public TaskState? AssignmentState
        {
            get
            {
                if (!this._mapiTask.TaskState.HasValue)
                {
                    return null;
                }

                return (TaskState)this._mapiTask.TaskState;
            }

            set
            {
                if (value == null)
                {
                    this._mapiTask.TaskState = null;
                    return;
                }

                this._mapiTask.TaskState = (int)value;
            }
        }

        /// <summary>
        ///     Gets or sets the estimated number of minutes the user expects to work on the task.
        /// </summary>
        /// <remarks>
        ///     Must be between 0 and 1,525,252,319 inclusive.
        ///     Reference: MS-OXOTASK 2.2.2.2.5 PidLidTaskEstimatedEffort Property
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is outside the valid range.</exception>
        public int? EstimatedWork
        {
            get
            {
                return this._mapiTask.TaskEstimatedEffort;
            }

            set
            {
                if (value.HasValue)
                {
                    if (value.Value < 0 || value.Value > 1525252319)
                        throw new ArgumentOutOfRangeException(nameof(value), "EstimatedWork must be between 0 and 1525252319 inclusive.");
                }
                this._mapiTask.TaskEstimatedEffort = value;
            }
        }

        /// <summary>
        ///     Gets or sets the completion status of the task.
        ///     Setting to <see cref="TaskStatus.Completed"/> automatically sets <see cref="PercentComplete"/> to 1;
        ///     setting to <see cref="TaskStatus.NotStarted"/> resets it to 0.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.2 PidLidTaskStatus Property
        /// </remarks>
        public TaskStatus? Status
        {
            get
            {
                if (!this._mapiTask.TaskStatus.HasValue)
                {
                    return null;
                }

                return (TaskStatus)this._mapiTask.TaskStatus;
            }

            set
            {
                if (value == null)
                {
                    this._mapiTask.TaskStatus = null;
                    return;
                }

                this._mapiTask.TaskStatus = (int)value;

                if (value.Value == TaskStatus.NotStarted && this.PercentComplete != 0)
                {
                    this.PercentComplete = 0;
                }

                if (value.Value == TaskStatus.Completed && this.PercentComplete != 1)
                {
                    this.PercentComplete = 1;
                }
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates the progress the user has made on a task.
        /// </summary>
        /// <remarks>
        ///     The value MUST be a number greater than or equal to 0.0 and less than or equal to 1.0, where 1.0 indicates that
        ///     work is completed and 0.0 indicates that work has not begun.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.3 PidLidPercentComplete Property
        ///     </para>
        /// </remarks>
        public double? PercentComplete
        {
            get
            {
                return this._mapiTask.PercentComplete;
            }

            set
            {
                if (value.HasValue)
                {
                    if (value.Value < 0 || value.Value > 1)
                        throw new ArgumentOutOfRangeException(nameof(value), "PercentComplete must be between 0 and 1 inclusive.");
                }
                

                this._mapiTask.PercentComplete = value;

                if (value == 1 && this.Status != TaskStatus.Completed)
                {
                    this.Status = TaskStatus.Completed;
                }
            }
        }

        //TODO Midnight component
        /// <summary>
        ///     Gets or sets the date on which the user expects to begin the task.
        ///     Returns <see langword="null"/> when the underlying value is the "no date" sentinel.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.8 PidLidTaskStartDate Property
        /// </remarks>
        public DateTime? StartDate
        {
            get
            {
                if (this._mapiTask.TaskStartDate.HasValue
                    && this._mapiTask.TaskStartDate.Value == DateTime.FromFileTimeUtc(0x5AE980E0))
                {
                    return null;
                }

                return this._mapiTask.TaskStartDate;
            }

            set
            {
                this._mapiTask.TaskStartDate = value;
            }
        }

        /// <summary>
        ///     Gets or sets the date by which the user expects to finish the task.
        ///     Returns <see langword="null"/> when the underlying value is the "no date" sentinel.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.9 PidLidTaskDueDate Property
        /// </remarks>
        public DateTime? DueDate
        {
            get
            {
                if (this._mapiTask.TaskDueDate.HasValue
                    && this._mapiTask.TaskDueDate.Value == DateTime.FromFileTimeUtc(0x5AE980E0))
                {
                    return null;
                }

                return this._mapiTask.TaskDueDate;
            }

            set
            {
                this._mapiTask.TaskDueDate = value;
            }
        }

        /// <summary>
        ///     Gets or sets the date on which the user completed the task.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.11 PidLidTaskDateCompleted Property
        /// </remarks>
        public DateTime? DateCompleted
        {
            get
            {
                

                return this._mapiTask.TaskDateCompleted;
            }

            set
            {
                this._mapiTask.TaskDateCompleted = value;
            }
        }

        /// <summary>
        ///     Gets the date and time of the most recent change to this task. Updated automatically by <see cref="Save"/>.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.22 PidLidTaskLastUpdate Property
        /// </remarks>
        public DateTime? LastUpdate
        {
            get
            {


                return this._mapiTask.TaskLastUpdate;
            }

            private set
            {
                this._mapiTask.TaskLastUpdate = value;
            }
        }

        private RecurrencePatternStructure _recurrence;

        /// <summary>
        ///     Gets the recurrence pattern for this task.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.21 PidLidTaskRecurrence Property
        /// </remarks>
        internal RecurrencePatternStructure Recurrence
        {
            get
            {
                if (this._recurrence == null)
                {
                    var value = this._mapiTask.TaskRecurrence;
                    this._recurrence = new RecurrencePatternStructure();
                    if (value != null)
                    {
                        this._recurrence.Read(value);
                    }
                }

                return this._recurrence;
            }
        }
        /// <summary>
        ///     Saves property changes and updates <see cref="LastUpdate"/> to the current time.
        /// </summary>
        public override void Save()
        {
            base.Save();
            this.LastUpdate = DateTime.Now;
        }
    }
}
