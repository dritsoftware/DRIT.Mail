namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Specifies which status items to request in an IMAP STATUS command
    ///     (RFC 9051 §6.3.10). Multiple values can be combined with bitwise OR.
    /// </summary>
    [Flags]
    public enum ImapStatusItems
    {
        /// <summary>
        ///     No status items.
        /// </summary>
        None = 0,

        /// <summary>
        ///     The number of messages in the mailbox — <c>MESSAGES</c>.
        /// </summary>
        Messages = 0x01,

        /// <summary>
        ///     The number of recent messages — <c>RECENT</c>.
        /// </summary>
        Recent = 0x02,

        /// <summary>
        ///     The first unseen message sequence number — <c>UNSEEN</c>.
        /// </summary>
        Unseen = 0x04,

        /// <summary>
        ///     The next UID that will be assigned — <c>UIDNEXT</c>.
        /// </summary>
        UidNext = 0x10,

        /// <summary>
        ///     The mailbox's UID validity value — <c>UIDVALIDITY</c>.
        /// </summary>
        UidValidity = 0x20,
    }
}