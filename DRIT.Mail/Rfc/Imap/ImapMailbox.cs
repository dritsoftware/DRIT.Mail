namespace DRIT.Mail.Rfc.Imap
{
    /// <summary>
    ///     The result of a SELECT or EXAMINE command (RFC 9051 §6.3.1).
    ///     Immutable. Contains the mailbox metadata from untagged responses.
    /// </summary>
    public sealed class ImapMailbox
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapMailbox"/> class.
        /// </summary>
        /// <param name="name">The mailbox name.</param>
        /// <param name="isReadOnly">Whether the mailbox was opened read-only.</param>
        /// <param name="exists">The number of messages in the mailbox.</param>
        /// <param name="recent">The number of recent messages.</param>
        /// <param name="uidValidity">The UIDVALIDITY value.</param>
        /// <param name="uidNext">The UIDNEXT value.</param>
        /// <param name="permanentFlags">The permanent flags the server will persist.</param>
        /// <param name="firstUnseen">The sequence number of the first unseen message.</param>
        public ImapMailbox(
            string name,
            bool isReadOnly,
            int exists,
            int recent,
            long uidValidity,
            long uidNext,
            ImapMessageFlags permanentFlags,
            int firstUnseen)
        {
            this.Name = name ?? string.Empty;
            this.IsReadOnly = isReadOnly;
            this.Exists = exists;
            this.Recent = recent;
            this.UidValidity = uidValidity;
            this.UidNext = uidNext;
            this.PermanentFlags = permanentFlags;
            this.FirstUnseen = firstUnseen;
        }

        /// <summary>
        ///     Gets the mailbox name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets a value indicating whether the mailbox was opened in
        ///     read-only mode (EXAMINE or <c>[READ-ONLY]</c> response code).
        /// </summary>
        public bool IsReadOnly { get; }

        /// <summary>
        ///     Gets the number of messages in the mailbox (<c>EXISTS</c>).
        /// </summary>
        public int Exists { get; }

        /// <summary>
        ///     Gets the number of recent messages (<c>RECENT</c>).
        /// </summary>
        public int Recent { get; }

        /// <summary>
        ///     Gets the <c>UIDVALIDITY</c> value. UIDs are valid across sessions
        ///     only if this value does not change.
        /// </summary>
        public long UidValidity { get; }

        /// <summary>
        ///     Gets the <c>UIDNEXT</c> value — the next UID that will be
        ///     assigned to a new message.
        /// </summary>
        public long UidNext { get; }

        /// <summary>
        ///     Gets the permanent flags that the server will persist across
        ///     sessions. If <c>\*</c> is included, user-defined keywords are
        ///     allowed.
        /// </summary>
        public ImapMessageFlags PermanentFlags { get; }

        /// <summary>
        ///     Gets the sequence number of the first message that does not have
        ///     <c>\Seen</c> set (<c>UNSEEN</c>), or 0 if not reported.
        /// </summary>
        public int FirstUnseen { get; }
    }
}