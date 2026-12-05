namespace DRIT.Mail.Rfc.VCard
{
    using System.Collections.Generic;

    /// <summary>
    ///     A raw vCard property (RFC 6350 §3.3, RFC 2425 §4). Consists of a name, an optional
    ///     list of parameters, and a value. This type provides raw access to any property,
    ///     including those not covered by the typed <see cref="VCard"/> model (e.g. <c>X-MS-*</c>
    ///     extension properties).
    /// </summary>
    public sealed class VCardProperty
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardProperty"/> class with no
        ///     parameters.
        /// </summary>
        /// <param name="name">The property name (e.g. <c>FN</c>, <c>X-MS-SPOUSE</c>).</param>
        /// <param name="value">The raw property value (escapes preserved, before unescaping).</param>
        public VCardProperty(string name, string value)
            : this(name, value, System.Array.Empty<VCardParameter>())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="VCardProperty"/> class.
        /// </summary>
        /// <param name="name">The property name (e.g. <c>FN</c>, <c>X-MS-SPOUSE</c>).</param>
        /// <param name="value">The raw property value (escapes preserved, before unescaping).</param>
        /// <param name="parameters">The parameters associated with this property.</param>
        public VCardProperty(string name, string value, IReadOnlyList<VCardParameter> parameters)
        {
            this.Name = name;
            this.Value = value;
            this.Parameters = parameters;
        }

        /// <summary>
        ///     Gets the property name (e.g. <c>FN</c>, <c>TEL</c>, <c>X-MS-SPOUSE</c>).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the raw property value (escapes preserved, before unescaping). Use
        ///     <see cref="Parsing.VCardTextDecoder.Unescape"/> to decode text values, or
        ///     <see cref="Parsing.VCardPropertyParser.SplitStructured"/> to split structured
        ///     values before unescaping each component.
        /// </summary>
        public string Value { get; }

        /// <summary>
        ///     Gets the parameters associated with this property. May be empty.
        /// </summary>
        public IReadOnlyList<VCardParameter> Parameters { get; }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Name + ": " + this.Value;
        }
    }
}
