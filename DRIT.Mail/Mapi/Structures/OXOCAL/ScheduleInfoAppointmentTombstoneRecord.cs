namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     The Record structure specifies a tombstone within the Records field of the PidTagScheduleInfoAppointmentTombstone property.
    /// </summary>
    internal class ScheduleInfoAppointmentTombstoneRecord
    {
        /// <summary>
        /// The WindowsBaseDateTime1601 method.
        /// </summary>
        public static DateTime WindowsBaseDateTime1601 = new DateTime(1601,1,1);

        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduleInfoAppointmentTombstoneRecord"/> class.
        /// </summary>
        public ScheduleInfoAppointmentTombstoneRecord()
        {
            this.GlobalObjectId = new GlobalObjectId();
        }

        /// <summary>
        ///     The start time of the Meeting object in minutes since midnight, January 1, 1601, UTC.
        /// </summary>
        private uint startTime;

        /// <summary>
        /// Gets or sets the start time value.
        /// </summary>
        public DateTime StartTime
        {
            get
            {
                return WindowsBaseDateTime1601.AddMinutes(this.startTime);
            }

            set
            {
                this.startTime = Convert.ToUInt32((value - WindowsBaseDateTime1601).TotalMinutes);
            }
        }

        /// <summary>
        ///     The end time of the Meeting object in minutes since midnight, January 1, 1601, UTC.
        /// </summary>
        private uint endTime;

        /// <summary>
        /// Gets or sets the end time value.
        /// </summary>
        public DateTime EndTime
        {
            get
            {
                return WindowsBaseDateTime1601.AddMinutes(this.endTime);
            }

            set
            {
                this.endTime = Convert.ToUInt32((value - WindowsBaseDateTime1601).TotalMinutes);
            }
        }

        /// <summary>
        ///     The size, in bytes, of the GlobalObjectId field.
        /// </summary>
        public uint GlobalObjectIdSize;

        /// <summary>
        ///     The value of the GlobalObjectId property of the meeting that this record represents.
        /// </summary>
        public GlobalObjectId GlobalObjectId;

        /// <summary>
        ///     The size, in bytes, of the Username field.
        /// </summary>
        public uint UsernameSize;

        private string username;

        /// <summary>
        ///     A non-Unicode string. The value of the Username field is equal to the
        ///     value of the DisplayName property of the Address Book object of the user who added the tombstone.
        /// </summary>
        public string Username
        {
            get
            {
                return this.username;
            }
            set
            {
                this.username = value;
                this.UsernameSize = Convert.ToUInt32(this.username.Length);
            }
        }

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.startTime = reader.ReadUInt32();
            this.endTime = reader.ReadUInt32();
            this.GlobalObjectIdSize = reader.ReadUInt32();
            this.GlobalObjectId.Read(reader);
            this.UsernameSize = reader.ReadUInt32();
            this.Username = Encoding.ASCII.GetString(DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, this.UsernameSize));
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.startTime);
            writer.Write(this.endTime);
            writer.Write(this.GlobalObjectIdSize);
            this.GlobalObjectId.Write(writer);
            writer.Write(this.UsernameSize);
            writer.Write(Encoding.ASCII.GetBytes(this.Username));
        }
    }
}
