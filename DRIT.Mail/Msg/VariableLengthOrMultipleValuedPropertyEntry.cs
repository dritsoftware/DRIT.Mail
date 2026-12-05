namespace DRIT.Mail.Msg
{
    using System;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     The entry for a variable length property has the following structure.
    /// </summary>
    /// <remarks>
    ///     2.4.2.2 Variable Length Property or Multiple-Valued Property Entry
    /// </remarks>
    internal class VariableLengthOrMultipleValuedPropertyEntry : PropertyEntry
    {
        

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableLengthOrMultipleValuedPropertyEntry"/> class.
        /// </summary>
        public VariableLengthOrMultipleValuedPropertyEntry()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableLengthOrMultipleValuedPropertyEntry"/> class.
        /// </summary>
        /// <param name="propertyEntry">The property entry used by the operation.</param>
        public VariableLengthOrMultipleValuedPropertyEntry(PropertyEntry propertyEntry)
            : base(propertyEntry)
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VariableLengthOrMultipleValuedPropertyEntry"/> class.
        /// </summary>
        /// <param name="propertyIdentifier">The property identifier identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        /// <param name="size">The size value.</param>
        public VariableLengthOrMultipleValuedPropertyEntry(ushort propertyIdentifier, PropertyType propertyType, int size)
        {
            this.PropertyIdentifier = propertyIdentifier;
            this.PropertyType = propertyType;
            this.Size = size;
        }

        /// <summary>
        /// Gets or sets the size value.
        /// </summary>
        public int Size
        {
            get
            {
                byte[] buffer = new byte[4];
                Array.Copy(this.Value,buffer,4);
                return BitConverter.ToInt32(buffer,0);
            }
            set
            {
                this.Value = new byte[8];
                Array.Copy(BitConverter.GetBytes(value), 0, this.Value, 0, 4);
            }
        }
    }
}
