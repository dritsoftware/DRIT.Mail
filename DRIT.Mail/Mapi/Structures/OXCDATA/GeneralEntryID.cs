namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System;
    using System.IO;

    /// <summary>
    ///     Used to identify and access an object
    /// </summary>
    /// <remarks>
    ///     MS-OXCDATA 2.2.3 General EntryID Structure
    /// </remarks>
    internal class GeneralEntryID
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralEntryID"/> class.
        /// </summary>
        /// <param name="length">The length value.</param>
        public GeneralEntryID(int length)
        {
            this.Length = length;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralEntryID"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public GeneralEntryID(byte[] value)
        {
            this.Length = value.Length;
            this.Read(value);
        }

        /// <summary>
        /// Gets or sets the length value.
        /// </summary>
        public int Length { get; set; }

        internal int DataLength
        {
            get
            {
                return this.Length - 4 - 16;
            }
        }

        /// <summary>
        /// Gets or sets the flags value.
        /// </summary>
        public uint Flags { get; set; }

        /// <summary>
        /// Gets or sets the provider uid value.
        /// </summary>
        public Guid ProviderUID { get; set; }

        /// <summary>
        /// Gets or sets the provider data value.
        /// </summary>
        public byte[] ProviderData { get; private set; }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                this.Read(new BinaryReader(stream));
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.Flags = reader.ReadUInt32();
            this.ProviderUID = new Guid(reader.ReadBytes(16));
            this.ProviderData = DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.DataLength);
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.ProviderUID.ToByteArray());
            writer.Write(this.ProviderData);
        }
    }
}
