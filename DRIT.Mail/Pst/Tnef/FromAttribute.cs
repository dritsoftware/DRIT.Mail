namespace DRIT.Mail.Pst.Tnef
{
    using System.IO;
    using System.Text;

    internal class FromAttribute : AbstractTnefAttribute
    {
        private Encoding _encoding;

        internal FromAttribute()
        {
            this.AttributeType = TnefAttributeType.From;
            //TODO this.DataType = TnefDataType.atpTriples;
        }

        internal FromAttribute(int size, byte[] bytes, Encoding encoding)
            : base(size, bytes)
        {
            this._encoding = encoding;
        }

        public short OneOff { get; set; }

        /// <summary>
        ///     Gets or sets the length of the entire structure. 
        /// </summary>
        public int StructureLength { get; set; }

        /// <summary>
        ///     Gets or sets the length of sender display name string, including the terminating null character.
        /// </summary>
        public int SenderNameLength { get; set; }

        /// <summary>
        ///     Gets or sets the length of sender e-mail string, including the terminating null character.
        /// </summary>
        public int SenderEmailLength { get; set; }

        public string SenderDisplayName { get; set; }

        public string SenderEmail { get; set; }

        private long Empty;

        internal override void ReadDataAndChecksum(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            {
                var reader = new BinaryReader(stream);
                this.OneOff = reader.ReadInt16();
                this.StructureLength = reader.ReadUInt16();
                this.SenderNameLength = reader.ReadUInt16();
                this.SenderEmailLength = reader.ReadUInt16();
                this.SenderDisplayName =  this._encoding.GetString(reader.ReadBytes(this.SenderNameLength-1));
                this.SenderEmail = this._encoding.GetString(reader.ReadBytes(this.SenderEmailLength - 1));
            }
        }
    }
}
