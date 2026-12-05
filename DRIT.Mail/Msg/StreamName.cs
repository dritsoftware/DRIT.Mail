namespace DRIT.Mail.Msg
{
    using System;
    using System.Globalization;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides stream name functionality.
    /// </summary>
    internal class StreamName
    {
        internal const string PropertyStorageNamePrefix = "__substg1.0_";

        /// <summary>
        /// Stores the property type value used by this type.
        /// </summary>
        public PropertyType PropertyType;

        /// <summary>
        /// Stores the property identifier value used by this type.
        /// </summary>
        public ushort PropertyIdentifier;

        /// <summary>
        /// Processes the is property value stream data.
        /// </summary>
        /// <param name="storageName">The storage name used by the operation.</param>
        public static bool IsPropertyValueStream(string storageName)
        {
            // "__substg1.0_" and the 8 hexadecimal digits of the tag, and for the value of a multi-valued property "-" and the
            // 8 digits of its position.
            if (storageName == null || !storageName.StartsWith(StreamName.PropertyStorageNamePrefix, System.StringComparison.Ordinal))
            {
                return false;
            }

            if (storageName.Length == 20)
            {
                return IsHexadecimal(storageName, 12, 8);
            }

            return storageName.Length == 29 && storageName[20] == '-' && IsHexadecimal(storageName, 12, 8) && IsHexadecimal(storageName, 21, 8);
        }

        private static bool IsHexadecimal(string text, int start, int count)
        {
            for (int i = start; i < start + count; i++)
            {
                char c = text[i];
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F')))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Gets or sets the name value.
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
        /// Processes the parse data.
        /// </summary>
        /// <param name="storageName">The storage name used by the operation.</param>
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
