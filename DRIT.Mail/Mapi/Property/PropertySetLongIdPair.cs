namespace DRIT.Mail.Mapi.Property
{
    using System;

    /// <summary>
    /// Provides property set long id pair functionality.
    /// </summary>
    internal class PropertySetLongIdPair
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertySetLongIdPair"/> class.
        /// </summary>
        /// <param name="propertySetIdentifierGuid">The property set identifier guid identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        public PropertySetLongIdPair(Guid propertySetIdentifierGuid, ushort propertyLongId)
        {
            this.PropertySetIdentifierGuid = propertySetIdentifierGuid;
            this.PropertyLongId = propertyLongId;
        }

        /// <summary>
        /// Gets or sets the property set identifier guid value.
        /// </summary>
        public Guid PropertySetIdentifierGuid { get; set; }

        /// <summary>
        /// Gets or sets the property long id value.
        /// </summary>
        public ushort PropertyLongId { get; set; }

        /// <summary>
        /// Processes the equals data.
        /// </summary>
        /// <param name="obj">Specifies the obj value.</param>
        public override bool Equals(object obj)
        {
            var other = obj as PropertySetLongIdPair;
            if (other == null)
            {
                return false;
            }
            if (this.PropertySetIdentifierGuid != other.PropertySetIdentifierGuid)
            {
                return false;
            }
            if (this.PropertyLongId != other.PropertyLongId)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Gets the hash code.
        /// </summary>
        public override int GetHashCode()
        {
            unchecked
            {
                var result = 0;
                result = (result * 397) ^ this.PropertySetIdentifierGuid.GetHashCode();
                result = (result * 397) ^ this.PropertyLongId.GetHashCode();
                return result;
            }
        }
    }
}
