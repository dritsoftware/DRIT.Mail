namespace DRIT.Mail.Rfc.Pop3
{
    using System;

    /// <summary>
    ///     The base exception type for all POP3 errors.
    /// </summary>
    public class Pop3Exception : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3Exception"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public Pop3Exception(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="Pop3Exception"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public Pop3Exception(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
