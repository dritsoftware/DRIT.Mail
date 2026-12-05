namespace DRIT.Mail.Rfc.Mime
{
    /// <summary>
    ///     A MIME header (RFC 5322 §3.2). Consists of a name, a primary value, and optional
    ///     semicolon-separated parameters (e.g. <c>Content-Type: text/plain; charset=utf-8</c>).
    /// </summary>
    public sealed class MimeHeader
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeHeader"/> class with no parameters.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public MimeHeader(string name, string value)
            : this(name, value, new MimeHeaderParameterCollection())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeHeader"/> class.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="parameters">Specifies the parameters value.</param>
        public MimeHeader(string name, string value, MimeHeaderParameterCollection parameters)
        {
            this.Name = name;
            this.Value = value;
            this.Parameters = parameters;
        }

        /// <summary>
        ///     Gets the header field name (e.g. <c>Content-Type</c>, <c>Subject</c>).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the primary header value (the part before any semicolon-separated parameters).
        ///     For unstructured headers, this is the entire value.
        /// </summary>
        public string Value { get; }

        /// <summary>
        ///     Gets the parameters associated with this header (e.g. <c>charset</c>,
        ///     <c>boundary</c>). May be empty for headers without parameters.
        /// </summary>
        public MimeHeaderParameterCollection Parameters { get; }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Name + ": " + this.Value;
        }
    }
}
