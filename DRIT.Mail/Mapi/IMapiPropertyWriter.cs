namespace DRIT.Mail.Mapi
{
    using System;

    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Contract for writing primitive Mapi property types to a storage. 
    /// </summary>
    internal interface IMapiPropertyWriter
    {
        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        void From(IMapiPropertyReader propertyReader);

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        void From(IMapiPropertyReader propertyReader, uint[] ignorePropertyIds);

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        void RemoveProperty(ushort propertyId);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger16(ushort propertyId, short value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger16(ushort propertyId, short? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger16(string propertyName, short value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger32(ushort propertyId, int value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger32(ushort propertyId, int? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating32(ushort propertyId, float value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating32(ushort propertyId, float? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating64(ushort propertyId, double value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating64(ushort propertyId, double? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetCurrency(ushort propertyId, decimal value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetCurrency(ushort propertyId, decimal? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloatingTime(ushort propertyId, DateTime value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloatingTime(ushort propertyId, DateTime? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value);

        /// <summary>
        ///     Sets a Boolean value specified by the property identifier to the storage.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The Boolean value to set.</param>
        void SetBoolean(ushort propertyId, bool value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetBoolean(ushort propertyId, bool? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger64(ushort propertyId, long value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger64(ushort propertyId, long? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetString(ushort propertyId, string value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetString(string propertyName, string value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetString8(ushort propertyId, string value, System.Text.Encoding encoding);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string value, System.Text.Encoding encoding);

        /// <summary>
        ///     Sets a DateTime value specified by the property identifier to the storage.
        ///     Used with PtypTime property types.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The DateTime value to set.</param>
        void SetTime(ushort propertyId, DateTime value);

        /// <summary>
        ///     Sets a DateTime value specified by the property identifier to the storage.
        ///     Used with PtypTime property types.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The DateTime value to set.</param>
        void SetTime(ushort propertyId, DateTime? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetGuid(ushort propertyId, Guid value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetGuid(ushort propertyId, Guid? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid? value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetBinary(ushort propertyId, byte[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, byte[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleInteger16(ushort propertyId, short[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleInteger32(ushort propertyId, int[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleFloating32(ushort propertyId, float[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleFloating64(ushort propertyId, double[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleCurrency(ushort propertyId, decimal[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleFloatingTime(ushort propertyId, DateTime[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleInteger64(ushort propertyId, long[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleString(ushort propertyId, string[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleString(string propertyName, string[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleString8(ushort propertyId, string[] value, System.Text.Encoding encoding);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string[] value, System.Text.Encoding encoding);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleTime(ushort propertyId, DateTime[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleGuid(ushort propertyId, Guid[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleBinary(ushort propertyId, byte[][] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, byte[][] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetMultipleBinary(string propertyName, byte[][] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetNull(ushort propertyId, PropertyType propertyType);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetNull(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, PropertyType propertyType);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetValue(ushort propertyId, PropertyType propertyType, byte[] value);

        /// <summary>
        /// Sets a value for the specified property.
        /// </summary>
        void SetValue(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, PropertyType propertyType, byte[] value);

        /// <summary>
        /// The NamePropertyLookupMap method.
        /// </summary>
        AbstractNamePropertyLookupMap NamePropertyLookupMap { get; }
    }
}
