namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;

    /// <summary>
    ///     A CMS ContentInfo envelope (RFC 5652 §3). Wraps a typed content structure.
    /// </summary>
    public sealed class ContentInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ContentInfo"/> class.
        /// </summary>
        /// <param name="contentType">The content type used by the operation.</param>
        /// <param name="content">Specifies the content value.</param>
        public ContentInfo(string contentType, byte[]? content)
        {
            this.ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
            this.Content = content != null ? (byte[])content.Clone() : null;
        }

        /// <summary>
        ///     Gets the content type OID.
        /// </summary>
        public string ContentType { get; }

        /// <summary>
        ///     Gets the DER-encoded inner structure, or null if absent.
        /// </summary>
        public byte[]? Content { get; }
    }
}
