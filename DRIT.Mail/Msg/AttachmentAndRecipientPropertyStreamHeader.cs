namespace DRIT.Mail.Msg
{
    using System.IO;

    /// <summary>
    ///     The header for the property stream contained inside an Attachment object storage or a Recipient 
    ///     object storage has the following structure.
    /// </summary>
    /// <remarks>
    ///     MS-OXMSG 2.4.1.3 Attachment Object Storage or Recipient Object Storage
    /// </remarks>
    internal class AttachmentAndRecipientPropertyStreamHeader
    {
        internal const int Size = 8;

        /// <summary>
        ///     This field MUST be set to zero when writing a .msg file and MUST be ignored when reading a .msg file.
        /// </summary>
        public ulong Reserved;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                this.Read(stream);
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public void Read(Stream stream)
        {
            this.Read(new BinaryReader(stream));
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.Reserved = reader.ReadUInt64();        
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="stream">The stream used to read or write the data.</param>
        public void Write(Stream stream)
        {
            this.Write(new BinaryWriter(stream));
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Reserved);
        }
    }
}
