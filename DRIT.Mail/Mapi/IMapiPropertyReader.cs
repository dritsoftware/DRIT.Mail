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
        bool IsPropertyIdSet(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        IEnumerable<ushort> GetPropertyIds();

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        PropertyType GetPropertyType(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        short GetInteger16(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        short GetInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        short? GetNullableInteger16(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        short? GetNullableInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        short? GetNullableInteger16(string propertyName);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        int GetInteger32(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        int GetInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        int? GetNullableInteger32(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        int? GetNullableInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        float GetFloating32(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        float GetFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        float? GetNullableFloating32(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        float? GetNullableFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        double GetFloating64(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        double GetFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        double? GetNullableFloating64(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        double? GetNullableFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        decimal GetCurrency(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        decimal GetCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        decimal? GetNullableCurrency(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        decimal? GetNullableCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime GetFloatingTime(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime GetFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime? GetNullableFloatingTime(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime? GetNullableFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        bool GetBoolean(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        bool GetBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        bool? GetNullableBoolean(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        bool? GetNullableBoolean(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        long GetInteger64(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        long GetInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        long? GetNullableInteger64(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        long? GetNullableInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string GetString(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string GetString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string GetString(string propertyName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        string GetString8(ushort propertyId, System.Text.Encoding encoding);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string GetString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, System.Text.Encoding encoding);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime GetTime(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime GetTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime? GetNullableTime(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime? GetNullableTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        Guid GetGuid(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        Guid GetGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        Guid? GetNullableGuid(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        Guid? GetNullableGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);


        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        byte[] GetBinary(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        byte[] GetBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        short[] GetMultipleInteger16(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        short[] GetMultipleInteger16(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        int[] GetMultipleInteger32(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        int[] GetMultipleInteger32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        float[] GetMultipleFloating32(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        float[] GetMultipleFloating32(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        double[] GetMultipleFloating64(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        double[] GetMultipleFloating64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        decimal[] GetMultipleCurrency(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        decimal[] GetMultipleCurrency(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime[] GetMultipleFloatingTime(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime[] GetMultipleFloatingTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        long[] GetMultipleInteger64(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        long[] GetMultipleInteger64(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string[] GetMultipleString(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string[] GetMultipleString(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string[] GetMultipleString(string propertyName);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string[] GetMultipleString8(ushort propertyId, System.Text.Encoding encoding);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        string[] GetMultipleString8(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId, Encoding encoding);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime[] GetMultipleTime(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        DateTime[] GetMultipleTime(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        ///     
        /// </summary>
        /// <returns></returns>
        Guid[] GetMultipleGuid(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        Guid[] GetMultipleGuid(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        byte[][] GetMultipleBinary(ushort propertyId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        byte[][] GetMultipleBinary(PropertySetIdentifier propertySetIdentifier, ushort propertyLongId);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        byte[][] GetMultipleBinary(string propertyName);

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        byte[] GetValue(ushort propertyId);

        /// <summary>
        /// The NamePropertyLookupMap method.
        /// </summary>
        AbstractNamePropertyLookupMap NamePropertyLookupMap { get; }
    }
}
