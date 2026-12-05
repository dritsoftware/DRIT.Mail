namespace DRIT.Mail.Mapi
{
    using System.Collections.Generic;
    using System;
    using System.Text;

    using DRIT.Mail.Mapi.NamePropertyLookup;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    /// 
    /// </summary>
    internal interface IMapiPropertyReader
    {
        /// <summary>
        /// Determines whether the specified property identifier is set.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        bool IsPropertyIdSet(ushort propertyId);

        /// <summary>
        /// Gets the property ids.
        /// </summary>
        IEnumerable<ushort> GetPropertyIds();

        /// <summary>
        /// Gets the property type.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        PropertyType GetPropertyType(ushort propertyId);

        /// <summary>
        /// Gets the integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        short GetInteger16(ushort propertyId);

        /// <summary>
        /// Gets the integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        short GetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        short? GetNullableInteger16(ushort propertyId);

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        short? GetNullableInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable integer16.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        short? GetNullableInteger16(string propertyName);

        /// <summary>
        /// Gets the integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        int GetInteger32(ushort propertyId);

        /// <summary>
        /// Gets the integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        int GetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        int? GetNullableInteger32(ushort propertyId);

        /// <summary>
        /// Gets the nullable integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        int? GetNullableInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        float GetFloating32(ushort propertyId);

        /// <summary>
        /// Gets the floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        float GetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        float? GetNullableFloating32(ushort propertyId);

        /// <summary>
        /// Gets the nullable floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        float? GetNullableFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        double GetFloating64(ushort propertyId);

        /// <summary>
        /// Gets the floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        double GetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        double? GetNullableFloating64(ushort propertyId);

        /// <summary>
        /// Gets the nullable floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        double? GetNullableFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        decimal GetCurrency(ushort propertyId);

        /// <summary>
        /// Gets the currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        decimal GetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        decimal? GetNullableCurrency(ushort propertyId);

        /// <summary>
        /// Gets the nullable currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        decimal? GetNullableCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        DateTime GetFloatingTime(ushort propertyId);

        /// <summary>
        /// Gets the floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        DateTime GetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        DateTime? GetNullableFloatingTime(ushort propertyId);

        /// <summary>
        /// Gets the nullable floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        DateTime? GetNullableFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        bool GetBoolean(ushort propertyId);

        /// <summary>
        /// Gets the boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        bool GetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable boolean.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        bool? GetNullableBoolean(ushort propertyId);

        /// <summary>
        /// Gets the nullable boolean.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        bool? GetNullableBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        long GetInteger64(ushort propertyId);

        /// <summary>
        /// Gets the integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        long GetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        long? GetNullableInteger64(ushort propertyId);

        /// <summary>
        /// Gets the nullable integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        long? GetNullableInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        string GetString(ushort propertyId);

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        string GetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        string GetString(string propertyName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        string GetString8(ushort propertyId, System.Text.Encoding encoding);

        /// <summary>
        /// Gets the string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        string GetString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, System.Text.Encoding encoding);

        /// <summary>
        /// Gets the time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        DateTime GetTime(ushort propertyId);

        /// <summary>
        /// Gets the time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        DateTime GetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        DateTime? GetNullableTime(ushort propertyId);

        /// <summary>
        /// Gets the nullable time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        DateTime? GetNullableTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        Guid GetGuid(ushort propertyId);

        /// <summary>
        /// Gets the guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        Guid GetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the nullable guid.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        Guid? GetNullableGuid(ushort propertyId);

        /// <summary>
        /// Gets the nullable guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        Guid? GetNullableGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);


        /// <summary>
        /// Gets the binary.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        byte[] GetBinary(ushort propertyId);

        /// <summary>
        /// Gets the binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        byte[] GetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple integer16.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        short[] GetMultipleInteger16(ushort propertyId);

        /// <summary>
        /// Gets the multiple integer16.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        short[] GetMultipleInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple integer32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        int[] GetMultipleInteger32(ushort propertyId);

        /// <summary>
        /// Gets the multiple integer32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        int[] GetMultipleInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple floating32.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        float[] GetMultipleFloating32(ushort propertyId);

        /// <summary>
        /// Gets the multiple floating32.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        float[] GetMultipleFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple floating64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        double[] GetMultipleFloating64(ushort propertyId);

        /// <summary>
        /// Gets the multiple floating64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        double[] GetMultipleFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple currency.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        decimal[] GetMultipleCurrency(ushort propertyId);

        /// <summary>
        /// Gets the multiple currency.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        decimal[] GetMultipleCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple floating time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        DateTime[] GetMultipleFloatingTime(ushort propertyId);

        /// <summary>
        /// Gets the multiple floating time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        DateTime[] GetMultipleFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple integer64.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        long[] GetMultipleInteger64(ushort propertyId);

        /// <summary>
        /// Gets the multiple integer64.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        long[] GetMultipleInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple string.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        string[] GetMultipleString(ushort propertyId);

        /// <summary>
        /// Gets the multiple string.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        string[] GetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple string.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        string[] GetMultipleString(string propertyName);

        /// <summary>
        /// Gets the multiple string8.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        string[] GetMultipleString8(ushort propertyId, System.Text.Encoding encoding);

        /// <summary>
        /// Gets the multiple string8.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        /// <param name="encoding">The encoding to use.</param>
        string[] GetMultipleString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Encoding encoding);

        /// <summary>
        /// Gets the multiple time.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        DateTime[] GetMultipleTime(ushort propertyId);

        /// <summary>
        /// Gets the multiple time.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        DateTime[] GetMultipleTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        ///     
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        /// <returns></returns>
        Guid[] GetMultipleGuid(ushort propertyId);

        /// <summary>
        /// Gets the multiple guid.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        Guid[] GetMultipleGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        byte[][] GetMultipleBinary(ushort propertyId);

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertySetIdentifier">The property set identifier identifier.</param>
        /// <param name="propertyLongId">The MAPI property identifier.</param>
        byte[][] GetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets the multiple binary.
        /// </summary>
        /// <param name="propertyName">The MAPI property name.</param>
        byte[][] GetMultipleBinary(string propertyName);

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="propertyId">The MAPI property identifier.</param>
        byte[] GetValue(ushort propertyId);

        /// <summary>
        /// Gets or sets the name property lookup map value.
        /// </summary>
        AbstractNamePropertyLookupMap NamePropertyLookupMap { get; }
    }
}
