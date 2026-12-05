namespace DRIT.Mail.Rfc.Pop3
{
    using System;

    /// <summary>
    ///     Thrown when POP3 authentication fails (e.g. a -ERR response to
    ///     USER/PASS or APOP), when no authentication mechanism can be
    ///     negotiated, or when authentication is refused over an unencrypted
    ///     connection.
    /// </summary>
    public sealed class Pop3AuthenticationException : Pop3Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3AuthenticationException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public Pop3AuthenticationException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3AuthenticationException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public Pop3AuthenticationException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
