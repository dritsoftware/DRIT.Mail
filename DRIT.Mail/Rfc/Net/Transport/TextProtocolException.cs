namespace DRIT.Mail.Rfc.Net.Transport
{
    using System;

    /// <summary>
    ///     The base exception type for transport-level errors in a
    ///     line-oriented text protocol (SMTP, POP3, IMAP). Thrown by
    ///     <see cref="TextProtocolTransport"/> when a socket-level read or
    ///     write fails. Protocol clients catch this and re-throw as their own
    ///     protocol-specific exception types so callers see a consistent
    ///     exception hierarchy.
    /// </summary>
    public class TextProtocolException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="TextProtocolException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public TextProtocolException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="TextProtocolException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public TextProtocolException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
