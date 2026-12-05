namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Thrown when the IMAP server returns a <c>NO</c> or <c>BAD</c>
    ///     response, or a malformed reply, or when a required extension is not
    ///     advertised.
    /// </summary>
    public sealed class ImapProtocolException : ImapException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapProtocolException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public ImapProtocolException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapProtocolException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public ImapProtocolException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
