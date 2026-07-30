namespace DRIT.Mail.Rfc.Smtp
{
    using System;

    /// <summary>
    ///     Thrown when the SMTP server returns an unexpected or non-compliant
    ///     reply, or when a required extension is not advertised.
    /// </summary>
    public sealed class SmtpProtocolException : SmtpException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpProtocolException"/> class.
        /// </summary>
        public SmtpProtocolException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpProtocolException"/> class.
        /// </summary>
        public SmtpProtocolException(string message, SmtpResponse? response)
            : base(message, response)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmtpProtocolException"/> class.
        /// </summary>
        public SmtpProtocolException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}