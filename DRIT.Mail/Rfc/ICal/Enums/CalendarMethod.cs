namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the calendar method (RFC 5545 §3.7.2), the iTIP method that defines the
    ///     semantics of the calendar object.
    /// </summary>
    public enum CalendarMethod
    {
        /// <summary>
        ///     No method specified.
        /// </summary>
        None,

        /// <summary>
        ///     Publish — publish an object.
        /// </summary>
        Publish,

        /// <summary>
        ///     Request — request an action.
        /// </summary>
        Request,

        /// <summary>
        ///     Reply — reply to a request.
        /// </summary>
        Reply,

        /// <summary>
        ///     Cancel — cancel an object.
        /// </summary>
        Cancel,

        /// <summary>
        ///     Add — add one or more instances.
        /// </summary>
        Add,

        /// <summary>
        ///     Refresh — request a refresh.
        /// </summary>
        Refresh,

        /// <summary>
        ///     Counter — counter a proposal.
        /// </summary>
        Counter,

        /// <summary>
        ///     DeclineCounter — decline a counter.
        /// </summary>
        DeclineCounter,
    }
}