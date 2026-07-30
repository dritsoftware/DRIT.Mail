namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;
    using System.IO;
    using System.Text;

    /// <summary>
    /// Represents the ExtendedException class.
    /// </summary>
    internal class ExtendedException
    {
        /// <summary>
        ///     The value of the PidLidChangeHighlight property (section
        ///     2.2.6.2) in the Exception object.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the WriterVersion2 field in
        ///     the associated AppointmentRecurrencePattern structure specified in section 2.2.1.44.5 is
        ///     greater than or equal to 0x00003009.
        /// </remarks>
        public int ChangeHighlight;

        /// <summary>
        ///     The size of the ReservedBlockEE1 field. This field MUST be set to zero.
        /// </summary>
        public uint ReservedBlockEE1Size;

        /// <summary>
        ///     This field is reserved.
        /// </summary>
        public byte[] ReservedBlockEE1;

        /// <summary>
        ///     The start time of the exception in local time in minutes since
        ///     midnight, January 1, 1601. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag or the
        ///     ARO_LOCATION flag is set in the OverrideFlags field of the ExtendedException
        ///     structure's associated ExceptionInfo structure. For details, see the description of the
        ///     OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public uint StartDateTime;

        /// <summary>
        ///     The end time of the exception in local time in minutes since midnight, January 1, 1601.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag or the
        ///     ARO_LOCATION flag is set in the OverrideFlags field of the ExtendedException
        ///     structure's associated ExceptionInfo structure. For details, see the description of the
        ///     OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public uint EndDateTime;

        /// <summary>
        ///     The original start date of the exception in local time in minutes since midnight, January 1, 1601.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag or
        ///     the ARO_LOCATION flag is set in the OverrideFlags field of the ExtendedException
        ///     structure's associated ExceptionInfo structure. For details, see the description of the
        ///     OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public uint OriginalStartDate;

        /// <summary>
        ///     The count of Unicode characters in the WideCharSubject field. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag is set in the
        ///     OverrideFlags field of the ExtendedException structure's associated ExceptionInfo
        ///     structure. For details, see the description of the OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public ushort WideCharSubjectLength;

        /// <summary>
        ///     The Unicode string value for the exception's
        ///     PidTagNormalizedSubject property ([MS-OXCMSG] section 2.2.1.10). Note that the
        ///     WideCharSubject field is not null-terminated.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the
        ///     ARO_SUBJECT flag is set in the OverrideFlags field of the ExtendedException structure's
        ///     associated ExceptionInfo structure. For details, see the description of the OverrideFlags
        ///     field in section 2.2.1.44.2.
        /// </remarks>
        public string WideCharSubject;

        /// <summary>
        ///     The number of Unicode characters in theWideCharLocation field. 
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_LOCATION flag is set in
        ///     the OverrideFlags field of the ExtendedException structure's associated ExceptionInfo
        ///     structure. For details, see the description of the OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public ushort WideCharLocationLength;

        /// <summary>
        ///     The Unicode string value for the PidLidLocation property
        ///     (section 2.2.1.4) in the Exception Embedded Message object. Note that the
        ///     WideCharLocation field is not null-terminated.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the
        ///     ARO_LOCATION flag is set in the OverrideFlags field of the ExtendedException
        ///     structure's associated ExceptionInfo structure. For details, see the description of the
        ///     OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public string WideCharLocation;

        /// <summary>
        ///      The size of the ReservedBlockEE2 field that follows.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag or the ARO_LOCATION flag is set in the
        ///     OverrideFlags field of the ExtendedException structure's associated ExceptionInfo
        ///     structure. For details, see the description of the OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public uint ReservedBlockEE2Size;

        /// <summary>
        ///     Reserved. This field MUST NOT be read from or written to.
        /// </summary>
        /// <remarks>
        ///     This field is present only when the ARO_SUBJECT flag or the ARO_LOCATION flag is set in
        ///     the OverrideFlags field of the ExtendedException structure's associated ExceptionInfo
        ///     structure. For details, see the description of the OverrideFlags field in section 2.2.1.44.2.
        /// </remarks>
        public byte[] ReservedBlockEE2;

        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(BinaryReader reader, AppointmentRecurrencePattern appointmentRecurrencePattern, ExceptionInfo exceptionInfo)
        {
            //if (appointmentRecurrencePattern.WriterVersion2 >= 0x00003009)
            //{
            //    this.ChangeHighlight = reader.ReadInt32();
            //}
            this.ReservedBlockEE1Size = reader.ReadUInt32();
            this.ReservedBlockEE1 = reader.ReadBytes(Convert.ToInt32(this.ReservedBlockEE1Size));

            if ((exceptionInfo.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT
                || (exceptionInfo.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION)
            {
                this.StartDateTime = reader.ReadUInt32();
                this.EndDateTime = reader.ReadUInt32();
                this.OriginalStartDate = reader.ReadUInt32();
            }

            if ((exceptionInfo.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT)
            {
                this.WideCharSubjectLength = reader.ReadUInt16();
                this.WideCharSubject =
                    Encoding.Unicode.GetString(reader.ReadBytes(Convert.ToInt32(this.WideCharSubjectLength)));
            }

            if ((exceptionInfo.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION)
            {
                this.WideCharLocationLength = reader.ReadUInt16();
                this.WideCharLocation =
                    Encoding.Unicode.GetString(reader.ReadBytes(Convert.ToInt32(this.WideCharLocationLength)));
            }

            if (((exceptionInfo.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT) || ((exceptionInfo.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION))
            {
                this.ReservedBlockEE2Size = reader.ReadUInt32();
                this.ReservedBlockEE2 = reader.ReadBytes(Convert.ToInt32(this.ReservedBlockEE2Size));
            }
            
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write(BinaryWriter writer, AppointmentRecurrencePattern appointmentRecurrencePattern, ExceptionInfo exceptionInfo)
        {
            if (appointmentRecurrencePattern.WriterVersion2 >= 0x00003009)
            {
                writer.Write(this.ChangeHighlight);
            }

            writer.Write(this.ReservedBlockEE1Size);
            writer.Write(this.ReservedBlockEE1);
            if ((exceptionInfo.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT
                || (exceptionInfo.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION)
            {
                writer.Write(this.StartDateTime);
                writer.Write(this.EndDateTime);
                writer.Write(this.OriginalStartDate);
            }

            if ((exceptionInfo.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT)
            {
                writer.Write(this.WideCharSubjectLength);
                writer.Write(Encoding.Unicode.GetBytes(this.WideCharSubject));
            }

            if ((exceptionInfo.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION)
            {
                writer.Write(this.WideCharLocationLength);
                writer.Write(Encoding.Unicode.GetBytes(this.WideCharLocation));
            }

            writer.Write(this.ReservedBlockEE2Size);
            writer.Write(this.ReservedBlockEE2);
        }
    }
}
