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
        /// <param name="propertyReader">The property reader used by the operation.</param>
        void From(IMapiPropertyReader propertyReader);

        /// <summary>
        /// Copies property values from the specified source.
        /// </summary>
        /// <param name="propertyReader">The property reader used by the operation.</param>
        /// <param name="ignorePropertyIds">The ignore property ids used by the operation.</param>
        void From(IMapiPropertyReader propertyReader, uint[] ignorePropertyIds);

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        void RemoveProperty(ushort propertyId);

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger16(ushort propertyId, short value);

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger16(ushort propertyId, short? value);

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short value);

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short? value);

        /// <summary>
        /// Sets the integer16.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger16(string propertyName, short value);

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger32(ushort propertyId, int value);

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger32(ushort propertyId, int? value);

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int value);

        /// <summary>
        /// Sets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int? value);

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating32(ushort propertyId, float value);

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating32(ushort propertyId, float? value);

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float value);

        /// <summary>
        /// Sets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float? value);

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating64(ushort propertyId, double value);

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating64(ushort propertyId, double? value);

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double value);

        /// <summary>
        /// Sets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double? value);

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetCurrency(ushort propertyId, decimal value);

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetCurrency(ushort propertyId, decimal? value);

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal value);

        /// <summary>
        /// Sets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal? value);

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloatingTime(ushort propertyId, DateTime value);

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloatingTime(ushort propertyId, DateTime? value);

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value);

        /// <summary>
        /// Sets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value);

        /// <summary>
        ///     Sets a Boolean value specified by the property identifier to the storage.
        /// </summary>
        /// <param name="propertyId">The property identifier.</param>
        /// <param name="value">The Boolean value to set.</param>
        void SetBoolean(ushort propertyId, bool value);

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetBoolean(ushort propertyId, bool? value);

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool value);

        /// <summary>
        /// Sets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, bool? value);

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger64(ushort propertyId, long value);

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger64(ushort propertyId, long? value);

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long value);

        /// <summary>
        /// Sets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long? value);

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetString(ushort propertyId, string value);

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string value);

        /// <summary>
        /// Sets the string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        void SetString(string propertyName, string value);

        /// <summary>
        /// Sets the string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        void SetString8(ushort propertyId, string value, System.Text.Encoding encoding);

        /// <summary>
        /// Sets the string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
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
        /// Sets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime value);

        /// <summary>
        /// Sets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime? value);

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetGuid(ushort propertyId, Guid value);

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetGuid(ushort propertyId, Guid? value);

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid value);

        /// <summary>
        /// Sets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid? value);

        /// <summary>
        /// Sets the value of a property of the type object; a null value removes the property.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetObject(ushort propertyId, byte[] value);

        /// <summary>
        /// Sets the binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetBinary(ushort propertyId, byte[] value);

        /// <summary>
        /// Sets the binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, byte[] value);

        /// <summary>
        /// Sets the multiple integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleInteger16(ushort propertyId, short[] value);

        /// <summary>
        /// Sets the multiple integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, short[] value);

        /// <summary>
        /// Sets the multiple integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleInteger32(ushort propertyId, int[] value);

        /// <summary>
        /// Sets the multiple integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, int[] value);

        /// <summary>
        /// Sets the multiple floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleFloating32(ushort propertyId, float[] value);

        /// <summary>
        /// Sets the multiple floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, float[] value);

        /// <summary>
        /// Sets the multiple floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleFloating64(ushort propertyId, double[] value);

        /// <summary>
        /// Sets the multiple floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, double[] value);

        /// <summary>
        /// Sets the multiple currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleCurrency(ushort propertyId, decimal[] value);

        /// <summary>
        /// Sets the multiple currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, decimal[] value);

        /// <summary>
        /// Sets the multiple floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleFloatingTime(ushort propertyId, DateTime[] value);

        /// <summary>
        /// Sets the multiple floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime[] value);

        /// <summary>
        /// Sets the multiple integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleInteger64(ushort propertyId, long[] value);

        /// <summary>
        /// Sets the multiple integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, long[] value);

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleString(ushort propertyId, string[] value);

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string[] value);

        /// <summary>
        /// Sets the multiple string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleString(string propertyName, string[] value);

        /// <summary>
        /// Sets the multiple string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        void SetMultipleString8(ushort propertyId, string[] value, System.Text.Encoding encoding);

        /// <summary>
        /// Sets the multiple string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        /// <param name="encoding">The encoding to use.</param>
        void SetMultipleString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, string[] value, System.Text.Encoding encoding);

        /// <summary>
        /// Sets the multiple time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleTime(ushort propertyId, DateTime[] value);

        /// <summary>
        /// Sets the multiple time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, DateTime[] value);

        /// <summary>
        /// Sets the multiple guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleGuid(ushort propertyId, Guid[] value);

        /// <summary>
        /// Sets the multiple guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Guid[] value);

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleBinary(ushort propertyId, byte[][] value);

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, byte[][] value);

        /// <summary>
        /// Sets the multiple binary.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        /// <param name="value">The value to process.</param>
        void SetMultipleBinary(string propertyName, byte[][] value);

        /// <summary>
        /// Sets the null.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        void SetNull(ushort propertyId, PropertyType propertyType);

        /// <summary>
        /// Sets the null.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        void SetNull(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, PropertyType propertyType);

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        /// <param name="value">The value to process.</param>
        void SetValue(ushort propertyId, PropertyType propertyType, byte[] value);

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="propertyType">The property type used by the operation.</param>
        /// <param name="value">The value to process.</param>
        void SetValue(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, PropertyType propertyType, byte[] value);

        /// <summary>
        /// Gets or sets the name property lookup map value.
        /// </summary>
        AbstractNamePropertyLookupMap NamePropertyLookupMap { get; }
    }
}
