namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Rfc.Mime.Encodings;

    /// <summary>
    ///     Represents a single Internet message header (RFC 5322 §3.2) parsed from a
    ///     message's transport headers (<c>PidTagTransportMessageHeaders</c>).
    /// </summary>
    public sealed class MailHeader
    {
        private string _value;
        private Action _changed;

        /// <summary>
        ///     Initializes a new instance of the <see cref="MailHeader"/> class with the
        ///     specified name and value.
        /// </summary>
        /// <param name="name">The header field name (e.g. <c>Subject</c>).</param>
        /// <param name="value">The raw (unfolded) header value.</param>
        public MailHeader(string name, string value)
        {
            this.Name = name ?? throw new ArgumentNullException(nameof(name));
            this._value = value ?? string.Empty;
        }

        internal MailHeader(string name, string value, Action changed)
            : this(name, value)
        {
            this._changed = changed;
        }

        /// <summary>
        ///     Gets the header field name (e.g. <c>Subject</c>, <c>Content-Type</c>).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets or sets the raw (unfolded) header value. RFC 2047 encoded words are
        ///     preserved as-is; use <see cref="DecodedValue"/> for the decoded form.
        /// </summary>
        public string Value
        {
            get
            {
                return this._value;
            }

            set
            {
                this._value = value ?? string.Empty;
                this._changed?.Invoke();
            }
        }

        /// <summary>
        ///     Gets the header value with RFC 2047 encoded words
        ///     (<c>=?charset?encoding?encoded_text?=</c>) decoded into readable text.
        /// </summary>
        public string DecodedValue
        {
            get
            {
                return EncodedWordDecoder.Decode(this._value);
            }
        }

        /// <summary>
        ///     Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Name + ": " + this._value;
        }
    }
}
