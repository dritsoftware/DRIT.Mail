namespace DRIT.Mail.Mapi.API
{
    /// <summary>
    ///     Identifies the logical type of a MAPI item or folder.
    ///     Used as a strongly-typed alternative to the raw MAPI message-class string.
    /// </summary>
    /// <seealso cref="ClassConverter"/>
    public enum Class
    {
        /// <summary>A calendar appointment (<c>IPM.Appointment</c>).</summary>
        Appointment,

        /// <summary>A meeting request (<c>IPM.Schedule.Meeting.Request</c>).</summary>
        MeetingRequest,

        /// <summary>A meeting cancellation (<c>IPM.Schedule.Meeting.Canceled</c>).</summary>
        MeetingCancellation,

        /// <summary>A negative meeting response (<c>IPM.Schedule.Meeting.Resp.Neg</c>).</summary>
        MeetingResponseNegative,

        /// <summary>A positive meeting response (<c>IPM.Schedule.Meeting.Resp.Pos</c>).</summary>
        MeetingResponsePositive,

        /// <summary>A tentative meeting response (<c>IPM.Schedule.Meeting.Resp.Tent</c>).</summary>
        MeetingResponseTentative,

        /// <summary>A contact (<c>IPM.Contact</c>).</summary>
        Contact,

        /// <summary>A document (<c>IPM.Document</c>).</summary>
        Document,

        /// <summary>A journal entry (<c>IPM.Activity</c>).</summary>
        Journal,

        /// <summary>An email message (<c>IPM.Note</c>).</summary>
        Mail,

        /// <summary>A sticky note (<c>IPM.StickyNote</c>).</summary>
        Note,

        /// <summary>A post (<c>IPM.Post</c>).</summary>
        Post,

        /// <summary>A delivery or read report (<c>REPORT.*</c>).</summary>
        Report,

        /// <summary>A task (<c>IPM.Task</c>).</summary>
        Task,

        /// <summary>A task request (<c>IPM.TaskRequest</c>).</summary>
        TaskRequest,

        /// <summary>A task request update (<c>IPM.TaskRequest.Update</c>).</summary>
        TaskRequestUpdate,

        /// <summary>A task request acceptance (<c>IPM.TaskRequest.Accept</c>).</summary>
        TaskRequestAccept,

        /// <summary>A task request declination (<c>IPM.TaskRequest.Decline</c>).</summary>
        TaskRequestDecline,

        /// <summary>A contact recipient cache entry (<c>IPM.RecipientCache</c>).</summary>
        ContactRecipientCache
    }
}
