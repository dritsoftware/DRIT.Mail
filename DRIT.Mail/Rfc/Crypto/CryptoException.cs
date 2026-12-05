namespace DRIT.Mail.Rfc.Crypto
{
    using System;

    /// <summary>
    ///     Thrown when a cryptographic structure cannot be parsed or created.
    /// </summary>
    public sealed class CryptoException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CryptoException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public CryptoException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CryptoException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public CryptoException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
