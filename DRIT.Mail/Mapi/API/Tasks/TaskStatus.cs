namespace DRIT.Mail.Mapi.API.Tasks
{
    /// <summary>
    ///     Specifies the completion state of a task.
    /// </summary>
    /// <remarks>
    ///     Maps to <c>PidLidTaskStatus</c> as specified in MS-OXOTASK.
    /// </remarks>
    public enum TaskStatus
    {
        /// <summary>
        ///     The user has not started work on the Task object.
        /// </summary>
        NotStarted = 0x00000000,

        /// <summary>
        ///     The user's work on this Task object is in progress.
        /// </summary>
        InProgress = 0x00000001,

        /// <summary>
        ///    The user's work on this Task object is complete. 
        /// </summary>
        Completed = 0x00000002,
        
        /// <summary>
        ///  The user is waiting on somebody else.
        /// </summary>
        WaitingOnSomeoneElse = 0x00000003,

        /// <summary>
        ///     The user has deferred work on the Task object.
        /// </summary>
        Deferred = 0x00000004
    }
}
