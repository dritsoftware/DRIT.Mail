namespace DRIT.Mail.Pst.Tnef
{
    using System;

    internal class TnefDateAttribute : AbstractTnefAttribute
    {
        internal TnefDateAttribute()
        {
            this.DataType = TnefDataType.atpDate;
        }

        internal TnefDateAttribute(int size, byte[] bytes):base(size,bytes)
        {
            
        }

        public DateTime Value { get; set; }

        internal static DateTime ReadValue(byte[] valueBytes)
        {
            int pos = 0;
            var date = new DateTime(
                                (valueBytes[pos++] + (valueBytes[pos++] << 8)),
                                (valueBytes[pos++] + (valueBytes[pos++] << 8)),
                                (valueBytes[pos++] + (valueBytes[pos++] << 8)),
                                (valueBytes[pos++] + (valueBytes[pos++] << 8)),
                                (valueBytes[pos++] + (valueBytes[pos++] << 8)),
                                (valueBytes[pos++] + (valueBytes[pos++] << 8)));
            return date;
        }

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.Value = ReadValue(bytes);
        }
    }
}
