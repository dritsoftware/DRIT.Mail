namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using System;
    using System.IO;
    using System.Text;

    /// <summary>
    /// Provides extended exception functionality.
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
        public uint ChangeHighlightSize;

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
        /// <param name="reader">Specifies the reader value.</param>
        /// <param name="appointmentRecurrencePattern">The appointment recurrence pattern used by the operation.</param>
        /// <param name="exceptionInfo">The exception info used by the operation.</param>
        public void Read(BinaryReader reader, AppointmentRecurrencePattern appointmentRecurrencePattern, ExceptionInfo exceptionInfo)
        {
            // MS-OXOCAL 2.2.1.44.2: the change highlight (a size, then that many bytes: the flags) comes with writer version 0x3009.
            if (appointmentRecurrencePattern.WriterVersion2 >= 0x00003009)
            {
                this.ChangeHighlightSize = reader.ReadUInt32();
                var value = ExceptionInfo.ReadChecked(reader, this.ChangeHighlightSize);
                this.ChangeHighlight = value.Length >= 4 ? BitConverter.ToInt32(value, 0) : 0;
            }

            this.ReservedBlockEE1Size = reader.ReadUInt32();
            this.ReservedBlockEE1 = ExceptionInfo.ReadChecked(reader, this.ReservedBlockEE1Size);

            bool subject = (exceptionInfo.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT;
            bool location = (exceptionInfo.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION;

            if (subject || location)
            {
                this.StartDateTime = reader.ReadUInt32();
                this.EndDateTime = reader.ReadUInt32();
                this.OriginalStartDate = reader.ReadUInt32();
            }

            // The lengths are in characters, two bytes each.
            if (subject)
            {
                this.WideCharSubjectLength = reader.ReadUInt16();
                this.WideCharSubject = Encoding.Unicode.GetString(ExceptionInfo.ReadChecked(reader, this.WideCharSubjectLength * 2L));
            }

            if (location)
            {
                this.WideCharLocationLength = reader.ReadUInt16();
                this.WideCharLocation = Encoding.Unicode.GetString(ExceptionInfo.ReadChecked(reader, this.WideCharLocationLength * 2L));
            }

            if (subject || location)
            {
                this.ReservedBlockEE2Size = reader.ReadUInt32();
                this.ReservedBlockEE2 = ExceptionInfo.ReadChecked(reader, this.ReservedBlockEE2Size);
            }
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        /// <param name="writer">Specifies the writer value.</param>
        /// <param name="appointmentRecurrencePattern">The appointment recurrence pattern used by the operation.</param>
        /// <param name="exceptionInfo">The exception info used by the operation.</param>
        public void Write(BinaryWriter writer, AppointmentRecurrencePattern appointmentRecurrencePattern, ExceptionInfo exceptionInfo)
        {
            if (appointmentRecurrencePattern.WriterVersion2 >= 0x00003009)
            {
                writer.Write(this.ChangeHighlightSize == 0 ? 4u : this.ChangeHighlightSize);
                writer.Write(this.ChangeHighlight);
            }

            writer.Write((uint)(this.ReservedBlockEE1 == null ? 0 : this.ReservedBlockEE1.Length));
            if (this.ReservedBlockEE1 != null)
            {
                writer.Write(this.ReservedBlockEE1);
            }

            bool subject = (exceptionInfo.OverrideFlags & OverrideFlags.ARO_SUBJECT) == OverrideFlags.ARO_SUBJECT;
            bool location = (exceptionInfo.OverrideFlags & OverrideFlags.ARO_LOCATION) == OverrideFlags.ARO_LOCATION;

            if (subject || location)
            {
                writer.Write(this.StartDateTime);
                writer.Write(this.EndDateTime);
                writer.Write(this.OriginalStartDate);
            }

            if (subject)
            {
                var text = this.WideCharSubject ?? string.Empty;
                writer.Write((ushort)text.Length);
                writer.Write(Encoding.Unicode.GetBytes(text));
            }

            if (location)
            {
                var text = this.WideCharLocation ?? string.Empty;
                writer.Write((ushort)text.Length);
                writer.Write(Encoding.Unicode.GetBytes(text));
            }

            if (subject || location)
            {
                writer.Write((uint)(this.ReservedBlockEE2 == null ? 0 : this.ReservedBlockEE2.Length));
                if (this.ReservedBlockEE2 != null)
                {
                    writer.Write(this.ReservedBlockEE2);
                }
            }
        }
    }
}
