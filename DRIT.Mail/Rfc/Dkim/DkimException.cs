namespace DRIT.Mail.Rfc.Dkim
{
    using System;

    /// <summary>
    ///     Thrown when a DKIM structure cannot be parsed, signed, or verified.
    /// </summary>
    public sealed class DkimException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimException"/> class.
        /// </summary>
        public DkimException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="DkimException"/> class.
        /// </summary>
        public DkimException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}