namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System;
    using System.IO;

    /// <summary>
    ///     A Contact Address EntryID structure specifies a set of data representing recipients whose information is stored in a Contact object, 
    ///     as specified in [MS-OXOCNTC].
    /// </summary>
    /// <remarks>
    ///     2.2.5.3 Contact Address EntryID Structure
    /// </remarks>
    internal class ContactAddressEntryID
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ContactAddressEntryID"/> class.
        /// </summary>
        public ContactAddressEntryID()
        {
            this.Flags = 0;
            this.ProviderUID = new Guid(new byte[] { 0xFE, 0x42, 0xAA, 0x0A, 0x18, 0xC7, 0x1A, 0x10, 0xE8, 0x85, 0x0B, 0x65, 0x1C, 0x24, 0x00, 0x00 });
            this.Version = BitConverter.ToUInt32(new byte[] { 0x03, 0x00, 0x00, 0x00 }, 0);
            this.Type = BitConverter.ToUInt32(new byte[] { 0x04, 0x00, 0x00, 0x00 }, 0);
        }
        /// <summary>
        ///     This value MUST be set to 0x00000000. Bits in this field indicate under what circumstances a short-term EntryID is valid. 
        ///     However, in any EntryID stored in a property value, these 4 bytes MUST be zero, indicating a long-term EntryID.
        /// </summary>
        public uint Flags;

        /// <summary>
        ///     The Identifier for the provider that created the EntryID. 
        ///     This value is used to route EntryIDs to the correct provider and MUST be set to %xFE.42.AA.0A.18.C7.1A.10.E8.85.0B.65.1C.24.00.00.
        /// </summary>
        public Guid ProviderUID;

        /// <summary>
        ///     This value MUST be set to %x03.00.00.00.
        /// </summary>
        public uint Version;

        /// <summary>
        ///     This value MUST be set to %x04.00.00.00.
        /// </summary>
        public uint Type;

        /// <summary>
        ///     An unsigned integer value that MUST be a number from 0 through 5. This value represents which electronic address in the contact information to use. 
        ///     A value of 0, 1, or 2 represents Email1, Email2, and Email3 respectively, and a value of 3, 4, or 5 represents Fax1, Fax2, and Fax3 respectively. 
        ///     For more details, see [MS-OXOCNTC] section 2.2.1.2.
        /// </summary>
        public uint Index;

        /// <summary>
        ///     An unsigned integer value representing the count of bytes in the EntryIdBytes field.
        /// </summary>
        public uint EntryIdCount;

        /// <summary>
        ///     The EntryID of the Contact object that contains this address, which in turn has the format specified in section 2.2.4.2. 
        ///     The size of this structure is specified by the EntryIdCount field.&lt;4&gt;
        /// </summary>
        public byte[] EntryIdBytes;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.Flags = reader.ReadUInt32();
            this.ProviderUID = new Guid(reader.ReadBytes(16));
            this.Version = reader.ReadUInt32();
            this.Type = reader.ReadUInt32();
            this.Index = reader.ReadUInt32();
            this.EntryIdCount = reader.ReadUInt32();
            this.EntryIdBytes = DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.EntryIdCount);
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
            writer.Write(this.Type);
            writer.Write(this.Index);
            writer.Write(this.EntryIdCount);
            writer.Write(this.EntryIdBytes);
        }
    }
}
