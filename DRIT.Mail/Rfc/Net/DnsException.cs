namespace DRIT.Mail.Rfc.Net
{
    using System;

    /// <summary>
    ///     Thrown when a DNS query fails or the response cannot be parsed.
    /// </summary>
    public sealed class DnsException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public DnsException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DnsException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public DnsException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
