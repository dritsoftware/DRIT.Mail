namespace DRIT.Mail.Mapi.Property
{
    using System;

    /// <summary>
    /// Represents the PropertySetDefinition class.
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
        public PropertySetDefinition(PropertySetIdentifier propertySetIdentifier, string areaName, string propertySetName, Guid guid)
        {
            this.PropertySetIdentifier = propertySetIdentifier;
            this.AreaName = areaName;
            this.PropertySetName = propertySetName;
            this.Guid = guid;
        }

        /// <summary>
        /// Gets or sets the PropertySetIdentifier.
        /// </summary>
        public PropertySetIdentifier? PropertySetIdentifier { get; set; }

        /// <summary>
        /// Gets or sets the AreaName.
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// Gets or sets the PropertySetName.
        /// </summary>
        public string PropertySetName { get; set; }

        /// <summary>
        /// Gets or sets the Guid.
        /// </summary>
        public Guid Guid { get; set; }

        /// <summary>
        /// The CompareTo method.
        /// </summary>
        public int CompareTo(PropertySetDefinition other)
        {
            return this.Guid.CompareTo(other);
        }
    }
}
