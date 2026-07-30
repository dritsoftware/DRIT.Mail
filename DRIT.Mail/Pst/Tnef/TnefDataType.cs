namespace DRIT.Mail.Pst.Tnef
{
    // TNEF data types
    internal enum TnefDataType : ushort
    {
        atpTriples = 0x0000,

        atpString = 0x0001,

        atpText = 0x0002,

        atpDate = 0x0003,

        atpShort = 0x0004,

        atpLong = 0x0005,

        atpByte = 0x0006,

        atpWord = 0x0007,

        atpDword = 0x0008,

        atpMax = 0x0009
    }
}
