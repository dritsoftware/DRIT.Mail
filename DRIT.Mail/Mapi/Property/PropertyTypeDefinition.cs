namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    ///     Represents a definition for a MAPI property type.
    /// </summary>
    internal class PropertyTypeDefinition
    {
        /// <summary>
        ///     
        /// </summary>
        /// <param name="propertyType"></param>
        /// <param name="propertySize"></param>
        public PropertyTypeDefinition(PropertyType propertyType, PropertySize propertySize):this(propertyType,propertySize, false)
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyTypeDefinition"/> class.
        /// </summary>
        /// <param name="propertyType">The property type used by the operation.</param>
        /// <param name="propertySize">The property size used by the operation.</param>
        /// <param name="isMultiple">A value indicating whether is multiple.</param>
        public PropertyTypeDefinition(PropertyType propertyType, PropertySize propertySize, bool isMultiple)
        {
            this.PropertyType = propertyType;
            this.PropertySize = propertySize;
            this.IsMultiple = isMultiple;
        }

        /// <summary>
        /// Gets or sets the property type value.
        /// </summary>
        public PropertyType PropertyType { get; set; }

        /// <summary>
        /// Gets or sets the property size value.
        /// </summary>
        public PropertySize PropertySize { get; set; }

        /// <summary>
        /// Gets the property type name without prefix.
        /// </summary>
        public string GetPropertyTypeNameWithoutPrefix()
        {
            return this.PropertyType.ToString().Remove(0, "Ptyp".Length);
        }

        /// <summary>
        ///     Gets whether the property type is variable size.
        /// </summary>
        public bool IsVariableSize
        {
            get
            {
                return this.IsMultiple || this.PropertySize == PropertySize.Variable;
            }
        }

        /// <summary>
        ///     Gets whether the property type is a multiple (array) of other types. 
        /// </summary>
        public bool IsMultiple { get; private set; }

        /// <summary>
        ///     Gets whether the property size fits in four bytes.
        /// </summary>
        public bool FitsInFourBytes
        {
            get
            {
                if (this.IsMultiple)
                {
                    return false;
                }

                return !((byte)this.PropertySize > 4);
            }
        }

        /// <summary>
        ///     Gets whether the property size fits in eight bytes.
        /// </summary>
        public bool FitsInEightBytes
        {
            get
            {
                if (this.IsMultiple)
                {
                    return false;
                }
                return !((byte)this.PropertySize > 8);
            }
        }
    }
}
