namespace DRIT.Mail.Mapi.API.Tasks
{
    /// <summary>
    /// Defines the available task state values.
    /// </summary>
    public enum TaskState
    {
        /// <summary>
        ///     The Task object is not assigned.
        /// </summary>
        NotAssigned = 0x00000001,

        /// <summary>
        ///     The Task object is the task assignee's copy of an assigned Task object.
        /// </summary>
        AssigneesCopyAssigned = 0x00000002,

        /// <summary>
        ///     The Task object is the task assigner's copy of an assigned Task object.
        /// </summary>
        AssignersCopyAssigned = 0x00000003,

        /// <summary>
        ///     The Task object is the task assigner's copy of a rejected Task object.
        /// </summary>
        AssignersCopyRejected = 0x00000004,

        /// <summary>
        ///     This Task object was created to correspond to a Task object that was embedded in a task rejection but could not be found locally.
        /// </summary>
        EmbeddedRejectedCopy = 0x00000000
    }
}
