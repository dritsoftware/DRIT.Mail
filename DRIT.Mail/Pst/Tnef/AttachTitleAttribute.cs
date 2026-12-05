namespace DRIT.Mail.Pst.Tnef
{
    using System.Text;

    internal class AttachTitleAttribute : AbstractTnefAttribute
    {
        private Encoding _encoding;

        internal AttachTitleAttribute()
        {
            this.AttributeType = TnefAttributeType.Body;
            this.DataType = TnefDataType.atpString;
        }

        internal AttachTitleAttribute(int size, byte[] bytes, Encoding encoding)
        {
            // The payload is decoded with the encoding, so it has to be set before the payload is read. Reading it
            // from the base class constructor ran before this assignment and failed with a NullReferenceException.
            this._encoding = encoding;
            this.Size = size;
            this.ReadDataAndChecksum(bytes);
        }

        public string Value { get; set; }

        internal static string ReadValue(byte[] valueBytes, Encoding encoding)
        {
            return encoding.GetString(valueBytes).TrimEnd('\0');
        }

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.Value = ReadValue(bytes, this._encoding);
        }
    }
}
