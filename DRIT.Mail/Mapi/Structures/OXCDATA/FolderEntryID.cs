namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System;
    using System.IO;

    /// <summary>
    ///     A Folder EntryID structure specifies a set of data that identify a Store object. 
    ///     The format and information of Folder EntryID structures differ from that of EntryIDs used in ROPs. For folders, the ReplicaId field, as specified in section 2.2.1.1, is mapped to a DatabaseGuid by using the RopLongTermIdFromId ROP ([MS-OXCROPS] section 2.2.3.8).
    ///     This less compact format is necessary because no assumptions can be made about the Store object context in which a Folder EntryID structure is used.
    /// </summary>
    /// <remarks>
    ///     2.2.4.1 Folder EntryID Structure
    /// </remarks>
    internal class FolderEntryID
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FolderEntryID"/> class.
        /// </summary>
        public FolderEntryID()
        {
            this.Flags = 0;
            this.ProviderUID = new Guid(new byte[] { 0x1A, 0x44, 0x73, 0x90, 0xAA, 0x66, 0x11, 0xCD, 0x9B, 0xC8, 0x00, 0xAA, 0x00, 0x2F, 0xC4, 0x5A });
            this.Pad = 0;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="FolderEntryID"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public FolderEntryID(byte[] value)
        {
            this.Read(value);
        }
        /// <summary>
        ///     This value MUST be set to 0x00000000. Bits in this field indicate under what circumstances a short-term EntryID is valid. 
        ///     However, in any EntryID stored in a property value, these 4 bytes MUST be zero, indicating a long-term EntryID.
        /// </summary>
        public uint Flags;

        /// <summary>
        ///     The value of this field is determined by where the folder is located. 
        ///     For a folder in a private mailbox, this value MUST be set to value of the MailboxGuid field from the RopLogon ROP response buffer ([MS-OXCROPS] section 2.2.3.1). 
        ///     For a folder in the public message store, this value MUST be set to %x1A.44.73.90.AA.66.11.CD.9B.C8.00.AA.00.2F.C4.5A.
        /// </summary>
        public Guid ProviderUID;

        /// <summary>
        ///     One of several Store object types specified in the table in section 2.2.4.
        /// </summary>
        public ushort FolderType;

        /// <summary>
        ///     A GUID associated with the Store object and corresponding to the ReplicaId field of the FID structure.
        /// </summary>
        public Guid DatabaseGuid;

        /// <summary>
        ///     An unsigned integer identifying the folder.
        /// </summary>
        public uint GlobalCounter;

        /// <summary>
        ///     This value MUST be set to zero.
        /// </summary>
        public ushort Pad;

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
            this.FolderType = reader.ReadUInt16();
            this.DatabaseGuid = new Guid(reader.ReadBytes(16));
            this.GlobalCounter = reader.ReadUInt32();
            this.Pad = reader.ReadUInt16();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.ProviderUID.ToByteArray());
            writer.Write(this.FolderType);
            writer.Write(this.DatabaseGuid.ToByteArray());
            writer.Write(this.GlobalCounter);
            writer.Write(this.Pad);
        }
    }
}
