namespace DRIT.Mail.Rfc.Net.Transport
{
    using System;

    /// <summary>
    ///     Thrown by <see cref="TextProtocolTransport"/> when a read or write
    ///     operation times out before the server responds. Protocol clients
    ///     catch this and re-throw as their own timeout exception type.
    /// </summary>
    public sealed class TextProtocolTimeoutException : TextProtocolException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="TextProtocolTimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public TextProtocolTimeoutException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="TextProtocolTimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public TextProtocolTimeoutException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
