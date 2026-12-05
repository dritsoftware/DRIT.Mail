namespace DRIT.Mail.Rfc.Crypto.Asn1
{
    using System;

    /// <summary>
    ///     Thrown when DER-encoded data is malformed or cannot be parsed.
    /// </summary>
    public sealed class AsnException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="AsnException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public AsnException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="AsnException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="inner">Specifies the inner value.</param>
        public AsnException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
