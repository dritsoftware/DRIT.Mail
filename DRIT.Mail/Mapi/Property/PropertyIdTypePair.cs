namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    ///     Represents a property based on its Id and type.
    /// </summary>
    /// <remarks>
    ///     It is not known whether the Id is a simple Id, or a Long Id where the exact id has to be looked up.
    ///     In PropertyDefinition this information is known.
    /// </remarks>
    internal class PropertyIdTypePair
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyIdTypePair"/> class.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        public PropertyIdTypePair(ushort propertyId, PropertyType propertyType)
        {
            this.PropertyId = propertyId;
            this.PropertyType = propertyType;
        }

        /// <summary>
        /// Gets or sets the property id value.
        /// </summary>
        public ushort PropertyId { get; set; }

        /// <summary>
        /// Gets or sets the property type value.
        /// </summary>
        public PropertyType PropertyType { get; set; }
    }
}
