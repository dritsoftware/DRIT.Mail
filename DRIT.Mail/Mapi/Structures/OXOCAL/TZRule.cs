namespace DRIT.Mail.Mapi.Structures.OXOCAL
{
    using DRIT.Mail.Mapi.Structures;
    using System;
    using System.IO;

    /// <summary>
    /// Represents the TZRule class.
    /// </summary>
    internal class TZRule
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TZRule"/> class.
        /// </summary>
        public TZRule()
        {
            this.MajorVersion = 0x02;
            this.MinorVersion = 0x01;
            this.Reserved = 0x003E;
            this.Flags = 2;
            this.X = new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TZRule"/> class.
        /// </summary>
        public TZRule(TimeZoneInfo.AdjustmentRule adjustmentRule):this()
        {
            this.wYear = 1601;

            this.lBias = Convert.ToInt32(adjustmentRule.DaylightDelta.TotalMinutes * -1);
            this.lStandardBias = 0;
            this.lDaylightBias = Convert.ToInt32(adjustmentRule.DaylightDelta.TotalMinutes * -1);
            this.stDaylightDate = new SystemTime(adjustmentRule.DaylightTransitionStart);
            this.stStandardDate = new SystemTime(adjustmentRule.DaylightTransitionEnd);
        }

        /// <summary>
        /// The ToAdjustmentRule method.
        /// </summary>
        public TimeZoneInfo.AdjustmentRule ToAdjustmentRule()
        {
            DateTime dateStart;
            DateTime dateEnd;
            TimeSpan daylightDelta;
            TimeZoneInfo.TransitionTime daylightTransitionStart;
            TimeZoneInfo.TransitionTime daylightTransitionEnd;

            //TODO Check this with various time zones
            dateStart = DateTime.MinValue;
            dateEnd = DateTime.MaxValue;
            daylightTransitionStart = this.stDaylightDate;
            daylightTransitionEnd = this.stStandardDate;
            daylightDelta = new TimeSpan(0, Math.Abs(this.lDaylightBias), 0);
            
            return TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
                dateStart,
                dateEnd,
                daylightDelta,
                daylightTransitionStart,
                daylightTransitionEnd);
        }
        /// <summary>
        ///     This field is set to 0x02.
        /// </summary>
        public byte MajorVersion;

        /// <summary>
        ///     This field is set to 0x01.
        /// </summary>
        public byte MinorVersion;

        /// <summary>
        ///     This field MUST be set to 0x003E.
        /// </summary>
        public ushort Reserved;

        /// <summary>
        ///     This field contains individual bit flags that specify information about this TZRule structure,
        ///     represented here in little-endian byte order.
        /// </summary>
        /// <remarks>
        ///     If the TZRULE property associated with this TZRULE flags field specifies the time zone rule
        ///     (4) that will be used to convert to and from UTC, both of the flags specified in the following
        ///     diagram are set (for example, the value is 0x0003). If this is not the active time zone rule (4), neither of these flags are set.
        ///     These flags are set on exactly one TZRule structure that is contained in the associated property, and the flags for all other rules (4) MUST be set to zero (0).
        /// </remarks>
        public ushort Flags;

        /// <summary>
        ///     A property that specifies the year in which this rule (4) is scheduled to take effect. A rule (4) will remain in effect from January 1 of its wYear field value until January 1 of the next rule's (4) wYear field value. If no rules (4) exist for subsequent years,
        ///     this rule (4) will remain in effect indefinitely.
        /// </summary>
        public ushort wYear;

        /// <summary>
        /// The X method.
        /// </summary>
        public byte[] X;

        /// <summary>
        ///     This field specifies the time zone's offset in minutes from UTC.
        /// </summary>
        public int lBias;

        /// <summary>
        ///     This field specifies the offset in minutes from the value stored in the lBias field during standard time.
        /// </summary>
        public int lStandardBias;

        /// <summary>
        ///     This field specifies the offset in minutes from lBias during daylight saving time.
        /// </summary>
        public int lDaylightBias;

        /// <summary>
        ///     Field contains the date and local time to begin using the value of the lStandardBias field
        /// </summary>
        public SystemTime stStandardDate;

        /// <summary>
        ///     Contains the date and local time that specifies when to begin using the value stored in the lDaylightBias field. 
        ///     This property has the same format and constraints as the stStandardDate field.
        /// </summary>
        public SystemTime stDaylightDate;

        //public DateTime StandardDate
        //{
        //    get
        //    {
        //        return DateTime.
        //    }
        //}
        
        /// <summary>
        /// Reads values from the underlying storage.
        /// </summary>
        public void Read(BinaryReader reader)
        {
            this.MajorVersion = reader.ReadByte();
            this.MinorVersion = reader.ReadByte();
            this.Reserved = reader.ReadUInt16();
            this.Flags = reader.ReadUInt16();
            this.wYear = reader.ReadUInt16();
            this.X = reader.ReadBytes(14);
            this.lBias = reader.ReadInt32();
            this.lStandardBias = reader.ReadInt32();
            this.lDaylightBias = reader.ReadInt32();
            this.stStandardDate = new SystemTime(reader);
            this.stDaylightDate = new SystemTime(reader);
        }

        /// <summary>
        /// Writes values to the underlying storage.
        /// </summary>
        public void Write(BinaryWriter writer)
        {
            writer.Write(this.MajorVersion);
            writer.Write(this.MinorVersion);
            writer.Write(this.Reserved);
            writer.Write(this.Flags);
            writer.Write(this.wYear);
            writer.Write(this.X);
            writer.Write(this.lBias);
            writer.Write(this.lStandardBias);
            writer.Write(this.lDaylightBias);
            this.stStandardDate.Write(writer);
            this.stDaylightDate.Write(writer);
        }
    }
}
