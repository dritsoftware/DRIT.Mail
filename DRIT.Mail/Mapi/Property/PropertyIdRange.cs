namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// Represents the PropertyIdRange class.
    /// </summary>
    internal class PropertyIdRange
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyIdRange"/> class.
        /// </summary>
        public PropertyIdRange(ushort from, ushort to, string category)
        {
            this.From = from;
            this.To = to;
            this.Category = category;
        }

        /// <summary>
        /// Gets or sets the From.
        /// </summary>
        public ushort From { get; set; }

        /// <summary>
        /// Gets or sets the To.
        /// </summary>
        public ushort To { get; set; }

        /// <summary>
        /// Gets or sets the Category.
        /// </summary>
        public string Category { get; set; }
    }
}
