namespace DRIT.Mail.Mapi.Structures.OXCDATA
{
    using System;
    using System.IO;

    /// <summary>
    ///     In the context of an EntryID, a Message EntryID structure, as specified in section 2.2.1.2, differs from the structure in the context of a ROP. The ReplicaId field, as specified in section 2.2.1.2, is mapped to a MessageDatabaseGuid field, and the whole ID is prefixed with flags and a provider UID field. 
    ///     In addition, the Folder ID structure, as specified in section 2.2.1.1, of the folder in which the message resides is included.
    /// </summary>
    internal class MessageEntryID
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MessageEntryID"/> class.
        /// </summary>
        public MessageEntryID()
        {
            this.Flags = 0;
            this.ProviderUID = new Guid(new byte[] { 0x1A, 0x44, 0x73, 0x90, 0xAA, 0x66, 0x11, 0xCD, 0x9B, 0xC8, 0x00, 0xAA, 0x00, 0x2F, 0xC4, 0x5A });
            this.Pad1 = 0;
            this.Pad2 = 0;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageEntryID"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public MessageEntryID(byte[] value)
        {
            this.Read(value);
        }

        /// <summary>
        ///     This value MUST be set to 0x00000000. Bits in this field indicate under what circumstances a short-term EntryID is valid. 
        ///     However, in any EntryID stored in a property value, these 4 bytes MUST be zero, indicating a long-term EntryID.
        /// </summary>
        public uint Flags;

        /// <summary>
        ///     The value of this field is determined by where the folder is located. For a folder in a private mailbox, this value MUST be set to the value of the MailboxGuid field from the RopLogon ROP response buffer ([MS-OXCROPS] section 2.2.3.1). 
        ///     For a folder in the public message store, this value MUST be set to %x1A.44.73.90.AA.66.11.CD.9B.C8.00.AA.00.2F.C4.5A.
        /// </summary>
        public Guid ProviderUID;

        /// <summary>
        ///     One of several Store object types specified in the table in section 2.2.4.
        /// </summary>
        public ushort MessageType;

        /// <summary>
        ///     A GUID associated with the Store object of the folder in which the message resides and corresponding to the ReplicaId field in the folder ID structure, as specified in section 2.2.1.1.
        /// </summary>
        public Guid FolderDatabaseGuid;

        /// <summary>
        ///     An unsigned integer identifying the folder in which the message resides.
        /// </summary>
        public ulong FolderGlobalCounter;

        /// <summary>
        ///     This value MUST be set to zero.
        /// </summary>
        public ushort Pad1;

        /// <summary>
        ///     A GUID associated with the Store object of the message and corresponding to the ReplicaId field of the Message ID structure, as specified in section 2.2.1.2.
        /// </summary>
        public Guid MessageDatabaseGuid;

        /// <summary>
        ///     An unsigned integer identifying the message.
        /// </summary>
        public ulong MessageGlobalCounter;

        /// <summary>
        ///     This value MUST be set to zero.
        /// </summary>
        public ushort Pad2;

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
            this.MessageType = reader.ReadUInt16();
            this.FolderDatabaseGuid = new Guid(reader.ReadBytes(16));
            this.FolderGlobalCounter = reader.ReadUInt64();
            this.Pad1 = reader.ReadUInt16();
            this.MessageDatabaseGuid = new Guid(reader.ReadBytes(16));
            this.MessageGlobalCounter = reader.ReadUInt64();
            this.Pad2 = reader.ReadUInt16();
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Flags);
            writer.Write(this.ProviderUID.ToByteArray());
            writer.Write(this.MessageType);
            writer.Write(this.FolderDatabaseGuid.ToByteArray());
            writer.Write(this.FolderGlobalCounter);
            writer.Write(this.Pad1);
            writer.Write(this.MessageDatabaseGuid.ToByteArray());
            writer.Write(this.MessageGlobalCounter);
            writer.Write(this.Pad2);
        }
    }
}
