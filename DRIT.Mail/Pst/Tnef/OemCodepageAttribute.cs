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
            // The code page is the first four bytes (the other four are unused). A missing or invalid code page
            // leaves Encoding null, and the caller keeps the encoding it is already using.
            this.CodePage = bytes != null && bytes.Length >= 4
                ? bytes[0] + (bytes[1] << 8) + (bytes[2] << 16) + (bytes[3] << 24)
                : 0;
            this.Encoding = this.CodePage > 0 ? ResolveEncoding(this.CodePage) : null;
        }

        /// <summary>
        ///     Returns the encoding for a code page. On .NET Core and later the Windows code pages (such as 1252) are
        ///     only available when the application has registered the code pages provider; without it Latin-1 is used,
        ///     which decodes the common Western European text correctly and never throws.
        /// </summary>
        private static Encoding ResolveEncoding(int codePage)
        {
            try
            {
                return TextEncodings.Get(codePage);
            }
            catch (ArgumentException)
            {
                return TextEncodings.Get("iso-8859-1");
            }
            catch (NotSupportedException)
            {
                return TextEncodings.Get("iso-8859-1");
            }
        }
    }
}
