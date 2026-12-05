namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    ///     Represents the structure for the ScheduleInfoAppointmentTombstone property.
    /// </summary>
    /// <remarks>
    ///     Reference: MS-OXOCAL 2.2.12.5 PidTagScheduleInfoAppointmentTombstone Property
    /// </remarks>
    internal class ScheduleInfoAppointmentTombstone
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduleInfoAppointmentTombstone"/> class.
        /// </summary>
        public ScheduleInfoAppointmentTombstone()
        {
            this.Identifier = 0xBEDEAFCD;
            this.HeaderSize = 0x00000014;
            this.Version = 0x00000003;
            this.RecordsSize = 0x00000014;
            this.Records = new List<ScheduleInfoAppointmentTombstoneRecord>();
        }

        /// <summary>
        ///     This field MUST have a value of 0xBEDEAFCD.
        /// </summary>
        public uint Identifier;

        /// <summary>
        ///     This field MUST have a value of 0x00000014.
        /// </summary>
        public uint HeaderSize;

        /// <summary>
        ///     This field MUST have a value of 0x00000003.
        /// </summary>
        public uint Version;

        /// <summary>
        ///     The number of structures contained in the Records field.
        /// </summary>
        public uint RecordsCount;

        /// <summary>
        ///     This field MUST have a value of 0x00000014.
        /// </summary>
        public uint RecordsSize;

        /// <summary>
        ///     A list of ScheduleInfoAppointmentTombstoneRecords, each of which specifies a tombstone.
        /// </summary>
        public List<ScheduleInfoAppointmentTombstoneRecord> Records;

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
            this.Identifier = reader.ReadUInt32();
            this.HeaderSize = reader.ReadUInt32();
            this.Version = reader.ReadUInt32();
            this.RecordsCount = reader.ReadUInt32();
            this.RecordsSize = reader.ReadUInt32();

            for (uint i = 0; i < this.RecordsCount; i++)
            {
                var record = new ScheduleInfoAppointmentTombstoneRecord();
                record.Read(reader);
                this.Records.Add(record);
            }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.Identifier);
            writer.Write(this.HeaderSize);
            writer.Write(this.Version);
            writer.Write(this.RecordsCount);
            writer.Write(this.RecordsSize);
            foreach (var record in this.Records)
            {
                record.Write(writer);
            }
        }
    }
}
