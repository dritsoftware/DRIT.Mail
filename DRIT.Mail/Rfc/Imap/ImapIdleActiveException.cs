namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Thrown when a command is issued on an <see cref="ImapClient"/> while
    ///     an <c>IDLE</c> session is active. The caller must <c>Stop</c> the
    ///     IDLE session before issuing other commands.
    /// </summary>
    public sealed class ImapIdleActiveException : ImapException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapIdleActiveException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public ImapIdleActiveException(string message)
            : base(message)
        {
        }
    }
}
