namespace DRIT.Mail.Rfc.Crypto.X509
{
    using System;

    /// <summary>
    ///     Thrown when an X.509 certificate cannot be parsed.
    /// </summary>
    public sealed class X509Exception : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="X509Exception"/> class.
        /// </summary>
        public X509Exception(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="X509Exception"/> class.
        /// </summary>
        public X509Exception(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}