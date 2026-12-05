namespace DRIT.Mail.Mapi.Property
{
    using System;

    /// <summary>
    /// Provides property set definition functionality.
    /// </summary>
    internal class PropertySetDefinition : IComparable<PropertySetDefinition>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertySetDefinition"/> class.
        /// </summary>
        public PropertySetDefinition()
        {
            
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertySetDefinition"/> class.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="areaName">The area name used by the operation.</param>
        /// <param name="propertySetName">The property set name used by the operation.</param>
        /// <param name="guid">The guid identifier.</param>
        public PropertySetDefinition(PropertySetIdentifier propertySetIdentifier, string areaName, string propertySetName, Guid guid)
        {
            this.PropertySetIdentifier = propertySetIdentifier;
            this.AreaName = areaName;
            this.PropertySetName = propertySetName;
            this.Guid = guid;
        }

        /// <summary>
        /// Gets or sets the property set identifier value.
        /// </summary>
        public PropertySetIdentifier? PropertySetIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the area name value.
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// Gets or sets the property set name value.
        /// </summary>
        public string PropertySetName { get; set; }

        /// <summary>
        /// Gets or sets the guid value.
        /// </summary>
        public Guid Guid { get; set; }

        /// <summary>
        /// Compares the to.
        /// </summary>
        /// <param name="other">Specifies the other value.</param>
        public int CompareTo(PropertySetDefinition other)
        {
            return this.Guid.CompareTo(other);
        }
    }
}
