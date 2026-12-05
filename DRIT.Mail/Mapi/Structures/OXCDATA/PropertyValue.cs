namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides property value functionality.
    /// </summary>
    internal class PropertyValue 
    {
        /// <summary>
        /// Stores the type value used by this type.
        /// </summary>
        public PropertyType Type;

        /// <summary>
        /// Stores the value value used by this type.
        /// </summary>
        public byte[] Value;
    }
}
