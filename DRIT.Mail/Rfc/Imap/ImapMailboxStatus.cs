namespace DRIT.Mail.Rfc.Imap
{
    /// <summary>
    ///     The result of an IMAP STATUS command (RFC 9051 §6.3.10). Immutable.
    ///     Contains mailbox counts without selecting the mailbox.
    /// </summary>
    public sealed class ImapMailboxStatus
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapMailboxStatus"/> class.
        /// </summary>
        /// <param name="messages">The number of messages, or null if not requested.</param>
        /// <param name="recent">The number of recent messages, or null if not requested.</param>
        /// <param name="unseen">The first unseen sequence number, or null if not requested.</param>
        /// <param name="uidNext">The UIDNEXT value, or null if not requested.</param>
        /// <param name="uidValidity">The UIDVALIDITY value, or null if not requested.</param>
        public ImapMailboxStatus(
            int? messages,
            int? recent,
            int? unseen,
            long? uidNext,
            long? uidValidity)
        {
            this.Messages = messages;
            this.Recent = recent;
            this.Unseen = unseen;
            this.UidNext = uidNext;
            this.UidValidity = uidValidity;
        }

        /// <summary>
        ///     Gets the number of messages in the mailbox, or null if not requested.
        /// </summary>
        public int? Messages { get; }

        /// <summary>
        ///     Gets the number of recent messages, or null if not requested.
        /// </summary>
        public int? Recent { get; }

        /// <summary>
        ///     Gets the first unseen sequence number, or null if not requested.
        /// </summary>
        public int? Unseen { get; }

        /// <summary>
        ///     Gets the UIDNEXT value, or null if not requested.
        /// </summary>
        public long? UidNext { get; }

        /// <summary>
        ///     Gets the UIDVALIDITY value, or null if not requested.
        /// </summary>
        public long? UidValidity { get; }
    }
}