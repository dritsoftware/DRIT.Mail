namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// Provides property id range functionality.
    /// </summary>
    internal class PropertyIdRange
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyIdRange"/> class.
        /// </summary>
        /// <param name="from">Specifies the from value.</param>
        /// <param name="to">Specifies the to value.</param>
        /// <param name="category">Specifies the category value.</param>
        public PropertyIdRange(ushort from, ushort to, string category)
        {
            this.From = from;
            this.To = to;
            this.Category = category;
        }

        /// <summary>
        /// Gets or sets the from value.
        /// </summary>
        public ushort From { get; set; }

        /// <summary>
        /// Gets or sets the to value.
        /// </summary>
        public ushort To { get; set; }

        /// <summary>
        /// Gets or sets the category value.
        /// </summary>
        public string Category { get; set; }
    }
}
