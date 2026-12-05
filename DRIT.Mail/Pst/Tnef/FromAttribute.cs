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
        {
            // The payload is decoded with the encoding, so it has to be set before the payload is read. Reading it
            // from the base class constructor ran before this assignment and failed with a NullReferenceException.
            this._encoding = encoding;
            this.Size = size;
            this.ReadDataAndChecksum(bytes);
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
                // Both lengths include the terminating NUL. Reading one byte less left the NUL after the name in the
                // stream, so the address began with it and lost its last character.
                this.SenderDisplayName = this._encoding.GetString(reader.ReadBytes(this.SenderNameLength)).TrimEnd('\0');
                this.SenderEmail = this._encoding.GetString(reader.ReadBytes(this.SenderEmailLength)).TrimEnd('\0');
            }
        }
    }
}
