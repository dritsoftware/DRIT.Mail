namespace DRIT.Mail.Pst.Tnef
{
    using System.Text;

    internal class BodyAttribute : AbstractTnefAttribute
    {
        private Encoding _encoding;

        internal BodyAttribute()
        {
            this.AttributeType = TnefAttributeType.Body;
            this.DataType = TnefDataType.atpString;
        }

        internal BodyAttribute(int size, byte[] bytes,Encoding encoding)
            : base(size, bytes)
        {
            this._encoding = encoding;
        }

        public string Value { get; set; }

        internal static string ReadValue(byte[] valueBytes, Encoding encoding)
        {
            return encoding.GetString(valueBytes);
        }

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.Value = ReadValue(bytes,this._encoding);
        }
    }
}
