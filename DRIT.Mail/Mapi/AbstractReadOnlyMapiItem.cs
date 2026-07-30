namespace DRIT.Mail.Mapi
{
    using System;
    using System.Text;

    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// Represents the AbstractReadOnlyMapiItem class.
    /// </summary>
    public abstract class AbstractReadOnlyMapiItem
    {
        private IMapiPropertyReader _mapiPropertyReader;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbstractReadOnlyMapiItem"/> class.
        /// </summary>
        internal AbstractReadOnlyMapiItem(IMapiPropertyReader mapiPropertyReader)
        {
            this._mapiPropertyReader = mapiPropertyReader;
        }

        /// <summary>
        /// The MapiPropertyReader method.
        /// </summary>
        internal IMapiPropertyReader MapiPropertyReader
        {
            get
            {
                return this._mapiPropertyReader;
            }
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal short GetInteger16(ushort propertyId)
        {
            return this._mapiPropertyReader.GetInteger16(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal short GetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetInteger16(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<Int16>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal short? GetNullableInteger16(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableInteger16(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal short? GetNullableInteger16(string propertyName)
        {
            return this._mapiPropertyReader.GetNullableInteger16(propertyName);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal short? GetNullableInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableInteger16(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal int? GetInteger32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetInteger32(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal int? GetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetInteger32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<Int32>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal int? GetNullableInteger32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableInteger32(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal int? GetNullableInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableInteger32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal float GetFloating32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetFloating32(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal float GetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetFloating32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<float>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal float? GetNullableFloating32(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableFloating32(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal float? GetNullableFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableFloating32(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal double GetFloating64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetFloating64(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal double GetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetFloating64(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<double>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal double? GetNullableFloating64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableFloating64(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal double? GetNullableFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableFloating64(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal decimal GetCurrency(ushort propertyId)
        {
            return this._mapiPropertyReader.GetCurrency(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal decimal GetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetCurrency(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal decimal? GetNullableCurrency(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableCurrency(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal decimal? GetNullableCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableCurrency(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal DateTime GetFloatingTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetFloatingTime(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal DateTime GetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetFloatingTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<DateTime>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal DateTime? GetNullableFloatingTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableFloatingTime(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal DateTime? GetNullableFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableFloatingTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal bool GetBoolean(ushort propertyId)
        {
            return this._mapiPropertyReader.GetBoolean(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal bool GetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetBoolean(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<Boolean>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal bool? GetNullableBoolean(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableBoolean(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal bool? GetNullableBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableBoolean(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal long? GetInteger64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetInteger64(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal long? GetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetInteger64(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<Int64>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal long? GetNullableInteger64(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableInteger64(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal long? GetNullableInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableInteger64(propertySetIdentifier, propertyLongId);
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
        /// Gets a value for the specified property.
        /// </summary>
        internal string GetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetString(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal string GetString(string propertyName)
        {
            return this._mapiPropertyReader.GetString(propertyName);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal string GetString8(ushort propertyId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetString8(propertyId, encoding);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal string GetString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetString8(propertySetIdentifier, propertyLongId, encoding);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal DateTime GetTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetTime(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal DateTime GetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<DateTime>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal DateTime? GetNullableTime(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableTime(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal DateTime? GetNullableTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableTime(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal Guid GetGuid(ushort propertyId)
        {
            return this._mapiPropertyReader.GetGuid(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal Guid GetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetGuid(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        ///     Gets the value of the specified property id as Nullable<Guid>.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns>The value of the specified property id. Null if propertyId is null. Null if the value for the property id is not found.</returns>
        internal Guid? GetNullableGuid(ushort propertyId)
        {
            return this._mapiPropertyReader.GetNullableGuid(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal Guid? GetNullableGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetNullableGuid(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal byte[] GetBinary(ushort propertyId)
        {
            return this._mapiPropertyReader.GetBinary(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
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
        /// Gets a value for the specified property.
        /// </summary>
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
            return this._mapiPropertyReader.GetMultipleString(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal string[] GetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetMultipleString(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal string[] GetMultipleString(string propertyName)
        {
            return this._mapiPropertyReader.GetMultipleString(propertyName);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal string[] GetMultipleString8(ushort propertyId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetMultipleString8(propertyId, encoding);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal string[] GetMultipleString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Encoding encoding)
        {
            return this._mapiPropertyReader.GetMultipleString8(propertySetIdentifier, propertyLongId, encoding);
        }

        //public string[] GetMultipleString8(string propertyName, Encoding encoding)
        //{
        //    return this._mapiPropertyReader.GetMultipleString8(propertyName, encoding);
        //}

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal ushort? GetPropertyName(string propertyName)
        {
            return this._mapiPropertyReader.NamePropertyLookupMap.GetPropertyIdentifier(propertyName);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal byte[][] GetMultipleBinary(ushort propertyId)
        {
            return this._mapiPropertyReader.GetMultipleBinary(propertyId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal byte[][] GetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId)
        {
            return this._mapiPropertyReader.GetMultipleBinary(propertySetIdentifier, propertyLongId);
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        internal byte[][] GetMultipleBinary(string propertyName)
        {
            return this._mapiPropertyReader.GetMultipleBinary(propertyName);
        }
    }
}
