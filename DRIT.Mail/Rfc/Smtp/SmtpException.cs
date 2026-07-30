namespace DRIT.Mail.Rfc.Smtp
{
    using System;

    /// <summary>
    ///     The base exception type for all SMTP errors. Carries the server
    ///     reply (if any) that triggered the error.
    /// </summary>
    public class SmtpException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpException"/> class.
        /// </summary>
        public SmtpException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpException"/> class.
        /// </summary>
        public SmtpException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpException"/> class
        ///     with the server reply that triggered the error.
        /// </summary>
        public SmtpException(string message, SmtpResponse? response)
            : base(message)
        {
            this.Response = response;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpException"/> class
        ///     with the server reply that triggered the error and an inner exception.
        /// </summary>
        public SmtpException(string message, SmtpResponse? response, Exception inner)
            : base(message, inner)
        {
            this.Response = response;
        }

        /// <summary>
        ///     Gets the server reply that triggered the error, or null if the
        ///     error was not caused by a server reply (e.g. a network failure).
        /// </summary>
        public SmtpResponse? Response { get; }
    }
}