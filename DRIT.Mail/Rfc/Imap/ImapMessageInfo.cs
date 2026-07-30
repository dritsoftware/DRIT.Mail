namespace DRIT.Mail.Rfc.Imap
{
    using System;
    using System.Collections.Generic;

    using DRIT.Mail.Rfc.Mime;

    /// <summary>
    ///     Information about a single message in an IMAP mailbox, as returned
    ///     by FETCH (RFC 9051 §6.4.5). Immutable. Only the fields requested in
    ///     <see cref="ImapFetchOptions"/> are populated; others are null/zero.
    /// </summary>
    public sealed class ImapMessageInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapMessageInfo"/> class.
        /// </summary>
        /// <param name="sequenceNumber">The 1-based sequence number.</param>
        /// <param name="uid">The unique identifier, or 0 if not fetched.</param>
        /// <param name="flags">The message flags.</param>
        /// <param name="internalDate">The internal date, or null if not fetched.</param>
        /// <param name="size">The message size in bytes, or 0 if not fetched.</param>
        /// <param name="envelope">The parsed envelope, or null if not fetched.</param>
        /// <param name="headers">The parsed headers, or null if not fetched.</param>
        public ImapMessageInfo(
            long sequenceNumber,
            long uid,
            ImapMessageFlags flags,
            DateTimeOffset? internalDate,
            long size,
            MimeMessage? envelope,
            IReadOnlyList<MimeHeader>? headers)
        {
            this.SequenceNumber = sequenceNumber;
            this.Uid = uid;
            this.Flags = flags;
            this.InternalDate = internalDate;
            this.Size = size;
            this.Envelope = envelope;
            this.Headers = headers;
        }

        /// <summary>
        ///     Gets the 1-based sequence number. Valid only while the mailbox
        ///     is selected and no EXPUNGE has renumbered messages.
        /// </summary>
        public long SequenceNumber { get; }

        /// <summary>
        ///     Gets the unique identifier, or 0 if not fetched. Stable across
        ///     sessions if <c>UIDVALIDITY</c> is unchanged.
        /// </summary>
        public long Uid { get; }

        /// <summary>
        ///     Gets the message flags.
        /// </summary>
        public ImapMessageFlags Flags { get; }

        /// <summary>
        ///     Gets the internal date (when the message was received by the
        ///     server), or null if not fetched.
        /// </summary>
        public DateTimeOffset? InternalDate { get; }

        /// <summary>
        ///     Gets the message size in bytes, or 0 if not fetched.
        /// </summary>
        public long Size { get; }

        /// <summary>
        ///     Gets the parsed envelope (headers only), or null if not fetched.
        /// </summary>
        public MimeMessage? Envelope { get; }

        /// <summary>
        ///     Gets the parsed headers from <c>BODY.PEEK[HEADER]</c>, or null
        ///     if not fetched.
        /// </summary>
        public IReadOnlyList<MimeHeader>? Headers { get; }
    }
}