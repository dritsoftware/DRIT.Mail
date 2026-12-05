namespace DRIT.Mail.Mapi.API.Tasks
{
    /// <summary>
    /// Defines the available task acceptance state values.
    /// </summary>
    public enum TaskAcceptanceState
    {
        /// <summary>
        ///     The Task object is not assigned.
        /// </summary>
        NotAssigned = 0x00000000,

        /// <summary>
        ///     The Task object's acceptance status is unknown.
        /// </summary>
        Unknown = 0x00000001,

        /// <summary>
        ///     The task assignee has accepted the Task object. This value is set when the client processes a task acceptance.
        /// </summary>
        Accepted = 0x00000002,

        /// <summary>
        ///     The task assignee has rejected the Task object. This value is set when the client processes a task rejection.
        /// </summary>
        Rejected = 0x00000003
    }
}
