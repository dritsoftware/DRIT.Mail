namespace DRIT.Mail.Pst.Tnef
{
    using System;

    internal class IntegerAttribute : AbstractTnefAttribute
    {

        internal IntegerAttribute()
        {

            this.DataType = TnefDataType.atpLong;
        }

        internal IntegerAttribute(int size, byte[] bytes)
        {
            this.Size = size;
            this.ReadDataAndChecksum(bytes);
        }

        public int Value { get; set; }

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            // attPriority is an atpShort (2 bytes); the other integer attributes are atpLong (4 bytes).
            if (bytes == null || bytes.Length < 2)
            {
                this.Value = 0;
            }
            else if (bytes.Length < 4)
            {
                this.DataType = TnefDataType.atpShort;
                this.Value = BitConverter.ToInt16(bytes, 0);
            }
            else
            {
                this.DataType = TnefDataType.atpLong;
                this.Value = BitConverter.ToInt32(bytes, 0);
            }
        }
    }
}
