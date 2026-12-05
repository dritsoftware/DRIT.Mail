namespace DRIT.Mail.Mapi.Property
{
    using DRIT.Mail.Pst.Shared.Encodings;
    using System;
    using System.Text;

    /// <summary>
    /// Provides property value converter functionality.
    /// </summary>
    internal class PropertyValueConverter
    {
        /// <summary>
        /// Gets the property value as string.
        /// </summary>
        /// <param name="value">The value to process.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        public static string GetPropertyValueAsString(byte[] value, PropertyType propertyType)
        {
            if (value == null)
            {
                return "NULL";
            }
            if (propertyType == PropertyType.PtypString)
            {
                return Encoding.Unicode.GetString(value);
            }

            if (propertyType == PropertyType.PtypBoolean)
            {
                return BitConverter.ToBoolean(value, 0).ToString();
            }

            if (propertyType == PropertyType.PtypInteger32)
            {
                return BitConverter.ToInt32(value, 0).ToString();
            }

            if(propertyType == PropertyType.PtypInteger64)
            {
                return BitConverter.ToInt64(value, 0).ToString();
            }

            if (propertyType == PropertyType.PtypBinary)
            {
                return value.ToHexStringWithStringBuilder();
            }

            if (propertyType == PropertyType.PtypObject)
            {
                return value.ToHexStringWithStringBuilder();
            }

            if (propertyType == PropertyType.PtypTime)
            {
                return DateTime.FromFileTimeUtc(BitConverter.ToInt64(value, 0)).ToString();
            }

            if (propertyType == PropertyType.PtypMultipleInteger32)
            {
                return string.Join(";",AbstractMapiPropertyReaderWriter.GetMultipleInteger32(value));
            }
            return string.Empty;
        }
    }
}
