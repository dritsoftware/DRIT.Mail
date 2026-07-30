namespace DRIT.Mail.Rfc.Pop3
{
    /// <summary>
    ///     The result of a POP3 STAT command (RFC 1939 §5). Immutable.
    /// </summary>
    public sealed class Pop3MailboxStatus
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3MailboxStatus"/> class.
        /// </summary>
        /// <param name="messageCount">The number of messages in the mailbox.</param>
        /// <param name="totalSizeBytes">The total size of all messages in bytes.</param>
        public Pop3MailboxStatus(int messageCount, long totalSizeBytes)
        {
            this.MessageCount = messageCount;
            this.TotalSizeBytes = totalSizeBytes;
        }

        /// <summary>
        ///     Gets the number of messages in the mailbox.
        /// </summary>
        public int MessageCount { get; }

        /// <summary>
        ///     Gets the total size of all messages in bytes.
        /// </summary>
        public long TotalSizeBytes { get; }
    }
}