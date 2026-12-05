namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Thrown when a read or write operation times out before the IMAP
    ///     server responds.
    /// </summary>
    public sealed class ImapTimeoutException : ImapException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapTimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public ImapTimeoutException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapTimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public ImapTimeoutException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
