namespace DRIT.Mail.Rfc.Imap
{
    using System;

    /// <summary>
    ///     The base exception type for all IMAP errors.
    /// </summary>
    public class ImapException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapException"/> class.
        /// </summary>
        public ImapException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ImapException"/> class.
        /// </summary>
        public ImapException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}