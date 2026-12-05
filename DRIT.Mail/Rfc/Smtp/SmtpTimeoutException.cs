namespace DRIT.Mail.Rfc.Smtp
{
    using System;

    /// <summary>
    ///     Thrown when a read or write operation times out before the server
    ///     responds.
    /// </summary>
    public sealed class SmtpTimeoutException : SmtpException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpTimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public SmtpTimeoutException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpTimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public SmtpTimeoutException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
