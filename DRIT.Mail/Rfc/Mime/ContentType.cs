namespace DRIT.Mail.Rfc.Mime
{
    using System;

    /// <summary>
    ///     Represents the value of a Content-Type header field (RFC 2045 §5).
    /// </summary>
    public sealed class ContentType
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ContentType"/> class.
        /// </summary>
        /// <param name="mediaType">The media type used by the operation.</param>
        /// <param name="mediaSubtype">The media subtype used by the operation.</param>
        /// <param name="parameters">Specifies the parameters value.</param>
        public ContentType(string mediaType, string mediaSubtype, MimeHeaderParameterCollection parameters)
        {
            this.MediaType = mediaType;
            this.MediaSubtype = mediaSubtype;
            this.Parameters = parameters;
            this.MimeType = mediaType + "/" + mediaSubtype;

            this.Charset = parameters["charset"];
            this.Boundary = parameters["boundary"];
            this.Name = parameters["name"];
        }

        /// <summary>
        ///     Gets the top-level media type (e.g. <c>text</c>, <c>multipart</c>, <c>application</c>).
        /// </summary>
        public string MediaType { get; }

        /// <summary>
        ///     Gets the media subtype (e.g. <c>plain</c>, <c>html</c>, <c>mixed</c>).
        /// </summary>
        public string MediaSubtype { get; }

        /// <summary>
        ///     Gets the full MIME type string (e.g. <c>text/plain</c>).
        /// </summary>
        public string MimeType { get; }

        /// <summary>
        ///     Gets the charset parameter value, or null if not specified.
        /// </summary>
        public string? Charset { get; }

        /// <summary>
        ///     Gets the boundary parameter value (for multipart entities), or null if not specified.
        /// </summary>
        public string? Boundary { get; }

        /// <summary>
        ///     Gets the name parameter value (typically a filename), or null if not specified.
        /// </summary>
        public string? Name { get; }

        /// <summary>
        ///     Gets the parameters associated with this Content-Type.
        /// </summary>
        public MimeHeaderParameterCollection Parameters { get; }

        /// <summary>
        ///     Gets a value indicating whether this is a multipart content type.
        /// </summary>
        public bool IsMultipart => string.Equals(this.MediaType, "multipart", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Gets a value indicating whether this is a text content type.
        /// </summary>
        public bool IsText => string.Equals(this.MediaType, "text", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        ///     Gets a value indicating whether this content type has a name parameter
        ///     (suggesting an attachment).
        /// </summary>
        public bool IsAttachment => !string.IsNullOrEmpty(this.Name);

        /// <summary>
        ///     Parses a Content-Type header value (e.g. <c>text/plain; charset=utf-8</c>).
        /// </summary>
        /// <param name="value">The value to process.</param>
        public static ContentType Parse(string value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var parameters = new MimeHeaderParameterCollection();
            string mainValue = ParseParameters(value, parameters);

            int slash = mainValue.IndexOf('/');
            string mediaType;
            string mediaSubtype;
            if (slash >= 0)
            {
                mediaType = mainValue.Substring(0, slash).Trim();
                mediaSubtype = mainValue.Substring(slash + 1).Trim();
            }
            else
            {
                mediaType = mainValue.Trim();
                mediaSubtype = string.Empty;
            }

            return new ContentType(mediaType, mediaSubtype, parameters);
        }

        internal static string ParseParameters(string value, MimeHeaderParameterCollection parameters)
        {
            int semi = IndexOfFirstSemicolon(value);
            string mainValue = semi >= 0 ? value.Substring(0, semi) : value;
            string paramSection = semi >= 0 ? value.Substring(semi + 1) : string.Empty;

            ParseParameterSection(paramSection, parameters);

            return mainValue;
        }

        internal static void ParseParameterSection(string paramSection, MimeHeaderParameterCollection parameters)
        {
            int i = 0;
            while (i < paramSection.Length)
            {
                while (i < paramSection.Length && (paramSection[i] == ';' || char.IsWhiteSpace(paramSection[i])))
                {
                    i++;
                }

                if (i >= paramSection.Length)
                {
                    break;
                }

                int nameStart = i;
                while (i < paramSection.Length && paramSection[i] != '=' && paramSection[i] != ';')
                {
                    i++;
                }

                string name = paramSection.Substring(nameStart, i - nameStart).Trim();

                string val = string.Empty;
                if (i < paramSection.Length && paramSection[i] == '=')
                {
                    i++;
                    if (i < paramSection.Length && paramSection[i] == '"')
                    {
                        i++;
                        // quoted-string: \" and \\ stand for the character after the backslash (RFC 2045 §5.1)
                        var quoted = new System.Text.StringBuilder();
                        while (i < paramSection.Length && paramSection[i] != '"')
                        {
                            if (paramSection[i] == '\\' && i + 1 < paramSection.Length &&
                                (paramSection[i + 1] == '"' || paramSection[i + 1] == '\\'))
                            {
                                i++;
                            }

                            quoted.Append(paramSection[i]);
                            i++;
                        }

                        val = quoted.ToString();
                        if (i < paramSection.Length && paramSection[i] == '"')
                        {
                            i++;
                        }
                    }
                    else
                    {
                        int valStart = i;
                        while (i < paramSection.Length && paramSection[i] != ';')
                        {
                            i++;
                        }

                        val = paramSection.Substring(valStart, i - valStart).Trim();
                    }
                }

                if (!string.IsNullOrEmpty(name))
                {
                    parameters.Add(name, val);
                }
            }
        }

        private static int IndexOfFirstSemicolon(string value)
        {
            bool inQuotes = false;
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (value[i] == ';' && !inQuotes)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.MimeType;
        }
    }
}
