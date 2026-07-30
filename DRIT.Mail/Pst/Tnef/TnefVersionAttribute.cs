namespace DRIT.Mail.Pst.Tnef
{
    using System;
    using System.Text;

    internal class TnefVersionAttribute : AbstractTnefAttribute
    {
        internal TnefVersionAttribute()
        {
            this.AttributeType = TnefAttributeType.TnefVersion;
            this.DataType = TnefDataType.atpDword;
        }

        internal TnefVersionAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {
            
        }

        public int Value { get; set; }

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.Value = BitConverter.ToInt32(bytes,0);
        }
    }
}
