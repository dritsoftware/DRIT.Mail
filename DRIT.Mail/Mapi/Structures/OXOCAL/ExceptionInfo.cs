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
        ///     The size of the ReservedBlock1 field. This field MUST be set to zero.
        /// </summary>
        public uint ReservedBlock1Size;

        /// <summary>
        ///     This field is reserved and MUST NOT be read from or written to.
        /// </summary>
        public byte[] ReservedBlock1;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(BinaryReader reader)
        {
            this.StartDateTime = reader.ReadUInt32();
            this.EndDateTime = reader.ReadUInt32();
            this.OriginalStartDate = reader.ReadUInt32();
            this.OverrideFlags = (OverrideFlags)reader.ReadUInt16();

            if ((this.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT)
            {
                this.SubjectLength = reader.ReadUInt16();
                this.SubjectLength2 = reader.ReadUInt16();
                this.Subject = Encoding.ASCII.GetString(reader.ReadBytes(this.SubjectLength2));
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_MEETINGTYPE) == OverrideFlags.ARO_MEETINGTYPE)
            {
                this.MeetingType = reader.ReadUInt32();
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_REMINDERDELTA) == OverrideFlags.ARO_REMINDERDELTA)
            {
                this.ReminderDelta = reader.ReadUInt32();
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_REMINDERDELTA) == OverrideFlags.ARO_REMINDERDELTA)
            {
                this.ReminderSet = reader.ReadUInt32();
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION)
            {
                this.LocationLength = reader.ReadUInt16();
                this.LocationLength2 = reader.ReadUInt16();
                this.Location = Encoding.ASCII.GetString(reader.ReadBytes(this.LocationLength2));
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_BUSYSTATUS) == OverrideFlags.ARO_BUSYSTATUS)
            {
                this.BusyStatus = reader.ReadUInt32();
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_ATTACHMENT) == OverrideFlags.ARO_ATTACHMENT)
            {
                this.Attachment = reader.ReadUInt32();
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_SUBTYPE) == OverrideFlags.ARO_SUBTYPE)
            {
                this.SubType = reader.ReadUInt32();
            }

            this.AppointmentColor = reader.ReadUInt32();
            this.ReservedBlock1Size = reader.ReadUInt32();
            this.ReservedBlock1 = reader.ReadBytes(Convert.ToInt32(this.ReservedBlock1Size));
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.StartDateTime);
            writer.Write(this.EndDateTime);
            writer.Write(this.OriginalStartDate);
            writer.Write((ushort)this.OverrideFlags);

            if ((this.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT)
            {
                writer.Write(this.SubjectLength);
                writer.Write(this.SubjectLength2);
                writer.Write(Encoding.ASCII.GetBytes(this.Subject));
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_MEETINGTYPE) == OverrideFlags.ARO_MEETINGTYPE)
            {
                writer.Write(this.MeetingType);
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_REMINDERDELTA) == OverrideFlags.ARO_REMINDERDELTA)
            {
                writer.Write(this.ReminderDelta);
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_REMINDERDELTA) == OverrideFlags.ARO_REMINDERDELTA)
            {
                writer.Write(this.ReminderSet);
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION)
            {
                writer.Write(this.LocationLength);
                writer.Write(this.LocationLength2);
                writer.Write(Encoding.ASCII.GetBytes(this.Location));
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_BUSYSTATUS) == OverrideFlags.ARO_BUSYSTATUS)
            {
                writer.Write(this.BusyStatus);
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_ATTACHMENT) == OverrideFlags.ARO_ATTACHMENT)
            {
                writer.Write(this.Attachment);
            }

            if ((this.OverrideFlags & OverrideFlags.ARO_SUBTYPE) == OverrideFlags.ARO_SUBTYPE)
            {
                writer.Write(this.SubType);
            }

            writer.Write(this.AppointmentColor);
            writer.Write(this.ReservedBlock1Size);
            writer.Write(this.ReservedBlock1);
        }
    }
}
