namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     IMAP system message flags (RFC 9051 §2.3.2). These are the
    ///     standard flags that servers persist across sessions. User-defined
    ///     keywords are passed as strings, not via this enum.
    /// </summary>
    [Flags]
    public enum ImapMessageFlags
    {
        /// <summary>
        ///     No flags.
        /// </summary>
        None = 0,

        /// <summary>
        ///     The message has been read (<c>\Seen</c>).
        /// </summary>
        Seen = 0x01,

        /// <summary>
        ///     The message has been answered (<c>\Answered</c>).
        /// </summary>
        Answered = 0x02,

        /// <summary>
        ///     The message is flagged for urgent/special attention (<c>\Flagged</c>).
        /// </summary>
        Flagged = 0x04,

        /// <summary>
        ///     The message is marked for deletion (<c>\Deleted</c>).
        /// </summary>
        Deleted = 0x08,

        /// <summary>
        ///     The message is a draft (<c>\Draft</c>).
        /// </summary>
        Draft = 0x10,

        /// <summary>
        ///     The message is recent — arrived in this mailbox since the last
        ///     access (<c>\Recent</c>). Set by the server; cannot be stored.
        /// </summary>
        Recent = 0x20,
    }
}