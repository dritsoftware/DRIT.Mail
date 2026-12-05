namespace DRIT.Mail.Rfc.Crypto.Asn1
{
    /// <summary>
    ///     Universal ASN.1 tag numbers (X.680). These are the low 5 bits of the tag byte
    ///     for universal-class elements (class bits 00).
    /// </summary>
    public enum AsnUniversalTag
    {
        /// <summary>BOOLEAN (0x01).</summary>
        Boolean = 0x01,

        /// <summary>INTEGER (0x02).</summary>
        Integer = 0x02,

        /// <summary>BIT STRING (0x03).</summary>
        BitString = 0x03,

        /// <summary>OCTET STRING (0x04).</summary>
        OctetString = 0x04,

        /// <summary>NULL (0x05).</summary>
        Null = 0x05,

        /// <summary>OBJECT IDENTIFIER (0x06).</summary>
        ObjectIdentifier = 0x06,

        /// <summary>UTF8String (0x0C).</summary>
        Utf8String = 0x0C,

        /// <summary>PrintableString (0x13).</summary>
        PrintableString = 0x13,

        /// <summary>IA5String (0x16).</summary>
        Ia5String = 0x16,

        /// <summary>UTCTime (0x17).</summary>
        UtcTime = 0x17,

        /// <summary>GeneralizedTime (0x18).</summary>
        GeneralizedTime = 0x18,

        /// <summary>SEQUENCE (0x30, constructed).</summary>
        Sequence = 0x30,

        /// <summary>SET (0x31, constructed).</summary>
        Set = 0x31,
    }
}
