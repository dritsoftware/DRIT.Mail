namespace DRIT.Mail.Rfc.Crypto.Cms
{
    using System;

    /// <summary>
    ///     A CMS EncapsulatedContentInfo (RFC 5652 §5.2). For detached signatures, the
    /// <see cref="Content"/> is null.
    /// </summary>
    public sealed class EncapsulatedContentInfo
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="EncapsulatedContentInfo"/> class.
        /// </summary>
        /// <param name="contentType">The content type used by the operation.</param>
        /// <param name="content">Specifies the content value.</param>
        public EncapsulatedContentInfo(string contentType, byte[]? content)
        {
            this.ContentType = contentType ?? throw new ArgumentNullException(nameof(contentType));
            this.Content = content != null ? (byte[])content.Clone() : null;
        }

        /// <summary>
        ///     Gets the content type OID (typically <c>id-data</c>).
        /// </summary>
        public string ContentType { get; }

        /// <summary>
        ///     Gets the encapsulated content bytes, or null for a detached signature.
        /// </summary>
        public byte[]? Content { get; }

        /// <summary>
        ///     Gets a value indicating whether the content is present (not detached).
        /// </summary>
        public bool HasContent => this.Content != null;
    }
}
