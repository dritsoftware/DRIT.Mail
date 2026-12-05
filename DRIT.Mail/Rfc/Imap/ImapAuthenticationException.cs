namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     Thrown when IMAP authentication fails (e.g. a <c>NO</c> response to
    ///     <c>LOGIN</c> or <c>AUTHENTICATE</c>), when no authentication mechanism
    ///     can be negotiated, or when authentication is refused over an
    ///     unencrypted connection.
    /// </summary>
    public sealed class ImapAuthenticationException : ImapException
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapAuthenticationException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public ImapAuthenticationException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapAuthenticationException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public ImapAuthenticationException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
