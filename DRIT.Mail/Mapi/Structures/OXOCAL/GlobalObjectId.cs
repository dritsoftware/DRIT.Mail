namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;
    using System.IO;

    /// <summary>
    ///     Represents the  unique identifier of the Calendar object.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.1.27 PidLidGlobalObjectId Property
    /// </remarks>
    internal class GlobalObjectId
    {


        /// <summary>
        ///     An array of 16 bytes identifying this BLOB as a Global Object ID.
        /// </summary>
        public Guid ByteArrayID;

        /// <summary>
        ///     The high-ordered byte of the 2-byte year from the PidLidExceptionReplaceTime
        ///     property if the object represents an exception; otherwise, zero.
        /// </summary>
        public byte YH;

        /// <summary>
        ///     The low-ordered byte of the 2-byte year from the ExceptionReplaceTime
        ///     property if the object represents an exception; otherwise, zero.
        /// </summary>
        public byte YL;

        /// <summary>
        ///     The month from the ExceptionReplaceTime property if the object
        ///     represents an exception; otherwise, zero. If it represents an exception, the value MUST be
        ///     one of those listed in the following table.
        /// </summary>
        public byte M;

        /// <summary>
        ///      The day of the month from the PidLidExceptionReplaceTime property if the object represents an exception; otherwise, zero.
        /// </summary>
        public byte D;

        /// <summary>
        ///     Specifies the date and time when this Global Object ID was generated.
        /// </summary>
        public DateTime CreationTime;

        /// <summary>
        ///     Reserved, MUST be all zeros.
        /// </summary>
        public ulong X;

        /// <summary>
        ///     This field specifies the size of the Data field.
        /// </summary>
        public uint Size;

        private byte[] data;

        /// <summary>
        ///     An array of bytes that ensures the uniqueness of the Global Object ID among all Calendar objects in all mailboxes.
        /// </summary>
        public byte[] Data
        {
            get
            {
                return this.data;
            }
            set
            {
                this.data = value;
                this.Size = Convert.ToUInt32(this.data.Length);
            }
        }

        /// <summary>
        /// Gets or sets the total size value.
        /// </summary>
        public int TotalSize
        {
            get
            {
                return 16 + 1 + 1 + 1 + 1 + 8 + 8 + 4 + this.Data.Length;
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public void Read(byte[] value)
        {
            using (var stream = new MemoryStream(value))
            {
                var reader = new BinaryReader(stream);
                this.Read(reader);
            }
        }
        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.ByteArrayID = new Guid(reader.ReadBytes(16));
            this.YH = reader.ReadByte();
            this.YL = reader.ReadByte();
            this.M = reader.ReadByte();
            this.D = reader.ReadByte();
            this.CreationTime = DateTime.FromFileTime(reader.ReadInt64());
            this.X = reader.ReadUInt64();
            this.Size = reader.ReadUInt32();
            this.Data = DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.Size);
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.ByteArrayID.ToByteArray());
            writer.Write(this.YH);
            writer.Write(this.YL);
            writer.Write(this.M);
            writer.Write(this.D);
            writer.Write(this.CreationTime.ToFileTime());
            writer.Write(this.X);
            writer.Write(this.Size);
            writer.Write(this.Data);
        }
    }
}
