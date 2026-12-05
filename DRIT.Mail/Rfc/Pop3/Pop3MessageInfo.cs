namespace DRIT.Mail.Rfc.Pop3
{
    /// <summary>
    ///     Information about a single message in a POP3 mailbox (from LIST or
    ///     UIDL). Immutable. The message number is 1-based and valid only for
    ///     the current session.
    /// </summary>
    public sealed class Pop3MessageInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3MessageInfo"/> class.
        /// </summary>
        /// <param name="messageNumber">The 1-based message number.</param>
        /// <param name="sizeBytes">The message size in bytes (from LIST).</param>
        /// <param name="uid">
        ///     The unique identifier (from UIDL), or null if not requested.
        /// </param>
        public Pop3MessageInfo(int messageNumber, long sizeBytes, string? uid)
        {
            this.MessageNumber = messageNumber;
            this.SizeBytes = sizeBytes;
            this.Uid = uid;
        }

        /// <summary>
        ///     Gets the 1-based message number, valid only for this session.
        /// </summary>
        public int MessageNumber { get; }

        /// <summary>
        ///     Gets the message size in bytes.
        /// </summary>
        public long SizeBytes { get; }

        /// <summary>
        ///     Gets the unique identifier (from UIDL), or null if not requested.
        /// </summary>
        public string? Uid { get; }
    }
}
