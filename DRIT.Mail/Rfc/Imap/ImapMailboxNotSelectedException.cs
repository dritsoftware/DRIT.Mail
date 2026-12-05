namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Thrown when a command that requires a selected mailbox (FETCH,
    ///     STORE, SEARCH, COPY, EXPUNGE) is issued while no mailbox is
    ///     selected.
    /// </summary>
    public sealed class ImapMailboxNotSelectedException : ImapException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapMailboxNotSelectedException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public ImapMailboxNotSelectedException(string message)
            : base(message)
        {
        }
    }
}
