namespace DRIT.Mail.Rfc.Mime
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A multipart MIME entity (RFC 2046 §5.1). Contains a list of child entities
    ///     separated by a boundary delimiter.
    /// </summary>
    public sealed class Multipart : MimeEntity
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="Multipart"/> class.
        /// </summary>
        public Multipart(
            MimeHeaderCollection headers,
            ContentType contentType,
            ContentDisposition? contentDisposition,
            string? contentId,
            ContentTransferEncoding transferEncoding,
            string boundary,
            IReadOnlyList<MimeEntity> parts)
            : base(headers, contentType, contentDisposition, contentId, transferEncoding)
        {
            this.Boundary = boundary;
            this.Parts = parts;
            this.Subtype = ParseSubtype(contentType.MediaSubtype);
        }

        /// <summary>
        ///     Gets the boundary delimiter string.
        /// </summary>
        public string Boundary { get; }

        /// <summary>
        ///     Gets the child entities of this multipart.
        /// </summary>
        public IReadOnlyList<MimeEntity> Parts { get; }

        /// <summary>
        ///     Gets the multipart subtype.
        /// </summary>
        public MultipartSubtype Subtype { get; }

        private static MultipartSubtype ParseSubtype(string subtype)
        {
            if (string.Equals(subtype, "mixed", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Mixed;
            }

            if (string.Equals(subtype, "alternative", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Alternative;
            }

            if (string.Equals(subtype, "related", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Related;
            }

            if (string.Equals(subtype, "digest", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Digest;
            }

            if (string.Equals(subtype, "parallel", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Parallel;
            }

            if (string.Equals(subtype, "report", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Report;
            }

            if (string.Equals(subtype, "signed", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Signed;
            }

            if (string.Equals(subtype, "encrypted", StringComparison.OrdinalIgnoreCase))
            {
                return MultipartSubtype.Encrypted;
            }

            return MultipartSubtype.Other;
        }
    }
}
