namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Represent a task that the user wants to accomplish.
    /// </summary>
    /// <remarks>
    ///     The properties of a Task object specify the due date, assignment status, and anticipated 
    ///     work effort, among other things. A Task object is created in the Tasks folder of a message store. 
    ///     Once a Task object is created, the task can be assigned. Task assignments are made, confirmed, 
    ///     and updated through the use of task communications, which include task requests, task 
    ///     acceptances, task rejections, and task updates. The Task-Related Objects Protocol also allows a 
    ///     series of tasks to be generated from a single Task object with a recurrence pattern.
    ///     <para>
    ///         Reference: MS-OXOTASK 1.3 Overview
    ///     </para>
    /// </remarks>
    public class MapiTask : MapiMessage
    {
        /// <summary>
        /// The MessageClassName method.
        /// </summary>
        public const string MessageClassName = "IPM.Task";

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiTask"/> class.
        /// </summary>
        public MapiTask()
            : this(new StubMapiPropertyReaderWriter())
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MapiTask"/> class.
        /// </summary>
        internal MapiTask(AbstractMapiPropertyReaderWriter mapiPropertyReaderWriter)
            : this(mapiPropertyReaderWriter, mapiPropertyReaderWriter)
        {
           
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mapiPropertyReader"></param>
        /// <param name="mapiPropertyWriter"></param>
        internal MapiTask(IMapiPropertyReader mapiPropertyReader, IMapiPropertyWriter mapiPropertyWriter)
            : base(mapiPropertyReader, mapiPropertyWriter)
        {
        }

        #region Additional Property Constraints

        /// <summary>
        ///     Gets or sets the type of the Message object.
        /// </summary>
        /// <remarks>
        ///     The value MUST be "IPM.Task" or begin with "IPM.Task.". The string is caseinsensitive.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.1.1 PidTagMessageClass Property
        ///     </para>
        /// </remarks>
        public override string MessageClass
        {
            get
            {
                return this.GetString(Constants.PidTagMessageClass);
            }

            set
            {
                this.SetString(Constants.PidTagMessageClass, value);
            }
        }

        #endregion

        #region 2.2.2.1.2 Body Properties
        /// <summary>
        ///     Gets or sets the Coordinated Universal Time (UTC) equivalent of the TaskStartDate property.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.1.3 PidLidCommonStart Property
        /// </remarks>
        public override DateTime? CommonStart
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Messaging, Constants.PidLidCommonStart);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Messaging, Constants.PidLidCommonStart, value);
            }
        }

        /// <summary>
        ///     Gets or sets the UTC equivalent of the TaskDueDate property.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.1.4 PidLidCommonEnd Property
        /// </remarks>
        public override DateTime? CommonEnd
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Messaging, Constants.PidLidCommonEnd);
            }
            set
            {
                this.SetTime(PropertySetIdentifier.Messaging, Constants.PidLidCommonEnd, value);
            }
        }

        /// <summary>
        ///     Gets or sets which icon is to be used by a user interface to represent the Task object. If this property exists, its value
        ///     is a hint to the client's user interface.     
        /// </summary>
        /// <remarks>
        ///     The user interface can ignore the value and use another method of determining which icon to display to the user.
        ///     <para>
        ///         The value is one of the following.
        ///     </para>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000501</term>
        ///             <description>The Task object has not been assigned and is a recurring task.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000502</term>
        ///             <description>The Task object is the task assignee's copy of the Task object.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000503</term>
        ///             <description>The Task object is the task assigner's copy of the Task object.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000500</term>
        ///             <description>None of the other conditions apply.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.1.5 PidTagIconIndex Property
        ///     </para>
        /// </remarks>
        public int? IconIndex
        {
            get
            {
                return this.GetNullableInteger32(Constants.PidTagIconIndex);
            }

            set
            {
                this.SetInteger32(Constants.PidTagIconIndex, value);
            }
        }

        #endregion

        #region Task Specific Properties

        /// <summary>
        ///     Gets or sets a value that has no meaning and is set to zero.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.1 PidLidTaskMode Property
        /// </remarks>
        public int? TaskMode
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskMode);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskMode, value);
            }
        }

        /// <summary>
        ///     Gets or sets the status of the user's progress on the task.
        /// </summary>
        /// <remarks>
        ///     The value is one of the following. 
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>
        ///                 The user has not started work on the Task object. If the property is set to this value, the
        ///                 value of the PercentComplete property MUST be 0.0.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>
        ///                 The user's work on this Task object is in progress. If the property is set to this value, the
        ///                 value of the PercentComplete property MUST be greater than 0.0 and less than 1.0.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>
        ///                 The user's work on this Task object is complete. If the property is set to this value, the
        ///                 value of the PidLidPercentComplete property MUST be 1.0, the value of the TaskDateCompleted property
        ///                 MUST be the current date, and the value of the TaskComplete property MUST be 0x01.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>The user is waiting on somebody else.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>The user has deferred work on the Task object.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.2 PidLidTaskStatus Property
        ///     </para>
        /// </remarks>
        public int? TaskStatus
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskStatus);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskStatus, value);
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
                return this.MapiPropertyReader.GetNullableFloating64(
                    PropertySetIdentifier.Task,
                    Constants.PidLidPercentComplete);
            }

            set
            {
                this.SetFloating64(
                    PropertySetIdentifier.Task,
                    Constants.PidLidPercentComplete,
                    value);
            }
        }

        /// <summary>
        ///     Gets or sets the date on which the user expects work on the task to begin.
        /// </summary>
        /// <remarks>
        ///     The date is in the user's local time zone. The task has no start date if this property isunset or is set to
        ///     0x5AE980E0 (1,525,252,320).
        ///     If the task has a start date, the value MUST have a time component of 12:00 midnight,
        ///     and the TaskDueDate property and the CommonStart property MUST also be set.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.4 PidLidTaskStartDate Property
        ///     </para>
        /// </remarks>
        public DateTime? TaskStartDate
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Task, Constants.PidLidTaskStartDate);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Task, Constants.PidLidTaskStartDate, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date by which the user expects work on the task to be complete.
        ///     The date is in the user's local time zone.
        /// </summary>
        /// <remarks>
        ///     The task has no due date if this property is unset or is set to 0x5AE980E0 (1,525,252,320).
        ///     However, a due date is optional only if no start date is indicated in the TaskStartDate property.
        ///     If the task has a due date, the value MUST have a time component of 12:00 midnight, and the CommonEnd property MUST
        ///     also be set.
        ///     If the TaskStartDate property has a start date, then the value of this property MUST be greater than or equal
        ///     to the value of the TaskStartDate property.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.5 PidLidTaskDueDate Property
        ///     </para>
        /// </remarks>
        public DateTime? TaskDueDate
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Task, Constants.PidLidTaskDueDate);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Task, Constants.PidLidTaskDueDate, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether future recurring tasks need reminders,
        ///     even though the value of the ReminderSet property is false. 
        /// </summary>
        /// <remarks>
        ///     The TaskResetReminder property is set to true when the task's reminder is dismissed, and is set to false otherwise.
        ///     If this property is left unset, the value false is assumed.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.6 PidLidTaskResetReminder Property
        ///     </para>
        /// </remarks>
        public bool? TaskResetReminder
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskResetReminder);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskResetReminder, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether a task assignee has replied to a task request for this Task object.
        /// </summary>
        /// <remarks>
        ///     The client sets this property to false for a new Task object and to true when a Task object is
        ///     either accepted or rejected.
        ///     If left unset, a value of false is assumed.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.7 PidLidTaskAccepted Property
        ///     </para>
        /// </remarks>
        public bool? TaskAccepted
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskAccepted);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskAccepted, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether a new recurring task remains to be generated.
        /// </summary>
        /// <remarks>
        ///     The client sets this property to false on a new Task object.
        ///     The client sets this property to true when it generates the last recurring task.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.8 PidLidTaskDeadOccurrence Property
        ///     </para>
        /// </remarks>
        public bool? TaskDeadOccurrence
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskDeadOccurrence);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskDeadOccurrence, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date when the user completed work on the task.
        /// </summary>
        /// <remarks>
        ///     This property can be left unset; if set, this property MUST have a time component of 12:00 midnight in the local
        ///     time zone,
        ///     converted to UTC.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.9 PidLidTaskDateCompleted Property
        ///     </para>
        /// </remarks>
        public DateTime? TaskDateCompleted
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Task, Constants.PidLidTaskDateCompleted);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Task, Constants.PidLidTaskDateCompleted, value);
            }
        }

        /// <summary>
        ///     Gets or sets the date and time of the most recent change made to the Task object.
        /// </summary>
        /// <remarks>
        ///     The most recent change is specified by the TaskHistory property. The value is in UTC.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.10 PidLidTaskLastUpdate Property
        ///     </para>
        /// </remarks>
        public DateTime? TaskLastUpdate
        {
            get
            {
                return this.GetNullableTime(PropertySetIdentifier.Task, Constants.PidLidTaskLastUpdate);
            }

            set
            {
                this.SetTime(PropertySetIdentifier.Task, Constants.PidLidTaskLastUpdate, value);
            }
        }

        /// <summary>
        ///     Gets or sets the number of minutes that the user actually spent working on a task.
        /// </summary>
        /// <remarks>
        ///     The value MUST be greater than or equal to zero and less than 0x5AE980DF (1,525,252,319),
        ///     where 480 minutes equal one day and 2400 minutes equal one week (8 hours in a work day and 5 work days in a work
        ///     week).
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.11 PidLidTaskActualEffort Property
        ///     </para>
        /// </remarks>
        public int? TaskActualEffort
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskActualEffort);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskActualEffort, value);    
            }
        }

        /// <summary>
        ///     Gets or sets the number of minutes that the user expects to work on a task.
        /// </summary>
        /// <remarks>
        ///     The value MUST be greater than or equal to zero and less than 0x5AE980DF (1,525,252,319),
        ///     where 480 minutes equal one day and 2400 minutes equal one week (8 hours in a work day and 5 work days in a work
        ///     week).
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.12 PidLidTaskEstimatedEffort Property
        ///     </para>
        /// </remarks>
        public int? TaskEstimatedEffort
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskEstimatedEffort);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskEstimatedEffort, value);
            }
        }

        /// <summary>
        ///     Gets or sets which copy is the latest update of a Task object.
        /// </summary>
        /// <remarks>
        ///     An update with a lower version than the Task object is ignored. When embedding a Task object in a task
        ///     communication,
        ///     the client sets the current version of the embedded Task object on the task communication as well.
        ///     The initial value of this property is 1. The value is incremented only when the Task object is owned by the user.
        ///     The Task object is owned by the user when the TaskState property is set to 0x00000001, 0x00000002, or 0x00000004.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.13 PidLidTaskVersion Property
        ///     </para>
        /// </remarks>
        public int? TaskVersion
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskVersion);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskVersion, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates the current assignment state of the Task object.
        /// </summary>
        /// <remarks>
        ///     The value is one of the following.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>
        ///                 The Task object is not assigned.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>
        ///                 The Task object is the task assignee's copy of an assigned Task object.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>
        ///                 The Task object is the task assigner's copy of an assigned Task object.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>The Task object is the task assigner's copy of a rejected Task object.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>This Task object was created to correspond to a Task object that was embedded in a task 
        ///                 rejection but could not be found locally.
        ///             </description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.14 PidLidTaskState Property
        ///     </para>
        /// </remarks>
        public int? TaskState
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskState);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskState, value);
            }
        }

        /// <summary>
        ///     Gets or sets a RecurrencePattern structure, that provides information about
        ///     recurring tasks.
        ///     Both the DeletedInstanceCount field and the ModifiedInstanceCount field of the RecurrencePattern structure must be
        ///     set zero.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.15 PidLidTaskRecurrence Property
        /// </remarks>
        public byte[] TaskRecurrence
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Task, Constants.PidLidTaskRecurrence);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Task, Constants.PidLidTaskRecurrence, value);
            }
        }

        /// <summary>
        ///     Gets or sets a stack of entries, each representing a task assigner.
        ///     The most recent task assigner (that is, the top of the stack) appears at the end.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.16 PidLidTaskAssigners Property
        /// </remarks>
        public byte[] TaskAssigners
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Task, Constants.PidLidTaskAssigners);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Task, Constants.PidLidTaskAssigners, value);
            }
        }

        /// <summary>
        ///     Gets a value that indicates whether the task assignee has been requested to send an e-mail status report,
        ///     which is an e-mail message with "Task Completed" as the subject, when the task assignee completes the assigned
        ///     task.
        /// </summary>
        /// <remarks>
        ///     The client sets this property to true when the task assignee has been requested to send an e-mail status
        ///     report;
        ///     otherwise, this property is set to false.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.17 PidLidTaskStatusOnComplete Property
        ///     </para>
        /// </remarks>
        public bool? TaskStatusOnComplete
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskStatusOnComplete);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskStatusOnComplete, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates the type of change that was last made to the Task object. 
        /// </summary>
        /// <remarks>
        ///     When the value of this
        ///     property is set,
        ///     the TaskLastUpdate property must also be set to the current time.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000004</term>
        ///             <description>
        ///                 The TaskDueDate property changed.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>
        ///                 Another property was changed.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>
        ///                 The task assignee accepted this Task object.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>The task assignee rejected this Task object.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000005</term>
        ///             <description>
        ///                 The Task object has been assigned to a task assignee.
        ///             </description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.18 PidLidTaskHistory Property
        ///     </para>
        /// </remarks>
        public int? TaskHistory
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskHistory);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskHistory, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether the task assignee has been requested to send a task update
        ///     when the assigned Task object changes.
        /// </summary>
        /// <remarks>
        ///     The client sets this property to true when the task assignee has been requested to send a task update;
        ///     otherwise,
        ///     this property is set to false.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.19 PidLidTaskUpdates Property
        ///     </para>
        /// </remarks>
        public bool? TaskUpdates
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskUpdates);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskUpdates, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value indicates whether the task has been completed.
        /// </summary>
        /// <remarks>
        ///     The client sets this property to nonzero (TRUE) when the task has been completed; otherwise,
        ///     this property is set to zero (FALSE).
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.20 PidLidTaskComplete Property
        ///     </para>
        /// </remarks>
        public bool? TaskComplete
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskComplete);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskComplete, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates that the Task object was originally created by the action of the current user
        ///     or user agent instead of by the processing of a task request.
        /// </summary>
        /// <remarks>
        ///     The client sets this property to true when the user creates the task and to false when the task
        ///     was assigned by another user.
        ///     If this property is left unset, a value of true is assumed.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.21 PidLidTaskFCreator Property
        ///     </para>
        /// </remarks>
        public bool? TaskFCreator
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskFCreator);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskFCreator, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the task owner.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.22 PidLidTaskOwner Property
        /// </remarks>
        public string TaskOwner
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Task, Constants.PidLidTaskOwner);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Task, Constants.PidLidTaskOwner, value);
            }
        }

        /// <summary>
        ///     Gets or sets hints about the recipients of a Task object.
        /// </summary>
        /// <remarks>
        ///     This property can be left unset; if set, it MUST be set to a bitwise OR of zero or more of the following flags.
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Flag name</term>
        ///             <term>Value</term>
        ///             <term>Description</term>
        ///         </listheader>
        ///         <item>
        ///             <term>Sent</term>
        ///             <term>0x00001000</term>
        ///             <term>The Task object has multiple primary recipients.</term>
        ///         </item>
        ///         <item>
        ///             <term>Received</term>
        ///             <term>0x00000002</term>
        ///             <term>
        ///                 Although the "Sent" hint was not present, the client detected that the Task 
        ///                 object has multiple primary recipients.
        ///             </term>
        ///         </item>
        ///         <item>
        ///             <term>Reserved</term>
        ///             <term>0x00000004</term>
        ///             <term>This value has no effect. The client may set this flag to indicate that the Task object is a team task.</term>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.23 PidLidTaskMultipleRecipients Property
        ///     </para>
        /// </remarks>
        public int? TaskMultipleRecipients
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskMultipleRecipients);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskMultipleRecipients, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the user that last assigned the task. If the task has not been assigned, this property is left
        ///     unset.
        /// </summary>
        /// <remarks>
        ///     Because this property is set by the client after the task assignee receives a task request,
        ///     the property will not be set on the task assigner's copy of the Task object.
        ///     When the client adds or removes a task assigner from the stack of task assigners listed in the TaskAssigners
        ///     property,
        ///     this property is set to the added or removed task assigner.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.24 PidLidTaskAssigner Property
        ///     </para>
        /// </remarks>
        public string TaskAssigner
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Task, Constants.PidLidTaskAssigner);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Task, Constants.PidLidTaskAssigner, value);
            }
        }

        /// <summary>
        ///     Gets or sets the the name of the most recent user to have been the task owner.
        /// </summary>
        /// <remarks>
        ///     Before a client sends a task request, it sets this property to the name of the task assigner.
        ///     Before a client sends a task acceptance, it sets this property to the name of the task assignee.
        ///     Before a client sends a task rejection, it sets this property to the name of the task assigner.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.25 PidLidTaskLastUser Property
        ///     </para>
        /// </remarks>
        public string TaskLastUser
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Task, Constants.PidLidTaskLastUser);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Task, Constants.PidLidTaskLastUser, value);
            }
        }

        /// <summary>
        ///     Gets or sets a number that aids custom sorting of Task objects.
        /// </summary>
        /// <remarks>
        ///     This property can be left unset; if set, its value must be greater than 0x800186A0 (-2,147,383,648) and less than
        ///     0x7FFE7960 (2,147,383,648)
        ///     and must be unique among Task objects in the same folder.
        ///     Whenever the client sets this property to a number less than the negative of the current value of the
        ///     OrdinalMost property of the folder,
        ///     the client must also update the OrdinalMost property on the folder.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.26 PidLidTaskOrdinal Property
        ///     </para>
        /// </remarks>
        public int? TaskOrdinal
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskOrdinal);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskOrdinal, value);
            }
        }

        /// <summary>
        ///     Gets or sets the name of the mailbox's delegate who most recently assigned the task.
        /// </summary>
        /// <remarks>
        ///     This property contains an empty string if there is no delegate.
        ///     For details about delegates, see [MS-OXODLGT].
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.27 PidLidTaskLastDelegate Property
        ///     </para>
        /// </remarks>
        public string TaskLastDelegate
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Task, Constants.PidLidTaskLastDelegate);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Task, Constants.PidLidTaskLastDelegate, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates whether the task includes a recurrence pattern.
        /// </summary>
        /// <remarks>
        ///     If this property is unset or is set to false, the task does not include a recurrence pattern.
        ///     If set to true, the TaskRecurrence and TaskDeadOccurrence properties must also be set.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.28 PidLidTaskFRecurring Property
        ///     </para>
        /// </remarks>
        public bool? TaskFRecurring
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskFRecurring);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskFRecurring, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates the role of the current user relative to the Task object.
        /// </summary>
        /// <remarks>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>The Task object is not assigned.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>The Task object is the task assigner's copy of the Task object.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>The Task object is the task assignee's copy of the Task object.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.29 PidLidTaskOwnership Property
        ///     </para>
        /// </remarks>
        public int? TaskOwnership
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskOwnership);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskOwnership, value);
            }
        }

        /// <summary>
        ///     Gets or sets a value that indicates the acceptance state of the task.
        /// </summary>
        /// <remarks>
        ///     <list type="table">
        ///         <listheader>
        ///             <term>Value</term>
        ///             <description>Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term>0x00000000</term>
        ///             <description>The Task object is not assigned.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000001</term>
        ///             <description>The Task object's acceptance status is unknown.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000002</term>
        ///             <description>The task assignee has accepted the Task object. This value is set when the client processes a task acceptance.</description>
        ///         </item>
        ///         <item>
        ///             <term>0x00000003</term>
        ///             <description>The task assignee has rejected the Task object. This value is set when the client processes a task rejection.</description>
        ///         </item>
        ///     </list>
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.30 PidLidTaskAcceptanceState Property
        ///     </para>
        /// </remarks>
        public int? TaskAcceptanceState
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskAcceptanceState);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskAcceptanceState,value);
            }
        }

        /// <summary>
        ///     Gets a value that indicates whether the value of the TaskOwner property is correct.
        /// </summary>
        /// <remarks>
        ///     Reference: MS-OXOTASK 2.2.2.2.30 PidLidTaskAcceptanceState Property
        /// </remarks>
        /// <returns>
        ///     The value false indicates that the value of the TaskOwner property is correct.
        ///     A true indicates that the client cannot determine an accurate value for the TaskOwner property.
        /// </returns>
        public bool? TaskFFixOffline
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskFFixOffline);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskFFixOffline, value);
            }
        }

        /// <summary>
        ///     Gets or sets a unique GUID for this task, used to locate an existing task upon receipt of a task response or task update.     
        /// </summary>
        /// <remarks>
        ///     This property must be set for assigned tasks, but it can be left unset for unassigned tasks.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.32 PidLidTaskGlobalId Property
        ///     </para>
        /// </remarks>
        public byte[] TaskGlobalId
        {
            get
            {
                return this.GetBinary(PropertySetIdentifier.Task, Constants.PidLidTaskGlobalId);
            }

            set
            {
                this.SetBinary(PropertySetIdentifier.Task, Constants.PidLidTaskGlobalId, value);
            }
        }

        /// <summary>
        ///     Not used.
        /// </summary>
        /// <remarks>
        ///     The client can set this property, but it has no impact on the Task-Related Objects Protocol and is ignored by the
        ///     server.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.33 PidLidTaskCustomFlags Property
        ///     </para>
        /// </remarks>
        public int? TaskCustomFlags
        {
            get
            {
                return this.GetNullableInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskCustomFlags);
            }

            set
            {
                this.SetInteger32(PropertySetIdentifier.Task, Constants.PidLidTaskCustomFlags, value);
            }
        }

        /// <summary>
        ///     Not used.
        /// </summary>
        /// <remarks>
        ///     The client can set this property, but it has no impact on the Task-Related Objects Protocol and is ignored by the
        ///     server.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.34 PidLidTaskRole Property
        ///     </para>
        /// </remarks>
        public string TaskRole
        {
            get
            {
                return this.GetString(PropertySetIdentifier.Task, Constants.PidLidTaskRole);
            }

            set
            {
                this.SetString(PropertySetIdentifier.Task, Constants.PidLidTaskRole, value);
            }
        }

        /// <summary>
        ///     Not used.
        /// </summary>
        /// <remarks>
        ///     The client can set this property, but it has no impact on the Task-Related Objects Protocol and is ignored by the
        ///     server.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.35 PidLidTaskNoCompute Property
        ///     </para>
        /// </remarks>
        public bool? TaskNoCompute
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskNoCompute);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTaskNoCompute, value);
            }
        }

        /// <summary>
        ///     Not used.
        /// </summary>
        /// <remarks>
        ///     The client can set this property, but it has no impact on the Task-Related Objects Protocol and is ignored by the
        ///     server.
        ///     <para>
        ///         Reference: MS-OXOTASK 2.2.2.2.36 PidLidTeamTask Property
        ///     </para>
        /// </remarks>
        public bool? TeamTask
        {
            get
            {
                return this.GetNullableBoolean(PropertySetIdentifier.Task, Constants.PidLidTeamTask);
            }

            set
            {
                this.SetBoolean(PropertySetIdentifier.Task, Constants.PidLidTeamTask, value);
            }
        }

        #endregion

    }
}
