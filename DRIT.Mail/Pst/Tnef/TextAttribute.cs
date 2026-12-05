namespace DRIT.Mail.Pst.Tnef
{
    using System.Text;

    internal class TextAttribute : AbstractTnefAttribute
    {
        private Encoding _encoding;

        internal TextAttribute()
        {
            
            this.DataType = TnefDataType.atpString;
        }

        internal TextAttribute(int size, byte[] bytes, Encoding encoding)
            
        {
            this._encoding = encoding;
            this.Size = size;
            this.ReadDataAndChecksum(bytes);
        }

        public string Value { get; set; }

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.Value = this._encoding.GetString(bytes).TrimEnd('\0');
        }
    }
}
