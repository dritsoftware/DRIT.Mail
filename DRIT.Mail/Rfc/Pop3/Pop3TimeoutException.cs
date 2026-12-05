namespace DRIT.Mail.Rfc.Pop3
{
    using System;

    /// <summary>
    ///     Thrown when a read or write operation times out before the POP3
    ///     server responds.
    /// </summary>
    public sealed class Pop3TimeoutException : Pop3Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3TimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public Pop3TimeoutException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3TimeoutException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public Pop3TimeoutException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
