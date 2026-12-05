namespace DRIT.Mail.Rfc.Pop3
{
    using System;

    /// <summary>
    ///     Thrown when the POP3 server returns an error response (-ERR) or a
    ///     malformed reply, or when a required extension is not advertised.
    /// </summary>
    public sealed class Pop3ProtocolException : Pop3Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3ProtocolException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public Pop3ProtocolException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3ProtocolException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public Pop3ProtocolException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
