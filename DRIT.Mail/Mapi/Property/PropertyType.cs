namespace DRIT.Mail.Mapi.Property
{
    /// <summary>
    /// The different property types as defined by MAPI, [MS-OXCDATA] 2.11.1
    /// </summary>
    public enum PropertyType : ushort
    {
        /// <summary>
        ///     Any: this property type value matches any type
        /// </summary>
        PtypUnspecified = 0,

        /// <summary>
        ///     None: This property is a placeholder.
        /// </summary>
        PtypNull = 1,

        /// <summary>
        ///     2 bytes; a 16-bit integer
        /// </summary>
        PtypInteger16 = 2,

        /// <summary>
        ///     4 bytes; a 32-bit integer
        /// </summary>
        PtypInteger32 = 3,

        /// <summary>
        ///     4 bytes; a 32-bit floating point number
        /// </summary>
        PtypFloating32 = 4,

        /// <summary>
        ///     8 bytes; a 64-bit floating point number
        /// </summary>
        PtypFloating64 = 5,

        /// <summary>
        ///     8 bytes; a 64-bit signed, 
        ///     scaled integer representation of a decimal currency value, 
        ///     with four places to the right of the decimal point
        /// </summary>
        PtypCurrency = 6,

        /// <summary>
        ///     8 bytes; a 64-bit floating point number in which the whole number part represents
        ///     the number of days since December 30, 1899, and the fractional part represents 
        ///     the fraction of a day since midnight
        /// </summary>
        PtypFloatingTime = 7,

        /// <summary>
        ///     4 bytes; a 32-bit integer encoding error information as specified in section 2.4.1.
        /// </summary>
        PtypErrorCode = 0x000A,

        /// <summary>
        ///     1 byte; restricted to 1 or 0
        /// </summary>
        PtypBoolean = 0x000B,

        /// <summary>
        ///     The property value is a Component Object Model (COM) object, as specified in section 2.11.1.5.
        /// </summary>
        PtypObject = 0x000D,

        /// <summary>
        ///     8 bytes; a 64-bit integer
        /// </summary>
        PtypInteger64 = 20,

        /// <summary>
        ///     Variable size; a string of Unicode characters in UTF-16LE format encoding with terminating null character (0x0000).
        /// </summary>
        PtypString = 0x001F,
            
        /// <summary>
        ///     Variable size; a string of multibyte characters in externally specified encoding with terminating null
        /// </summary>
        PtypString8 = 0x001E,

        /// <summary>
        ///     8 bytes; a 64-bit integer representing the number of 100-nanosecond intervals since January 1, 1601
        ///     [MS-DTYP]: FILETIME
        /// </summary>
        PtypTime = 0x0040,         
            
        /// <summary>
        ///     16 bytes; a GUID with Data1, Data2, and Data3 fields in little-endian format
        ///     [MS-DTYP]: GUID
        /// </summary>
        PtypGuid = 0x0048,
            
        /// <summary>
        ///     Variable size; a 16-bit COUNT field followed by a structure as specified in section 2.11.1.4.
        /// </summary>
        PtypServerId = 0x00FB,

        /// <summary>
        ///     Variable size; a byte array representing one or more Restriction structures as specified in section 2.12.
        /// </summary>
        PtypRestriction = 0x00FD,

        /// <summary>
        ///     Variable size; a 16-bit COUNT field followed by that many rule (4) action (3) structures, as specified in [MSOXORULE] section 2.2.5.
        /// </summary>
        PtypRuleAction = 0x00FE,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many bytes.
        /// </summary>
        PtypBinary = 0x0102,
            
        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypInteger16 values.
        /// </summary>
        PtypMultipleInteger16 = 0x1002,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypInteger32 values.
        /// </summary>
        PtypMultipleInteger32 = 0x1003,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypFloating32 values.
        /// </summary>
        PtypMultipleFloating32 = 0x1004,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypFloating64 values.
        /// </summary>
        PtypMultipleFloating64 = 0x1005,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypCurrency values.
        /// </summary>
        PtypMultipleCurrency = 0x1006,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypFloatingTime values.
        /// </summary>
        PtypMultipleFloatingTime = 0x1007,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypInteger64 values.
        /// </summary>
        PtypMultipleInteger64 = 0x1014,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypString values.
        /// </summary>
        PtypMultipleString = 0x101F,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypString8 values.
        /// </summary>
        PtypMultipleString8 = 0x101E,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypTime values.
        /// </summary>
        PtypMultipleTime = 0x1040,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypGuid values.
        /// </summary>
        PtypMultipleGuid = 0x1048,

        /// <summary>
        ///     Variable size; a COUNT field followed by that many PtypBinary values.
        /// </summary>
        PtypMultipleBinary = 0x1102,
    }
}
