namespace DRIT.Mail.Msg
{
    using System.IO;

    /// <summary>
    ///     The header for the property stream contained inside any Embedded Message object storage has the 
    ///     following structure.
    /// </summary>
    /// <remarks>
    ///     2.4.1.2 Embedded Message object Storage
    /// </remarks>
    internal class EmbeddedMessagePropertyStreamHeader
    {
        internal const int Size = 24;

        /// <summary>
        ///     This field MUST be set to zero when writing a .msg file and MUST be ignored when reading a .msg file.
        /// </summary>
        public ulong Reserved;

        /// <summary>
        ///     The ID to use for naming the next Recipient object storage if one 
        ///     is created inside the .msg file. The naming convention to be used is specified in section 2.2.1. 
        ///     If no Recipient object storages are contained in the .msg file, this field MUST be set to 0.
        /// </summary>
        public uint NextRecipientID;

        /// <summary>
        ///     The ID to use for naming the next Attachment object storage 
        ///     if one is created inside the .msg file. The naming convention to be used is specified in section 
        ///     2.2.2. If no Attachment object storages are contained in the .msg file, this field MUST be set 
        ///     to 0.
        /// </summary>
        public uint NextAttachmentID;

        /// <summary>
        ///     The number of Recipient objects.
        /// </summary>
        public uint RecipientCount;

        /// <summary>
        ///     The number of Attachment objects.
        /// </summary>
        public uint AttachmentCount;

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
            this.NextRecipientID = reader.ReadUInt32();
            this.NextAttachmentID = reader.ReadUInt32();
            this.RecipientCount = reader.ReadUInt32();
            this.AttachmentCount = reader.ReadUInt32();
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
            writer.Write(this.NextRecipientID);
            writer.Write(this.NextAttachmentID);
            writer.Write(this.RecipientCount);
            writer.Write(this.AttachmentCount);
        }
    }
}
