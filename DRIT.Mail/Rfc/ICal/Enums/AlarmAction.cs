namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     Specifies the action of an alarm (RFC 5545 §3.8.6.1).
    /// </summary>
    public enum AlarmAction
    {
        /// <summary>
        ///     Audio — play an audio alert.
        /// </summary>
        Audio,

        /// <summary>
        ///     Display — display a visual alert.
        /// </summary>
        Display,

        /// <summary>
        ///     Email — send an email alert.
        /// </summary>
        Email,

        /// <summary>
        ///     Procedure — execute a procedure.
        /// </summary>
        Procedure,
    }
}