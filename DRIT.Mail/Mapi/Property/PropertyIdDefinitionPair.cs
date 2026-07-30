namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    ///     Represents a pair of property id and the property definition.
    /// </summary>
    /// <remarks>
    ///     Here the property ID is the id created by name property lookup map.
    ///     In the property definition the ID is only set, if the property's name starts with PidTag.
    /// </remarks>
    internal class PropertyIdDefinitionPair
    {
        public PropertyIdDefinitionPair(ushort propertyId, PropertyDefinition propertyDefinition)
        {
            this.PropertyId = propertyId;
            this.PropertyDefinition = propertyDefinition;
        }

        public ushort PropertyId { get; set; }

        public PropertyDefinition PropertyDefinition { get; set; }
    }
}
