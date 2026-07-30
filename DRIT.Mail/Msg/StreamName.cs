namespace DRIT.Mail.Msg
{
    using System;
    using System.Globalization;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Represents the StreamName class.
    /// </summary>
    internal class StreamName
    {
        internal const string PropertyStorageNamePrefix = "__substg1.0_";

        /// <summary>
        /// The PropertyType method.
        /// </summary>
        public PropertyType PropertyType;

        /// <summary>
        /// The PropertyIdentifier method.
        /// </summary>
        public ushort PropertyIdentifier;

        /// <summary>
        /// The IsPropertyValueStream method.
        /// </summary>
        public static bool IsPropertyValueStream(string storageName)
        {
            if (storageName.StartsWith(StreamName.PropertyStorageNamePrefix))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// The Name method.
        /// </summary>
        public string Name
        {
            get
            {
                return PropertyStorageNamePrefix + this.PropertyIdentifier.ToString("X4") +
                       ((uint)this.PropertyType).ToString("X4");
            }
        }

        /// <summary>
        /// The Parse method.
        /// </summary>
        public static StreamName Parse(string storageName)
        {
            var propertyTag = storageName.Substring(12, 8);
            var propertyValueStreamStorageName = new StreamName();

            propertyValueStreamStorageName.PropertyIdentifier = UInt16.Parse(propertyTag.Substring(0, 4), NumberStyles.HexNumber);
            propertyValueStreamStorageName.PropertyType = (PropertyType)ushort.Parse(propertyTag.Substring(4, 4), NumberStyles.HexNumber);

            return propertyValueStreamStorageName;
        }
    }
}
