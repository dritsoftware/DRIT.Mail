namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Specifies which data items to fetch in an IMAP FETCH command
    ///     (RFC 9051 §6.4.5). Multiple values can be combined with bitwise OR.
    /// </summary>
    [Flags]
    public enum ImapFetchOptions
    {
        /// <summary>
        ///     No fetch items.
        /// </summary>
        None = 0,

        /// <summary>
        ///     Fetch the message envelope (date, subject, from, to, cc, bcc,
        ///     reply-to, in-reply-to, message-id) — <c>ENVELOPE</c>.
        /// </summary>
        Envelope = 0x01,

        /// <summary>
        ///     Fetch the message flags — <c>FLAGS</c>.
        /// </summary>
        Flags = 0x02,

        /// <summary>
        ///     Fetch the internal date — <c>INTERNALDATE</c>.
        /// </summary>
        InternalDate = 0x04,

        /// <summary>
        ///     Fetch the unique identifier — <c>UID</c>.
        /// </summary>
        Uid = 0x08,

        /// <summary>
        ///     Fetch the message size — <c>RFC822.SIZE</c>.
        /// </summary>
        Size = 0x10,

        /// <summary>
        ///     Fetch the message headers — <c>BODY.PEEK[HEADER]</c>.
        ///     <c>PEEK</c> avoids implicitly setting <c>\Seen</c>.
        /// </summary>
        Headers = 0x20,

        /// <summary>
        ///     Fetch the full message body — <c>BODY.PEEK[]</c>.
        ///     <c>PEEK</c> avoids implicitly setting <c>\Seen</c>.
        /// </summary>
        Body = 0x40,

        /// <summary>
        ///     Fetch the MIME body structure — <c>BODYSTRUCTURE</c>.
        /// </summary>
        Structure = 0x80,

        /// <summary>
        ///     Common metadata: <see cref="Envelope"/>, <see cref="Flags"/>,
        ///     <see cref="InternalDate"/>, <see cref="Uid"/>,
        ///     <see cref="Size"/>.
        /// </summary>
        All = Envelope | Flags | InternalDate | Uid | Size,
    }
}
