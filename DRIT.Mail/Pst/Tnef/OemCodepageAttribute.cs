namespace DRIT.Mail.Pst.Tnef
{
    using System;
    using System.Text;

    internal class OemCodepageAttribute : AbstractTnefAttribute
    {
        internal OemCodepageAttribute()
        {
            this.AttributeType = TnefAttributeType.OemCodepage;
            this.DataType = TnefDataType.atpByte;
        }

        internal OemCodepageAttribute(int size, byte[] bytes)
            : base(size, bytes)
        {
            
        }

        public int CodePage { get; set; }

        public Encoding Encoding { get; set; }


        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            this.CodePage = bytes[0] + (bytes[1] << 8) + (bytes[2] << 16) + (bytes[3] << 24);
            if (this.CodePage > 0)
            {
                try
                {
                    this.Encoding = Encoding.GetEncoding(this.CodePage);
                    
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                throw new ApplicationException(string.Format("Invalid CodePage:{0}", this.CodePage));
            }
            
        }
    }
}
