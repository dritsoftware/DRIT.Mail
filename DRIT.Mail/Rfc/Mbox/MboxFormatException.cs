namespace DRIT.Mail.Rfc.Mbox
{
    using System;

    /// <summary>
    ///     Thrown when an MBOX stream is malformed and cannot be recovered by
    ///     the tolerant reader.
    /// </summary>
    public sealed class MboxFormatException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxFormatException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        public MboxFormatException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MboxFormatException"/> class.
        /// </summary>
        /// <param name="message">The message to process.</param>
        /// <param name="innerException">The inner exception used by the operation.</param>
        public MboxFormatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
