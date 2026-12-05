namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides typed property value functionality.
    /// </summary>
    internal class TypedPropertyValue
    {
        /// <summary>
        /// Stores the property type value used by this type.
        /// </summary>
        public PropertyType PropertyType;

        /// <summary>
        /// Stores the property value value used by this type.
        /// </summary>
        public byte[] PropertyValue;
    }
}
