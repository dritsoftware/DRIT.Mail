namespace DRIT.Mail.Pst.Tnef
{
    internal class AttachDataAttribute : AbstractTnefAttribute
    {
        internal AttachDataAttribute()
        {
            this.DataType = TnefDataType.atpDate;
        }

        internal AttachDataAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {

        }

        public byte[] Value { get; set; }


        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.Value = bytes;
        }
    }
}
