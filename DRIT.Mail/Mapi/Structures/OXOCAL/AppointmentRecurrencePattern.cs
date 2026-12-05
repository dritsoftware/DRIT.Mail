namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// Provides appointment recurrence pattern functionality.
    /// </summary>
    internal class AppointmentRecurrencePattern
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentRecurrencePattern"/> class.
        /// </summary>
        public AppointmentRecurrencePattern()
        {
            this.ExceptionInfo = new List<ExceptionInfo>();
            this.ExtendedException = new List<ExtendedException>();
            this.RecurrencePattern = new RecurrencePatternStructure();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppointmentRecurrencePattern"/> class.
        /// </summary>
        /// <param name="value">The value to process.</param>
        public AppointmentRecurrencePattern(byte[] value):this()
        {
            using (var stream = new MemoryStream(value))
            {
                this.Read(new BinaryReader(stream));
            }
        }

        /// <summary>
        ///     This field is a RecurrencePattern structure, as specified in section 2.2.1.44.1, that defines the recurrences.
        /// </summary>
        public RecurrencePatternStructure RecurrencePattern;

        /// <summary>
        ///     This value MUST be set to 0x00003006.
        /// </summary>
        public uint ReaderVersion2;

        /// <summary>
        ///     This value should be set to 0x00003009 but can be set to
        ///     0x00003008. The value of this field affects the format of the ExtendedException field, as
        ///     specified in section 2.2.1.44.4.
        /// </summary>
        public uint WriterVersion2;

        /// <summary>
        ///     The number of minutes, since midnight, after which each
        ///     occurrence starts. For example, the value for midnight is 0 (zero) and the value for 12:00 P.M.
        ///     is 720.
        /// </summary>
        public uint StartTimeOffset;

        /// <summary>
        ///     The number of minutes, since midnight, after which each occurrence
        ///     ends. For example, the value for midnight is 0 (zero) and the value for 12:00 P.M. is 720.
        /// </summary>
        public uint EndTimeOffset;

        /// <summary>
        ///     An integer that specifies the number of ExceptionInfo structures
        ///     contained in the ExceptionInfo field and the number of ExtendedException structures
        ///     contained in the ExtendedException field. The value of this field MUST be the same as the
        ///     value of the ModifiedInstanceCount field in the associated ReccurencePattern structure,
        ///     as specified in section 2.2.1.44.1.
        /// </summary>
        public ushort ExceptionCount;

        /// <summary>
        ///     An array of ExceptionInfo structures. The number of structures in
        ///     this field is specified by the ExceptionCount field. For details about the ExceptionInfo
        ///     structure, see section 2.2.1.44.2.
        /// </summary>
        public List<ExceptionInfo> ExceptionInfo;

        /// <summary>
        ///     The size, in bytes, of the ReservedBlock1 field. MUST be zero.
        /// </summary>
        public uint ReservedBlock1Size;

        /// <summary>
        ///     This field is reserved and MUST be zero-length.
        /// </summary>
        public byte[] ReservedBlock1;

        /// <summary>
        ///   An array of ExtendedException structures. The number of
        ///   structures in this field is specified by the ExceptionCount field. For details about the
        ///   ExtendedException structure, see section 2.2.1.44.4.  
        /// </summary>
        public List<ExtendedException> ExtendedException;

        /// <summary>
        ///    The size, in bytes, of the ReservedBlock2 field. MUST be zero. 
        /// </summary>
        public uint ReservedBlock2Size;

        /// <summary>
        ///     This field is reserved and MUST be zero-length.
        /// </summary>
        public byte[] ReservedBlock2;

        /// <summary>
        /// Processes the to byte array data.
        /// </summary>
        public byte[] ToByteArray()
        {
            using (var stream = new MemoryStream())
            {
                var writer = new BinaryWriter(stream);
                this.Write(writer);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            
            this.RecurrencePattern.Read(reader);
            this.ReaderVersion2 = reader.ReadUInt32();
            this.WriterVersion2 = reader.ReadUInt32();
            this.StartTimeOffset = reader.ReadUInt32();
            this.EndTimeOffset = reader.ReadUInt32();
            this.ExceptionCount = reader.ReadUInt16();
            for (int i = 0; i < this.ExceptionCount; i++)
            {
                var exceptionInfo = new ExceptionInfo();
                exceptionInfo.Read(reader);
                this.ExceptionInfo.Add(exceptionInfo);
            }

            this.ReservedBlock1Size = reader.ReadUInt32();
            this.ReservedBlock1 = Structures.OXOCAL.ExceptionInfo.ReadChecked(reader, this.ReservedBlock1Size);


            for (int i = 0; i < this.ExceptionCount; i++)
            {
                var extendedException = new ExtendedException();
                extendedException.Read(reader,this,this.ExceptionInfo[i]);
                this.ExtendedException.Add(extendedException);
            }

            //TODO Why this happens?
            if (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                this.ReservedBlock2Size = reader.ReadUInt32();
                this.ReservedBlock2 = Structures.OXOCAL.ExceptionInfo.ReadChecked(reader, this.ReservedBlock2Size);
            }
            
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            this.RecurrencePattern.Write(writer);
            writer.Write(this.ReaderVersion2);
            writer.Write(this.WriterVersion2);
            writer.Write(this.StartTimeOffset);
            writer.Write(this.EndTimeOffset);
            writer.Write(this.ExceptionCount);
            for (int i = 0; i < this.ExceptionCount; i++)
            {
                this.ExceptionInfo[i].Write(writer);
            }

            writer.Write((uint)(this.ReservedBlock1 == null ? 0 : this.ReservedBlock1.Length));
            if (this.ReservedBlock1 != null)
            {
                writer.Write(this.ReservedBlock1);
            }

            for (int i = 0; i < this.ExceptionCount; i++)
            {
                var extended = i < this.ExtendedException.Count ? this.ExtendedException[i] : new ExtendedException();
                extended.Write(writer, this, this.ExceptionInfo[i]);
            }

            writer.Write((uint)(this.ReservedBlock2 == null ? 0 : this.ReservedBlock2.Length));
            if (this.ReservedBlock2 != null)
            {
                writer.Write(this.ReservedBlock2);
            }
        }


    }
}
