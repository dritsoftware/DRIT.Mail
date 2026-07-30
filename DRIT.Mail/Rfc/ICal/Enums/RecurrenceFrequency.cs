namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the frequency of a recurrence rule (RFC 5545 §3.3.10).
    /// </summary>
    public enum RecurrenceFrequency
    {
        /// <summary>
        ///     Recurs every second.
        /// </summary>
        Secondly,

        /// <summary>
        ///     Recurs every minute.
        /// </summary>
        Minutely,

        /// <summary>
        ///     Recurs every hour.
        /// </summary>
        Hourly,

        /// <summary>
        ///     Recurs every day.
        /// </summary>
        Daily,

        /// <summary>
        ///     Recurs every week.
        /// </summary>
        Weekly,

        /// <summary>
        ///     Recurs every month.
        /// </summary>
        Monthly,

        /// <summary>
        ///     Recurs every year.
        /// </summary>
        Yearly,
    }
}