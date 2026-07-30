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
        public PropertyIdTypePair(ushort propertyId, PropertyType propertyType)
        {
            this.PropertyId = propertyId;
            this.PropertyType = propertyType;
        }

        /// <summary>
        /// Gets or sets the PropertyId.
        /// </summary>
        public ushort PropertyId { get; set; }

        /// <summary>
        /// Gets or sets the PropertyType.
        /// </summary>
        public PropertyType PropertyType { get; set; }
    }
}
