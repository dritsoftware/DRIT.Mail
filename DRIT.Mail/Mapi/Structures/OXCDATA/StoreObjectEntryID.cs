namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System;
    using System.IO;
    using DRIT.Mail.Pst.Shared.IO;

    /// <summary>
    ///     Store Object EntryID structure specifies a mailbox Store object or a public folder Store object itself, rather than a Message object or Folder object residing in such a database. 
    ///     It is used in certain property values.
    /// </summary>
    internal class StoreObjectEntryID
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StoreObjectEntryID"/> class.
        /// </summary>
        public StoreObjectEntryID()
        {
            this.Flags = 0;
            this.ProviderUID = new Guid(new byte[] { 0x38, 0xA1, 0xBB, 0x10, 0x05, 0xE5, 0x10, 0x1A, 0xA1, 0xBB, 0x08, 0x00, 0x2B, 0x2A, 0x56, 0xC2 });
            this.Version = 0;
            this.Flag = 0;
            this.DLLFileName = new byte[]
                                   {
                                       0x45,0x4D,0x53,0x4D,0x44,0x42,0x2E,0x44,0x4C,0x4C,0x00,0x00,0x00,0x00
                                   };
            this.WrappedType = BitConverter.ToUInt32(new byte[] { 0x06, 0x00, 0x00, 0x00 }, 0);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StoreObjectEntryID"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public StoreObjectEntryID(byte[] value)
        {
            this.Read(value);
        }

        /// <summary>
        ///     This value MUST be set to 0x00000000. Bits in this field indicate under what circumstances a short-term EntryID is valid. 
        ///     However, in any EntryID stored in a property value, these 4 bytes MUST be zero, indicating a long-term EntryID.
        /// </summary>
        public uint Flags;

        /// <summary>
        ///     The identifier for the provider that created the EntryID. 
        ///     This value is used to route EntryIDs to the correct provider and MUST be set to %x38.A1.BB.10.05.E5.10.1A.A1.BB.08.00.2B.2A.56.C2.
        /// </summary>
        public Guid ProviderUID;

        /// <summary>
        ///     This value MUST be set to zero.
        /// </summary>
        public byte Version;

        /// <summary>
        ///     This value MUST be set to zero.
        /// </summary>
        public byte Flag;

        /// <summary>
        ///     This field MUST be set to the following value, which represents "emsmdb.dll": %x45.4D.53.4D.44.42.2E.44.4C.4C.00.00.00.00.
        /// </summary>
        public byte[] DLLFileName;

        /// <summary>
        ///     This value MUST be set to 0x00000000.
        /// </summary>
        public uint WrappedFlags;

        /// <summary>
        ///     This field MUST be set to one of the values in the following table.
        /// </summary>
        public Guid WrappedProviderUID;

        /// <summary>
        ///     The value of this field is determined by where the folder is located. For a mailbox this value MUST be set to %x0C.00.00.00. 
        ///     For a public message store, this value MUST be set to %x06.00.00.00.
        /// </summary>
        public uint WrappedType;

        /// <summary>
        ///     A string of single-byte characters terminated by a single zero byte, indicating the short name or NetBIOS name of the server.
        /// </summary>
        public string ServerShortName;

        /// <summary>
        ///     A string of single-byte characters terminated by a single zero byte and representing the X500 DN of the mailbox, as specified in [MS-OXOAB]. 
        ///     This field is present only for mailbox databases.
        /// </summary>
        public string MailboxDN;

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
            this.Version = reader.ReadByte();
            this.Flag = reader.ReadByte();
            this.DLLFileName = reader.ReadBytes(14);
            this.WrappedFlags = reader.ReadUInt32();
            this.WrappedProviderUID = new Guid(reader.ReadBytes(16));
            this.WrappedType = reader.ReadUInt32();
            this.ServerShortName = reader.ReadNullTerminatedASCIIString();
            this.MailboxDN = reader.ReadNullTerminatedASCIIString();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.ProviderUID.ToByteArray());
            writer.Write(this.Version);
            writer.Write(this.Flag);
            writer.Write(this.DLLFileName);
            writer.Write(this.WrappedFlags);
            writer.Write(this.WrappedProviderUID.ToByteArray());
            writer.Write(this.WrappedType);
            writer.WriteNullTerminatedASCIIString(this.ServerShortName);
            writer.WriteNullTerminatedASCIIString(this.MailboxDN);
        }
    }
}
