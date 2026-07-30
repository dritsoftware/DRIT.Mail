namespace DRIT.Mail.Pst.Tnef
{
    using System;

    internal class IntegerAttribute : AbstractTnefAttribute
    {

        internal IntegerAttribute()
        {

            this.DataType = TnefDataType.atpString;
        }

        internal IntegerAttribute(int size, byte[] bytes)
        {
            this.Size = size;
            this.ReadDataAndChecksum(bytes);
        }

        public int Value { get; set; }

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.Value = BitConverter.ToInt32(bytes,0);
        }
    }
}
