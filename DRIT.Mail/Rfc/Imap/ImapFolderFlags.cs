namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Flags for an IMAP mailbox/folder as returned by LIST (RFC 9051
    ///     §7.3.1). Multiple values can be combined with bitwise OR.
    /// </summary>
    [Flags]
    public enum ImapFolderFlags
    {
        /// <summary>
        ///     No flags.
        /// </summary>
        None = 0,

        /// <summary>
        ///     The mailbox has been marked as containing interesting messages.
        /// </summary>
        Marked = 0x01,

        /// <summary>
        ///     The mailbox has no messages that have not been seen.
        /// </summary>
        Unmarked = 0x02,

        /// <summary>
        ///     The mailbox cannot be selected.
        /// </summary>
        Noselect = 0x04,

        /// <summary>
        ///     The mailbox has children.
        /// </summary>
        HasChildren = 0x08,

        /// <summary>
        ///     The mailbox has no children.
        /// </summary>
        HasNoChildren = 0x10,

        /// <summary>
        ///     The mailbox is the special INBOX mailbox.
        /// </summary>
        Inbox = 0x20,
    }
}