namespace DRIT.Mail.Rfc.Mime
{
    using System.Collections.Generic;

    /// <summary>
    ///     A single parameter of a MIME header (e.g. <c>charset=utf-8</c> in a Content-Type header).
    /// </summary>
    public sealed class MimeHeaderParameter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MimeHeaderParameter"/> class.
        /// </summary>
        /// <param name="name">Specifies the name value.</param>
        /// <param name="value">The value to process.</param>
        public MimeHeaderParameter(string name, string value)
        {
            this.Name = name;
            this.Value = value;
        }

        /// <summary>
        ///     Gets the parameter name (e.g. <c>charset</c>, <c>boundary</c>).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the parameter value.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Name + "=" + this.Value;
        }
    }
}
