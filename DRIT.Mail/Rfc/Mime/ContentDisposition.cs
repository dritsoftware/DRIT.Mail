namespace DRIT.Mail.Rfc.Mime
{
    using System;

    /// <summary>
    ///     Represents the value of a Content-Disposition header field (RFC 2183).
    /// </summary>
    public sealed class ContentDisposition
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ContentDisposition"/> class.
        /// </summary>
        public ContentDisposition(
            string disposition,
            MimeHeaderParameterCollection parameters)
        {
            this.Disposition = disposition;
            this.Parameters = parameters;
            this.FileName = parameters["filename"];

            this.CreationDate = TryParseDate(parameters["creation-date"]);
            this.ModificationDate = TryParseDate(parameters["modification-date"]);
            this.ReadDate = TryParseDate(parameters["read-date"]);

            if (long.TryParse(parameters["size"], out long size))
            {
                this.Size = size;
            }
        }

        /// <summary>
        ///     Gets the disposition type (<c>inline</c> or <c>attachment</c>).
        /// </summary>
        public string Disposition { get; }

        /// <summary>
        ///     Gets the filename parameter, or null if not specified.
        /// </summary>
        public string? FileName { get; }

        /// <summary>
        ///     Gets the creation date parameter, or null if not specified.
        /// </summary>
        public DateTimeOffset? CreationDate { get; }

        /// <summary>
        ///     Gets the modification date parameter, or null if not specified.
        /// </summary>
        public DateTimeOffset? ModificationDate { get; }

        /// <summary>
        ///     Gets the read date parameter, or null if not specified.
        /// </summary>
        public DateTimeOffset? ReadDate { get; }

        /// <summary>
        ///     Gets the size parameter, or null if not specified.
        /// </summary>
        public long? Size { get; }

        /// <summary>
        ///     Gets the parameters associated with this Content-Disposition.
        /// </summary>
        public MimeHeaderParameterCollection Parameters { get; }

        /// <summary>
        ///     Gets a value indicating whether this is an attachment disposition.
        /// </summary>
        public bool IsAttachment => string.Equals(this.Disposition, "attachment", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Gets a value indicating whether this is an inline disposition.
        /// </summary>
        public bool IsInline => string.Equals(this.Disposition, "inline", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Parses a Content-Disposition header value (e.g.
        ///     <c>attachment; filename="file.ext"</c>).
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static ContentDisposition Parse(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var parameters = new MimeHeaderParameterCollection();
            string mainValue = ContentType.ParseParameters(value, parameters);
            return new ContentDisposition(mainValue.Trim(), parameters);
        }

        private static DateTimeOffset? TryParseDate(string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            if (DateTimeOffset.TryParse(text, out DateTimeOffset result))
            {
                return result;
            }

            return null;
        }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Disposition;
        }
    }
}
