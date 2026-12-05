namespace DRIT.Mail.Rfc.VCard
{
    /// <summary>
    ///     A single name-value parameter of a vCard property (RFC 6350 §3.4,
    ///     RFC 2425 §4). For example, the <c>TYPE=work</c> portion of
    ///     <c>TEL;TYPE=work:+1-555-1234</c>.
    /// </summary>
    public sealed class VCardParameter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardParameter"/> class.
        /// </summary>
        /// <param name="name">The parameter name (e.g. <c>TYPE</c>).</param>
        /// <param name="value">The parameter value (e.g. <c>work</c>).</param>
        public VCardParameter(string name, string value)
        {
            this.Name = name;
            this.Value = value;
        }

        /// <summary>
        ///     Gets the parameter name (e.g. <c>TYPE</c>, <c>PREF</c>, <c>ENCODING</c>).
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
