namespace DRIT.Mail.Rfc.Smtp
{
    using System;

    /// <summary>
    ///     Thrown when SMTP authentication fails (e.g. a 535 reply), when no
    ///     common mechanism can be negotiated, or when authentication is
    ///     refused over an unencrypted connection.
    /// </summary>
    public sealed class SmtpAuthenticationException : SmtpException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpAuthenticationException"/> class.
        /// </summary>
        public SmtpAuthenticationException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpAuthenticationException"/> class.
        /// </summary>
        public SmtpAuthenticationException(string message, SmtpResponse? response)
            : base(message, response)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpAuthenticationException"/> class.
        /// </summary>
        public SmtpAuthenticationException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpAuthenticationException"/> class.
        /// </summary>
        public SmtpAuthenticationException(string message, SmtpResponse? response, Exception inner)
            : base(message, response, inner)
        {
        }
    }
}