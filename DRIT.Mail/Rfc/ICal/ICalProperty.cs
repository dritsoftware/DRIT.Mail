namespace DRIT.Mail.Rfc.ICal
{
    using System.Collections.Generic;

    /// <summary>
    ///     A raw iCalendar property (RFC 5545 §3.3). Consists of a name, an optional list of
    ///     parameters, and a value. This type provides raw access to any property, including
    ///     those not covered by the typed <see cref="Calendar"/> model (e.g.
    ///     <c>X-MICROSOFT-*</c> extension properties).
    /// </summary>
    public sealed class ICalProperty
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalProperty"/> class with no
        ///     parameters.
        /// </summary>
        /// <param name="name">The property name (e.g. <c>SUMMARY</c>, <c>X-MICROSOFT-CDO-BUSYSTATUS</c>).</param>
        /// <param name="value">The raw property value (escapes preserved, before unescaping).</param>
        public ICalProperty(string name, string value)
            : this(name, value, System.Array.Empty<ICalParameter>())
        {
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalProperty"/> class.
        /// </summary>
        /// <param name="name">The property name (e.g. <c>DTSTART</c>, <c>SUMMARY</c>).</param>
        /// <param name="value">The raw property value (escapes preserved, before unescaping).</param>
        /// <param name="parameters">The parameters associated with this property.</param>
        public ICalProperty(string name, string value, IReadOnlyList<ICalParameter> parameters)
        {
            this.Name = name;
            this.Value = value;
            this.Parameters = parameters;
        }

        /// <summary>
        ///     Gets the property name (e.g. <c>DTSTART</c>, <c>SUMMARY</c>,
        ///     <c>X-MICROSOFT-CDO-BUSYSTATUS</c>).
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the raw property value (escapes preserved, before unescaping). Use
        ///     <see cref="Parsing.ICalTextDecoder.Unescape"/> to decode text values.
        /// </summary>
        public string Value { get; }

        /// <summary>
        ///     Gets the parameters associated with this property. May be empty.
        /// </summary>
        public IReadOnlyList<ICalParameter> Parameters { get; }

        /// <summary>
        /// Processes the to string data.
        /// </summary>
        public override string ToString()
        {
            return this.Name + ": " + this.Value;
        }
    }
}
