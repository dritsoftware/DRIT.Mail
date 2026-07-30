namespace DRIT.Mail.Mapi.Property
{
    using System;

    /// <summary>
    /// Represents the PropertySetLongIdPair class.
    /// </summary>
    internal class PropertySetLongIdPair
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertySetLongIdPair"/> class.
        /// </summary>
        public PropertySetLongIdPair(Guid propertySetIdentifierGuid, ushort propertyLongId)
        {
            this.PropertySetIdentifierGuid = propertySetIdentifierGuid;
            this.PropertyLongId = propertyLongId;
        }

        /// <summary>
        /// Gets or sets the PropertySetIdentifierGuid.
        /// </summary>
        public Guid PropertySetIdentifierGuid { get; set; }

        /// <summary>
        /// Gets or sets the PropertyLongId.
        /// </summary>
        public ushort PropertyLongId { get; set; }

        /// <summary>
        /// The Equals method.
        /// </summary>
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
        /// Gets a value for the specified property.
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
