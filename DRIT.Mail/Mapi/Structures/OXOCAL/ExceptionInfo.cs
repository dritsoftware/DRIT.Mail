namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;
    using System.IO;
    using System.Text;

    /// <summary>
    ///     2.2.1.44.2 ExceptionInfo Structure
    /// </summary>
    internal struct ExceptionInfo
    {
        /// <summary>
        ///     The start time of the exception in local time in minutes since midnight, January 1, 1601.
        /// </summary>
        public uint StartDateTime;

        /// <summary>
        ///     The end time of the exception in local time in minutes since midnight, January 1, 1601.
        /// </summary>
        public uint EndDateTime;

        /// <summary>
        ///     The original starting time of the exception in local time in minutes since midnight, January 1, 1601.
        /// </summary>
        public uint OriginalStartDate;

        /// <summary>
        ///     A bit field that specifies what data in the ExceptionInfo structure has a value different from the recurring series. 
        ///     The valid flags for this field are summarized in the following table.
        /// </summary>
        public OverrideFlags OverrideFlags;

        /// <summary>
        ///     The value of this field is equal to the number of bytes of the Subject field plus 1. 
        /// </summary>
        /// <remarks>
        ///     This field is present only if the ARO_SUBJECT flag is set in the OverrideFlags field.
        /// </remarks>
        public ushort SubjectLength;

        /// <summary>
        ///     The number of bytes of the Subject field. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag is set in the OverrideFlags field.
        /// </remarks>
        public ushort SubjectLength2;

        /// <summary>
        ///     A non-null-terminated, non-Unicode string that is the value of the PidTagNormalizedSubject property ([MS-OXCMSG] section 2.2.1.10) in the Exception Embedded Message object. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag is set in the OverrideFlags field.
        /// </remarks>
        public string Subject;

        /// <summary>
        ///     The value of the PidLidAppointmentStateFlags property (section 2.2.1.10) in the Exception Embedded Message object. 
        ///     *This field is present only when the ARO_MEETINGTYPE flag is set in the OverrideFlags field.
        /// </summary>
        public uint MeetingType;

        /// <summary>
        ///     The value for the PidLidReminderDelta property ([MS-OXORMDR] section 2.2.1.3) in the Exception Embedded Message object. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_REMINDERDELTA flag is set in the OverrideFlags field.
        /// </remarks>
        public uint ReminderDelta;

        /// <summary>
        ///     The value for the PidLidReminderSet property ([MS-OXORMDR] section 2.2.1.1) in the Exception Embedded Message object. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_REMINDER flag is set in the OverrideFlags field.
        /// </remarks>
        public uint ReminderSet;

        /// <summary>
        ///     The number of bytes of the Location field plus 1. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_LOCATION flag is set in the OverrideFlags field.
        /// </remarks>
        public ushort LocationLength;

        /// <summary>
        ///     The number of bytes of the Location field. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_LOCATION flag is set in the OverrideFlags field.
        /// </remarks>
        public ushort LocationLength2;

        /// <summary>
        ///     A non-Unicode string that is the value of the PidLidLocation property
        ///     (section 2.2.1.4) in the Exception Embedded Message object.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_LOCATION flag is set in the OverrideFlags field.
        /// </remarks>
        public string Location;

        /// <summary>
        ///     The value for the PidLidBusyStatus property (section 2.2.1.2) in the
        ///     Exception Embedded Message object. For possible values, see section 2.2.1.2.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_BUSYSTATUS flag is set in the OverrideFlags field.
        /// </remarks>
        public uint BusyStatus;

        /// <summary>
        ///     The value of this field specifies whether the Exception Embedded
        ///     Message object contains attachments. The value will be 0x00000001 if attachments are
        ///     present, and 0x00000000 otherwise.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_ATTACHMENTS flag is set in the OverrideFlags field.
        /// </remarks>
        public uint Attachment;

        /// <summary>
        ///     The value for the PidLidAppointmentSubType property in the Exception Embedded Message object.
        ///     For possible values, see section 2.2.1.9.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBTYPE flag is set in the OverrideFlags field.
        /// </remarks>
        public uint SubType;

        /// <summary>
        ///     This field is reserved and MUST NOT be read from or written to.
        /// </summary>
        public uint AppointmentColor;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        /// <param name="reader">Specifies the reader value.</param>
        public void Read(BinaryReader reader)
        {
            this.StartDateTime = reader.ReadUInt32();
            this.EndDateTime = reader.ReadUInt32();
            this.OriginalStartDate = reader.ReadUInt32();
            this.OverrideFlags = (OverrideFlags)reader.ReadUInt16();

            // Every field after the flags is there only when its flag is set (MS-OXOCAL 2.2.1.44.1).
            if (this.Has(OverrideFlags.ARO_SUBJECT))
            {
                this.SubjectLength = reader.ReadUInt16();
                this.SubjectLength2 = reader.ReadUInt16();
                this.Subject = Encoding.ASCII.GetString(ReadChecked(reader, this.SubjectLength2));
            }

            if (this.Has(OverrideFlags.ARO_MEETINGTYPE))
            {
                this.MeetingType = reader.ReadUInt32();
            }

            if (this.Has(OverrideFlags.ARO_REMINDERDELTA))
            {
                this.ReminderDelta = reader.ReadUInt32();
            }

            if (this.Has(OverrideFlags.ARO_REMINDER))
            {
                this.ReminderSet = reader.ReadUInt32();
            }

            if (this.Has(OverrideFlags.ARO_LOCATION))
            {
                this.LocationLength = reader.ReadUInt16();
                this.LocationLength2 = reader.ReadUInt16();
                this.Location = Encoding.ASCII.GetString(ReadChecked(reader, this.LocationLength2));
            }

            if (this.Has(OverrideFlags.ARO_BUSYSTATUS))
            {
                this.BusyStatus = reader.ReadUInt32();
            }

            if (this.Has(OverrideFlags.ARO_ATTACHMENT))
            {
                this.Attachment = reader.ReadUInt32();
            }

            if (this.Has(OverrideFlags.ARO_SUBTYPE))
            {
                this.SubType = reader.ReadUInt32();
            }

            if (this.Has(OverrideFlags.ARO_APPTCOLOR))
            {
                this.AppointmentColor = reader.ReadUInt32();
            }
        }

        private bool Has(OverrideFlags flag)
        {
            return (this.OverrideFlags & flag) == flag;
        }

        /// <summary>Reads bytes, and fails with an <see cref="EndOfStreamException"/> when the data is shorter.</summary>
        internal static byte[] ReadChecked(BinaryReader reader, long count)
        {
            return DRIT.Mail.Mapi.Structures.SafeRead.Bytes(reader, count);
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.StartDateTime);
            writer.Write(this.EndDateTime);
            writer.Write(this.OriginalStartDate);
            writer.Write((ushort)this.OverrideFlags);

            if (this.Has(OverrideFlags.ARO_SUBJECT))
            {
                var subject = Encoding.ASCII.GetBytes(this.Subject ?? string.Empty);
                writer.Write((ushort)(subject.Length + 1));
                writer.Write((ushort)subject.Length);
                writer.Write(subject);
            }

            if (this.Has(OverrideFlags.ARO_MEETINGTYPE))
            {
                writer.Write(this.MeetingType);
            }

            if (this.Has(OverrideFlags.ARO_REMINDERDELTA))
            {
                writer.Write(this.ReminderDelta);
            }

            if (this.Has(OverrideFlags.ARO_REMINDER))
            {
                writer.Write(this.ReminderSet);
            }

            if (this.Has(OverrideFlags.ARO_LOCATION))
            {
                var location = Encoding.ASCII.GetBytes(this.Location ?? string.Empty);
                writer.Write((ushort)(location.Length + 1));
                writer.Write((ushort)location.Length);
                writer.Write(location);
            }

            if (this.Has(OverrideFlags.ARO_BUSYSTATUS))
            {
                writer.Write(this.BusyStatus);
            }

            if (this.Has(OverrideFlags.ARO_ATTACHMENT))
            {
                writer.Write(this.Attachment);
            }

            if (this.Has(OverrideFlags.ARO_SUBTYPE))
            {
                writer.Write(this.SubType);
            }

            if (this.Has(OverrideFlags.ARO_APPTCOLOR))
            {
                writer.Write(this.AppointmentColor);
            }
        }
    }
}
