namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Event data for the <see cref="ImapIdleSession.MessageArrived"/> event,
    ///     raised when the server pushes <c>* N EXISTS</c> indicating the
    ///     mailbox message count has increased.
    /// </summary>
    public sealed class ImapExistsEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapExistsEventArgs"/> class.
        /// </summary>
        /// <param name="count">The new total message count (EXISTS value).</param>
        public ImapExistsEventArgs(int count)
        {
            this.Count = count;
        }

        /// <summary>
        ///     Gets the new total message count reported by the server.
        /// </summary>
        public int Count { get; }
    }

    /// <summary>
    ///     Event data for the <see cref="ImapIdleSession.MessageExpunged"/> event,
    ///     raised when the server pushes <c>* N EXPUNGE</c> indicating a message
    ///     was permanently removed.
    /// </summary>
    public sealed class ImapExpungeEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapExpungeEventArgs"/> class.
        /// </summary>
        /// <param name="sequenceNumber">The expunged sequence number.</param>
        public ImapExpungeEventArgs(int sequenceNumber)
        {
            this.SequenceNumber = sequenceNumber;
        }

        /// <summary>
        ///     Gets the expunged sequence number. Sequence numbers greater
        ///     than this value must be decremented by the caller to keep
        ///     local state in sync.
        /// </summary>
        public int SequenceNumber { get; }
    }

    /// <summary>
    ///     Event data for the <see cref="ImapIdleSession.RecentChanged"/> event,
    ///     raised when the server pushes <c>* N RECENT</c>.
    /// </summary>
    public sealed class ImapRecentEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapRecentEventArgs"/> class.
        /// </summary>
        /// <param name="count">The new recent message count.</param>
        public ImapRecentEventArgs(int count)
        {
            this.Count = count;
        }

        /// <summary>
        ///     Gets the new recent message count.
        /// </summary>
        public int Count { get; }
    }

    /// <summary>
    ///     Event data for the <see cref="ImapIdleSession.FlagsChanged"/> event,
    ///     raised when the server pushes <c>* N FETCH (FLAGS (...))</c> during
    ///     IDLE, indicating that a message's flags have changed.
    /// </summary>
    public sealed class ImapFlagsChangedEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapFlagsChangedEventArgs"/> class.
        /// </summary>
        /// <param name="sequenceNumber">The sequence number of the changed message.</param>
        /// <param name="flags">The new flags.</param>
        public ImapFlagsChangedEventArgs(int sequenceNumber, ImapMessageFlags flags)
        {
            this.SequenceNumber = sequenceNumber;
            this.Flags = flags;
        }

        /// <summary>
        ///     Gets the sequence number of the message whose flags changed.
        /// </summary>
        public int SequenceNumber { get; }

        /// <summary>
        ///     Gets the new flags for the message.
        /// </summary>
        public ImapMessageFlags Flags { get; }
    }

    /// <summary>
    ///     Event data for the <see cref="ImapIdleSession.Error"/> event, raised
    ///     when the transport or protocol encounters an error during IDLE.
    /// </summary>
    public sealed class ImapIdleErrorEventArgs : EventArgs
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapIdleErrorEventArgs"/> class.
        /// </summary>
        /// <param name="error">The exception that caused the error.</param>
        public ImapIdleErrorEventArgs(Exception error)
        {
            this.Error = error ?? throw new ArgumentNullException(nameof(error));
        }

        /// <summary>
        ///     Gets the exception that caused the IDLE error.
        /// </summary>
        public Exception Error { get; }
    }
}