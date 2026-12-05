namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using DRIT.Mail.Pst.Shared.IO;
    using System;
    using System.IO;

    /// <summary>
    ///     Specifies several types of Address Book objects, including individual users, distribution lists, containers, and templates.
    /// </summary>
    /// <remarks>
    ///     MS-OXCDATA 2.2.5.2 Address Book EntryID Structure
    /// </remarks>
    public class AddressBookEntryId
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddressBookEntryId"/> class.
        /// </summary>
        public AddressBookEntryId()
        {
            this.Flags = 0;
            this.ProviderUid = new Guid(new byte[]{0xDC,0xA7,0x40,0xC8,0xC0,0x42,0x10,0x1A,0xB4,0xB9,0x08,0x00,0x2B,0x2F,0xE1,0x82});
            this.Version = BitConverter.ToInt32(new byte[]{0x01,0x00,0x00,0x00},0);
        }

        /// <summary>
        ///     This value MUST be set to 0x00000000. Bits in this field indicate under what
        ///     circumstances a short-term EntryID is valid. However, in any EntryID stored in a property
        ///     value, these 4 bytes MUST be zero, indicating a long-term EntryID.
        /// </summary>
        public uint Flags { get; set; }

        /// <summary>
        ///     The identifier for the provider that created the EntryID. This value is
        ///     used to route EntryIDs to the correct provider and MUST be set to
        ///     %xDC.A7.40.C8.C0.42.10.1A.B4.B9.08.00.2B.2F.E1.82.
        /// </summary>
        public Guid ProviderUid { get; set; }

        /// <summary>
        ///     This value MUST be set to %x01.00.00.00.
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// Gets or sets the type value.
        /// </summary>
        public AddressBookEntryIDType Type { get; set; }

        /// <summary>
        /// Gets or sets the x500 dn value.
        /// </summary>
        public string X500DN { get; set; }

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
            this.ProviderUid = new Guid(reader.ReadBytes(16));
            this.Version = reader.ReadInt32();
            this.Type = (AddressBookEntryIDType)reader.ReadUInt32();
            this.X500DN = reader.ReadNullTerminatedASCIIString();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.ProviderUid.ToByteArray());
            writer.Write(this.Version);
            writer.Write((uint)this.Type);
            writer.WriteNullTerminatedASCIIString(this.X500DN);
        }
    }
}
