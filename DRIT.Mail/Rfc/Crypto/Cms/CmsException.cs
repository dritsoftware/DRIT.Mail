namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;

    /// <summary>
    ///     Thrown when a CMS structure cannot be parsed or created.
    /// </summary>
    public sealed class CmsException : Exception
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="CmsException"/> class.
        /// </summary>
        public CmsException(string message)
            : base(message)
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="CmsException"/> class.
        /// </summary>
        public CmsException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}