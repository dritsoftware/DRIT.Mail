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
        public GeneralEntryID(int length)
        {
            this.Length = length;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralEntryID"/> class.
        /// </summary>
        public GeneralEntryID(byte[] value)
        {
            this.Length = value.Length;
            this.Read(value);
        }

        /// <summary>
        /// Gets or sets the Length.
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
        /// Gets or sets the Flags.
        /// </summary>
        public uint Flags { get; set; }

        /// <summary>
        /// Gets or sets the ProviderUID.
        /// </summary>
        public Guid ProviderUID { get; set; }

        /// <summary>
        /// Gets or sets the ProviderData.
        /// </summary>
        public byte[] ProviderData { get; private set; }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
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
        public void Read(BinaryReader reader)
        {
            this.Flags = reader.ReadUInt32();
            this.ProviderUID = new Guid(reader.ReadBytes(16));
            this.ProviderData = reader.ReadBytes(this.DataLength);
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.ProviderUID.ToByteArray());
            writer.Write(this.ProviderData);
        }
    }
}
