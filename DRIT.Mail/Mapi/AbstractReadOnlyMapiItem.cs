namespace DRIT.Mail.Mapi
{
    using System;
    using System.Text;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Provides abstract read only mapi item functionality.
    /// </summary>
    public abstract class AbstractReadOnlyMapiItem
    {
        private IMapiPropertyReader _mapiPropertyReader;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractReadOnlyMapiItem"/> class.
        /// </summary>
        /// <param name="mapiPropertyReader">The mapi property reader used by the operation.</param>
        internal AbstractReadOnlyMapiItem(IMapiPropertyReader mapiPropertyReader)
        {
            this._mapiPropertyReader = mapiPropertyReader;
        }

        /// <summary>
        /// Gets or sets the mapi property reader value.
        /// </summary>
        internal IMapiPropertyReader MapiPropertyReader
        {
            get
            {
                return this._mapiPropertyReader;
            }
        }

        /// <summary>
        /// Gets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal short GetInteger16(ushort propertyId)
        {
            return this._mapiPropertyReader.GetInteger16(propertyId);
        }

        /// <summary>
        /// Gets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal short GetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetInteger16(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;Int16&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal short? GetNullableInteger16(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableInteger16(propertyId);
        }

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        internal short? GetNullableInteger16(string propertyName)
        {
            return this._mapiPropertyReader.GetNullableInteger16(propertyName);
        }

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal short? GetNullableInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableInteger16(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal int? GetInteger32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetInteger32(propertyId);
        }

        /// <summary>
        /// Gets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal int? GetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetInteger32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;Int32&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal int? GetNullableInteger32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableInteger32(propertyId);
        }

        /// <summary>
        /// Gets the nullable integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal int? GetNullableInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableInteger32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal float GetFloating32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetFloating32(propertyId);
        }

        /// <summary>
        /// Gets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal float GetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetFloating32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;float&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal float? GetNullableFloating32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableFloating32(propertyId);
        }

        /// <summary>
        /// Gets the nullable floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal float? GetNullableFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableFloating32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal double GetFloating64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetFloating64(propertyId);
        }

        /// <summary>
        /// Gets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal double GetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetFloating64(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;double&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal double? GetNullableFloating64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableFloating64(propertyId);
        }

        /// <summary>
        /// Gets the nullable floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal double? GetNullableFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableFloating64(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal decimal GetCurrency(ushort propertyId)
        {
            return this._mapiPropertyReader.GetCurrency(propertyId);
        }

        /// <summary>
        /// Gets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal decimal GetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetCurrency(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the nullable currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal decimal? GetNullableCurrency(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableCurrency(propertyId);
        }

        /// <summary>
        /// Gets the nullable currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal decimal? GetNullableCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableCurrency(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal DateTime GetFloatingTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetFloatingTime(propertyId);
        }

        /// <summary>
        /// Gets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal DateTime GetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetFloatingTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;DateTime&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal DateTime? GetNullableFloatingTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableFloatingTime(propertyId);
        }

        /// <summary>
        /// Gets the nullable floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal DateTime? GetNullableFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableFloatingTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal bool GetBoolean(ushort propertyId)
        {
            return this._mapiPropertyReader.GetBoolean(propertyId);
        }

        /// <summary>
        /// Gets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal bool GetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetBoolean(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;Boolean&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal bool? GetNullableBoolean(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableBoolean(propertyId);
        }

        /// <summary>
        /// Gets the nullable boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal bool? GetNullableBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableBoolean(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal long? GetInteger64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetInteger64(propertyId);
        }

        /// <summary>
        /// Gets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal long? GetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetInteger64(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;Int64&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal long? GetNullableInteger64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableInteger64(propertyId);
        }

        /// <summary>
        /// Gets the nullable integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal long? GetNullableInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableInteger64(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the type that a property was stored with, or null when the property is not set.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal PropertyType? GetStoredPropertyType(ushort propertyId)
        {
            return this._mapiPropertyReader.IsPropertyIdSet(propertyId)
                ? this._mapiPropertyReader.GetPropertyType(propertyId)
                : (PropertyType?)null;
        }

        /// <summary>
        ///     Gets the value of the specified property id as String.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal string GetString(ushort propertyId)
        {
            return this._mapiPropertyReader.GetString(propertyId);
        }

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal string GetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetString(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        internal string GetString(string propertyName)
        {
            return this._mapiPropertyReader.GetString(propertyName);
        }

        /// <summary>
        /// Gets the string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        internal string GetString8(ushort propertyId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetString8(propertyId, encoding);
        }

        /// <summary>
        /// Gets the string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        internal string GetString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetString8(propertySetIdentifier, propertyLongId, encoding);
        }

        /// <summary>
        /// Gets the time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal DateTime GetTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetTime(propertyId);
        }

        /// <summary>
        /// Gets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal DateTime GetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;DateTime&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal DateTime? GetNullableTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableTime(propertyId);
        }

        /// <summary>
        /// Gets the nullable time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal DateTime? GetNullableTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal Guid GetGuid(ushort propertyId)
        {
            return this._mapiPropertyReader.GetGuid(propertyId);
        }

        /// <summary>
        /// Gets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal Guid GetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetGuid(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable&lt;Guid&gt;.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal Guid? GetNullableGuid(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableGuid(propertyId);
        }

        /// <summary>
        /// Gets the nullable guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal Guid? GetNullableGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableGuid(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal byte[] GetBinary(ushort propertyId)
        {
            return this._mapiPropertyReader.GetBinary(propertyId);
        }

        /// <summary>
        /// Gets the binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal byte[] GetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetBinary(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as array of Int32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal int[] GetMultipleInteger32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetMultipleInteger32(propertyId);
        }

        /// <summary>
        /// Gets the multiple integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal int[] GetMultipleInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetMultipleInteger32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as array of Int32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal string[] GetMultipleString(ushort propertyId)
        {
            // Outlook stores the second business and home telephone numbers (and similar properties) as one string; the
            // multi-valued form of the same number is read as a list of one instead of being taken apart as a list.
            if (this._mapiPropertyReader.IsPropertyIdSet(propertyId))
            {
                var type = this._mapiPropertyReader.GetPropertyType(propertyId);
                if (type == PropertyType.PtypString || type == PropertyType.PtypString8)
                {
                    var single = this._mapiPropertyReader.GetString(propertyId);
                    return single == null ? null : new[] { single };
                }
            }

            return this._mapiPropertyReader.GetMultipleString(propertyId);
        }

        /// <summary>
        /// Gets the multiple string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal string[] GetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetMultipleString(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the multiple string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        internal string[] GetMultipleString(string propertyName)
        {
            return this._mapiPropertyReader.GetMultipleString(propertyName);
        }

        /// <summary>
        /// Gets the multiple string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        internal string[] GetMultipleString8(ushort propertyId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetMultipleString8(propertyId, encoding);
        }

        /// <summary>
        /// Gets the multiple string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        internal string[] GetMultipleString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetMultipleString8(propertySetIdentifier, propertyLongId, encoding);
        }

        //public string[] GetMultipleString8(string propertyName, Encoding encoding)
        //{
        //    return this._mapiPropertyReader.GetMultipleString8(propertyName, encoding);
        //}

        /// <summary>
        /// Gets the property name.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        internal ushort? GetPropertyName(string propertyName)
        {
            return this._mapiPropertyReader.NamePropertyLookupMap.GetPropertyIdentifier(propertyName);
        }

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        internal byte[][] GetMultipleBinary(ushort propertyId)
        {
            return this._mapiPropertyReader.GetMultipleBinary(propertyId);
        }

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        internal byte[][] GetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetMultipleBinary(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        internal byte[][] GetMultipleBinary(string propertyName)
        {
            return this._mapiPropertyReader.GetMultipleBinary(propertyName);
        }
    }
}
