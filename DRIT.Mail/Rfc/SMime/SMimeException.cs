namespace DRIT.Mail.Rfc.SMime
{
    using System;

    /// <summary>
    ///     Thrown when an S/MIME operation cannot be performed or a structure cannot be
    ///     parsed or created.
    /// </summary>
    public sealed class SMimeException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public SMimeException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="SMimeException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public SMimeException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
