namespace DRIT.Mail.Msg
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     The entry for a fixed length property has the following structure.
    /// </summary>
    /// <remarks>
    ///     2.4.2.1 Fixed Length Property Entry
    /// </remarks>
    internal class FixedLengthPropertyEntry : PropertyEntry
    {
        
        /// <summary>
        /// Initializes a new instance of the <see cref="FixedLengthPropertyEntry"/> class.
        /// </summary>
        public FixedLengthPropertyEntry()
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FixedLengthPropertyEntry"/> class.
        /// </summary>
        /// <param name="propertyIdentifier">The property identifier identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        public FixedLengthPropertyEntry(ushort propertyIdentifier,PropertyType propertyType)
        {
            this.PropertyIdentifier = propertyIdentifier;
            this.PropertyType = propertyType;
            this.Value = new byte[8];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FixedLengthPropertyEntry"/> class.
        /// </summary>
        /// <param name="propertyEntry">The property entry used by the operation.</param>
        public FixedLengthPropertyEntry(PropertyEntry propertyEntry):base(propertyEntry)
        {
            
        }
    }
}
