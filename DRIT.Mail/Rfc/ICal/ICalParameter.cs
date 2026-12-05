namespace DRIT.Mail.Rfc.ICal
{
    /// <summary>
    ///     A single name-value parameter of an iCalendar property (RFC 5545 §3.2). For
    ///     example, the <c>TZID=America/New_York</c> portion of
    ///     <c>DTSTART;TZID=America/New_York:20260719T140000</c>.
    /// </summary>
    public sealed class ICalParameter
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ICalParameter"/> class.
        /// </summary>
        /// <param name="name">The parameter name (e.g. <c>TZID</c>, <c>VALUE</c>, <c>ROLE</c>).</param>
        /// <param name="value">The parameter value.</param>
        public ICalParameter(string name, string value)
        {
            this.Name = name;
            this.Value = value;
        }

        /// <summary>
        ///     Gets the parameter name (e.g. <c>TZID</c>, <c>VALUE</c>, <c>ROLE</c>).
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
